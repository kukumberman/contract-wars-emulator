const std = @import("std");

const native = @import("native.zig");
const FileLogger = @import("FileLogger.zig").FileLogger;

var maybeLogger: ?*FileLogger = null;

pub fn setupLogger(logger: *FileLogger) void {
    maybeLogger = logger;
    if (maybeLogger) |ptr| {
        ptr.clearLog() catch {};
    }
}

pub fn myLogFn(
    comptime message_level: std.log.Level,
    comptime scope: @TypeOf(.enum_literal),
    comptime format: []const u8,
    args: anytype,
) void {
    if (std.options.logFn != std.log.defaultLog) {
        std.log.defaultLog(message_level, scope, format, args);
    }

    var buffer: [256]u8 = undefined;
    const message = std.fmt.bufPrintZ(&buffer, format, args) catch {
        return;
    };

    native.OutputDebugStringA(message);

    if (maybeLogger) |logger| {
        logger.logToFile(message) catch |err| {
            const error_name: [:0]const u8 = @errorName(err);
            native.OutputDebugStringA("logger.logToFile");
            native.OutputDebugStringA(error_name);
        };
    }
}
