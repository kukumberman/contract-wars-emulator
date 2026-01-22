const std = @import("std");
const log = std.log.scoped(.post_build_event);

pub fn execute() !void {
    var gpa: std.heap.DebugAllocator(.{}) = .init;
    defer std.debug.assert(gpa.deinit() == .ok);

    const allocator = gpa.allocator();

    const args = try std.process.argsAlloc(allocator);
    defer std.process.argsFree(allocator, args);

    const exe_path = try std.fs.selfExePathAlloc(allocator);
    defer allocator.free(exe_path);

    const exe_name = std.fs.path.basename(exe_path);

    if (args.len != 2) {
        log.info("usage: {s} <dll_path>", .{exe_name});
        return error.MissingRequiredArgument;
    }

    const dll_path = args[1];
    log.info("[+] dll_path: {s}", .{dll_path});

    const env_key = "CW_GAME_DIR";
    const cw_game_dir = try std.process.getEnvVarOwned(allocator, env_key);
    defer allocator.free(cw_game_dir);

    log.info("[+] cw_game_dir: {s}", .{cw_game_dir});

    const dll_file = try std.fs.openFileAbsolute(dll_path, .{});
    defer dll_file.close();

    const stat = try dll_file.stat();
    const array: []u8 = try dll_file.readToEndAlloc(allocator, @intCast(stat.size));
    defer allocator.free(array);

    const array2: []const u8 = &[4]u8{ 174, 211, 200, 144 };

    for (0..array.len) |i| {
        array[i] ^= array2[i % array2.len];
    }

    const out_path = try std.fs.path.join(allocator, &.{ cw_game_dir, "CW_Data_x86.dat" });
    defer allocator.free(out_path);

    log.info("[+] out_path: {s}", .{out_path});

    const out_file = try std.fs.createFileAbsolute(out_path, .{});
    defer out_file.close();

    _ = try out_file.write(array);
}
