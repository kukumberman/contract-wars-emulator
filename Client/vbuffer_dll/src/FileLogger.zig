const std = @import("std");

pub const FileLogger = struct {
    path: []const u8,

    pub fn init(path: []const u8) FileLogger {
        return FileLogger{
            .path = path,
        };
    }

    pub fn clearLog(self: *FileLogger) !void {
        const file = try std.fs.createFileAbsolute(self.path, .{ .truncate = true });
        defer file.close();

        try file.writeAll("");
    }

    pub fn logToFile(self: *FileLogger, message: []const u8) !void {
        const file = try std.fs.createFileAbsolute(self.path, .{ .truncate = false });
        defer file.close();

        try file.seekFromEnd(0);
        try file.writeAll(message);
        try file.writeAll("\n");
    }
};
