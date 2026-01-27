const std = @import("std");

const zig_dll = @import("zig_dll.zig");
const post_build_event = @import("post_build_event.zig");

const log = std.log.scoped(.exe);

pub fn main() !void {
    const a = 11;
    const b = 22;
    const math_result = zig_dll.add(a, b);
    log.info("add({d}, {d}) = {d}", .{ a, b, math_result });

    const msg = std.unicode.utf8ToUtf16LeStringLiteral("hello_world");
    const result = zig_dll.Load(msg);
    log.info("Load exited with {d} ({any})", .{ result, result == 1 });

    try post_build_event.execute();
    log.info("[+] post_build_event.execute", .{});
}
