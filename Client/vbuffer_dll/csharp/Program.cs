using System;
using System.Reflection;
using System.Runtime.InteropServices;

class Kernel32
{
    public const string LibName = "kernel32.dll";

    [DllImport(LibName)]
    public static extern IntPtr LoadLibrary(string lpLibFileName);

    [DllImport(LibName)]
    public static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

    [DllImport(LibName)]
    public static extern bool FreeLibrary(IntPtr hLibModule);
}

class Program
{
    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate byte Load([MarshalAs(UnmanagedType.LPWStr)] string Argument1);

    public static void Main(string[] args)
    {
        Console.WriteLine("Hello World");
        Console.WriteLine(Assembly.GetExecutingAssembly().Location);

        Init("Hello_world_123");
    }

    public static void Init(string Argument1)
    {
        IntPtr lib = Kernel32.LoadLibrary("./zig-out/bin/CW_Data_x86.dll");

        if (lib != IntPtr.Zero)
        {
            IntPtr procAddress = Kernel32.GetProcAddress(lib, "Load");
            if (procAddress != IntPtr.Zero)
            {
                Load load = (Load)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(Load));
                byte result = load(Argument1);
                Console.WriteLine(result);
            }
            Kernel32.FreeLibrary(lib);
        }
    }
}
