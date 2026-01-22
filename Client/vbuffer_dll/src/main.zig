const std = @import("std");

const zig_dll = @import("zig_dll");
const post_build_event = @import("post_build_event.zig");

// extern fn add(a: i32, b: i32) i32;
// extern fn Load(Argument1: [*:0]const u16) u8;

const log = std.log.scoped(.exe);

pub fn main() !void {
    const a = 11;
    const b = 22;
    const math_result = zig_dll.add(a, b);
    log.info("add({d}, {d}) = {d}", .{ a, b, math_result });

    const msg = std.unicode.utf8ToUtf16LeStringLiteral("hello_world");
    const result = zig_dll.Load(msg);
    log.info("Load exited with {d}", .{result});

    try post_build_event.execute();
    log.info("[+] post_build_event.execute", .{});
}
