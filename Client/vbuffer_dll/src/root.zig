const std = @import("std");
const builtin = @import("builtin");

const windows = std.os.windows;
const log = std.log.scoped(.zig_dll);

const log_override = @import("log_override.zig");
const native = @import("native.zig");
const FileLogger = @import("FileLogger.zig").FileLogger;

pub const std_options: std.Options = .{
    .logFn = log_override.myLogFn,
};

fn redirectLogging(allocator: std.mem.Allocator) ![]u8 {
    const exe_path = try std.fs.selfExePathAlloc(allocator);
    defer allocator.free(exe_path);

    const exe_dir = std.fs.path.dirnameWindows(exe_path).?;

    const log_file_abs_path = try std.fs.path.joinZ(allocator, &.{ exe_dir, "zig_dll.log" });
    return log_file_abs_path;
}

fn makeRequest(url: []const u8, method: std.http.Method) !void {
    var gpa: std.heap.DebugAllocator(.{}) = .init;
    defer std.debug.assert(gpa.deinit() == .ok);

    const allocator = gpa.allocator();

    var client = std.http.Client{ .allocator = allocator };
    defer client.deinit();

    const uri = try std.Uri.parse(url);

    var body: std.Io.Writer.Allocating = .init(allocator);
    defer body.deinit();

    const headers = [_]std.http.Header{
        .{ .name = "User-Agent", .value = "zig/" ++ builtin.zig_version_string },
    };

    const result = try client.fetch(.{
        .location = .{ .uri = uri },
        .method = method,
        .response_writer = &body.writer,
        .extra_headers = &headers,
        .payload = null,
    });

    log.info("GET {f} {d} ({s})", .{
        uri.fmt(.all),
        result.status,
        result.status.phrase() orelse "null",
    });

    if (result.status.class() != .success) {
        return;
    }

    const data = try body.toOwnedSlice();
    defer allocator.free(data);

    log.info("{s}", .{data});
}

fn makeRequestRandomUrl(allocator: std.mem.Allocator) !void {
    const id = std.crypto.random.intRangeAtMost(u8, 10, 50);

    const random_url = try std.fmt.allocPrint(allocator, "https://jsonplaceholder.typicode.com/todos/{d}", .{id});
    defer allocator.free(random_url);

    try makeRequest(random_url, .GET);
}

pub export fn Load(Argument1: [*:0]const u16) callconv(.c) windows.BOOLEAN {
    const allocator = std.heap.page_allocator;

    native.OutputDebugStringA("zig_dll start");

    const log_file_abs_path = redirectLogging(allocator) catch return windows.FALSE;
    defer allocator.free(log_file_abs_path);

    const logger = FileLogger.init(log_file_abs_path);
    log_override.setupLogger(logger);

    log.info("[+] redirectLogging: {s}", .{log_file_abs_path});

    log.info("std.options.logFn is default: {any}", .{
        std.options.logFn == std.log.defaultLog,
    });

    const argument_utf8 = std.unicode.utf16LeToUtf8Alloc(allocator, std.mem.span(Argument1)) catch return windows.FALSE;
    defer allocator.free(argument_utf8);

    const now = std.time.timestamp();
    log.info("timestamp: {d}", .{now});

    log.info("'Load' called with string argument: '{s}'", .{argument_utf8});

    makeRequest("https://jsonplaceholder.typicode.com/todos/1", .GET) catch {};

    makeRequestRandomUrl(allocator) catch {};

    if (std.fmt.allocPrint(
        allocator,
        "http://127.0.0.1:5054/zig_dll?user_id={s}",
        .{argument_utf8},
    )) |report_url| {
        defer allocator.free(report_url);
        makeRequest(report_url, .GET) catch {};
    } else |_| {}

    native.OutputDebugStringA("zig_dll end");

    return windows.TRUE;
}

pub export fn add(a: i32, b: i32) i32 {
    return a + b;
}

test "basic add functionality" {
    try std.testing.expect(add(3, 7) == 10);
}
