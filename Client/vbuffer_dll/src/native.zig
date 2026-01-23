const std = @import("std");

const windows = std.os.windows;

pub extern "kernel32" fn OutputDebugStringA(lpOutputString: windows.LPCSTR) callconv(.winapi) void;
