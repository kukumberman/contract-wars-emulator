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

fn LoadInternal(Argument1: [*:0]const u16) !void {
    const allocator = std.heap.page_allocator;

    const log_file_abs_path = try redirectLogging(allocator);
    defer allocator.free(log_file_abs_path);

    var logger = FileLogger.init(log_file_abs_path);
    log_override.setupLogger(&logger);

    log.info("[+] redirectLogging: {s}", .{log_file_abs_path});

    log.info("std.options.logFn is default: {any}", .{
        std.options.logFn == std.log.defaultLog,
    });

    const argument_utf8 = try std.unicode.utf16LeToUtf8Alloc(allocator, std.mem.span(Argument1));
    defer allocator.free(argument_utf8);

    const now = std.time.timestamp();
    log.info("timestamp: {d}", .{now});

    log.info("'LoadInternal' called with string argument: '{s}'", .{argument_utf8});

    try makeRequest("https://jsonplaceholder.typicode.com/todos/1", .GET);

    try makeRequestRandomUrl(allocator);

    const report_url = try std.fmt.allocPrint(
        allocator,
        "http://127.0.0.1:5054/zig_dll?user_id={s}",
        .{argument_utf8},
    );
    defer allocator.free(report_url);

    try makeRequest(report_url, .GET);
}

export fn Load(Argument1: windows.LPCWSTR) callconv(.c) windows.BOOLEAN {
    native.OutputDebugStringA("zig_dll start");

    defer native.OutputDebugStringA("zig_dll end");

    if (LoadInternal(Argument1)) {
        native.OutputDebugStringA("[+] LoadInternal");

        return windows.TRUE;
    } else |err| {
        // UnknownHostName
        // ConnectionRefused

        const error_name: [:0]const u8 = @errorName(err);
        native.OutputDebugStringA("[-] LoadInternal failed with error:");
        native.OutputDebugStringA(error_name);

        return windows.FALSE;
    }
}

export fn add(a: i32, b: i32) i32 {
    return a + b;
}

test "basic add functionality" {
    try std.testing.expect(add(3, 7) == 10);
}
