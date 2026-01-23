const std = @import("std");

pub fn build(b: *std.Build) void {
    const target = b.resolveTargetQuery(.{ .cpu_arch = .x86, .os_tag = .windows });
    const optimize = b.standardOptimizeOption(.{});

    const dll = b.addLibrary(.{
        .name = "CW_Data_x86",
        .linkage = .dynamic,
        .root_module = b.createModule(.{
            .root_source_file = b.path("src/root.zig"),
            .target = target,
            .optimize = optimize,
            .link_libc = true,
        }),
    });

    const exe = b.addExecutable(.{
        .name = "app_x86",
        .root_module = b.createModule(.{
            .root_source_file = b.path("src/main.zig"),
            .target = target,
            .optimize = optimize,
            .imports = &.{
                .{ .name = "zig_dll", .module = dll.root_module },
            },
        }),
    });

    dll.linkSystemLibrary("kernel32");
    exe.linkLibrary(dll);

    b.installArtifact(dll);
    b.installArtifact(exe);

    const dll_path = b.getInstallPath(.bin, dll.out_filename);

    const run_exe = b.addRunArtifact(exe);
    run_exe.addArgs(&.{dll_path});

    const run_step = b.step("run", "Run the app");
    run_step.dependOn(&run_exe.step);

    run_exe.step.dependOn(b.getInstallStep());
}
