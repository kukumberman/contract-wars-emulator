// https://github.com/howmp/zigxorstr/blob/605a89d96f70270954ac08b8439a776d4b1271f3/src/main.zig
// https://zig.godbolt.org/z/dTzbe8arY

const std = @import("std");
const builtin = @import("builtin");

const key = [3]u8{ 0xc, 0x11, 0x55 };

fn xor(comptime str: []const u8) [str.len]u8 {
    const enstr = init: {
        var initial_value: [str.len]u8 = undefined;
        for (&initial_value, 0..) |*c, i| {
            c.* = str[i] ^ key[i % key.len];
        }
        break :init initial_value;
    };
    return enstr;
}

inline fn x(comptime str: []const u8) []u8 {
    // First, obtain the encrypted string during compilation.
    const enstr = comptime xor(str);
    // By using `@memcpy` in blocks, runtime assignment instructions are forced to be generated (rdata is not needed).
    var buf: [enstr.len]u8 = undefined;
    comptime var i = 0;
    const block = switch (builtin.cpu.arch) {
        .x86, .x86_64 => @sizeOf(usize) - 1,
        .arm, .aarch64 => @sizeOf(usize) - 1,
        .riscv64 => 4,
        else => @compileError("untested cpu"),
    };
    inline while (i + block < enstr.len) : (i += block) {
        @memcpy(buf[i .. i + block], enstr[i .. i + block]);
    }
    @memcpy(buf[i..], enstr[i..]);

    // Decrypt string at runtime
    var key_: [key.len]u8 = undefined;
    inline for (0..key.len) |pos| {
        key_[pos] = key[pos];
    }
    for (0..buf.len) |pos| {
        buf[pos] = buf[pos] ^ key_[pos % key.len];
    }
    return &buf;
}

pub fn main() void {
    const s1 = x("banana");
    std.log.info("hello {s}, length: {d}", .{ s1, s1.len });
}
