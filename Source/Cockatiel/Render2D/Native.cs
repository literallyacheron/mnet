using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using static MNET.Cockatiel.Render2D.Win32Native;

namespace MNET.Cockatiel.Render2D
{
    public record InputEvent(InputType Type, float PosX, float PosY, int Key);
    public enum InputType
    {
        Close,
        Resize,
        KeyDown,
        KeyUp,
        MouseDown,
        MouseUp,
        MouseOver,
        MouseMove
    }

    public class NativeObject
    {
        public record ArrayImage : RenderObject { public float? ImageUINT = 0; public bool? Antialias = false; }
        public record ArrayRect : RenderObject { public uint? RectUINT = 0; public float? CornerRadius = 0; }
        public record ArrayCircle : RenderObject { public uint? CircleUINT = 0; }
        public record ArrayVector : RenderObject { public uint? VectorUINT = 0; }
        public record ArrayPolygon : RenderObject { public uint? PolygonUINT = 0; }
    }

    public sealed record WindowOptions(
    string Title = "My MNET Cockatiel App",
    int Width = 800,
    int Height = 600,
    bool UseOSDefaultDragBar = true,
    bool WindowDropShadow = true,
    bool WindowAlwaysOnTop = false);

    public interface IPlatformWindow : IDisposable
    {
        public record WindowCanvas { public Action? OnLoad { get; init; } }

        public enum WindowTheme
        {
            OSDefault,
            Dark,
            Light,
            Customized
        }

        bool PollEvent(out InputEvent e);
        void Display(ReadOnlySpan<uint> pixels, int width, int height);

        public sealed static IPlatformWindow Create(WindowOptions options) =>
            OperatingSystem.IsWindows() ? new Win32Window(options) :
            OperatingSystem.IsLinux() ? new X11Window(options) :
            OperatingSystem.IsMacOS() ? new CocoaWindow(options) :
            throw new PlatformNotSupportedException();
    }

    [SupportedOSPlatform("windows")]
    internal static partial class Win32Native
    {
        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
    }

    internal static partial class Win32Native
    {
        public delegate IntPtr WndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct WNDCLASSEXW
        {
            public uint cbSize, style;
            public IntPtr lpfnWndProc;
            public int cbClsExtra, cbWndExtra;
            public IntPtr hInstance, hIcon, hCursor, hbrBackground;
            public string lpszMenuName, lpszClassName;
            public IntPtr hIconSm;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSG
        {
            public IntPtr hwnd;
            public uint message;
            public IntPtr wParam, lParam;
            public uint time;
            public int x, y;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr GetModuleHandleW(string? name);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern ushort RegisterClassExW(ref WNDCLASSEXW wc);
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int left, top, right, bottom;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool AdjustWindowRectEx(ref RECT rect, uint style, bool menu, uint exStyle);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr CreateWindowExW(uint exStyle, string className, string title,
            uint style, int x, int y, int width, int height,
            IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);

        [DllImport("user32.dll")]
        public static extern IntPtr LoadCursorW(IntPtr instance, IntPtr name);

        [DllImport("user32.dll")]
        public static extern IntPtr DefWindowProcW(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool PeekMessageW(out MSG msg, IntPtr hwnd, uint min, uint max, uint remove);

        [DllImport("user32.dll")]
        public static extern bool TranslateMessage(ref MSG msg);
        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        public static extern IntPtr DispatchMessageW(ref MSG msg);

        [DllImport("user32.dll")]
        public static extern bool DestroyWindow(IntPtr hwnd);
        [StructLayout(LayoutKind.Sequential)]
        public struct BITMAPINFOHEADER
        {
            public uint biSize;
            public int biWidth, biHeight;
            public ushort biPlanes, biBitCount;
            public uint biCompression, biSizeImage;
            public int biXPelsPerMeter, biYPelsPerMeter;
            public uint biClrUsed, biClrImportant;
        }

        [DllImport("gdi32.dll")]
        public static extern int SetDIBitsToDevice(
            IntPtr hdc, int xDest, int yDest, uint width, uint height,
            int xSrc, int ySrc, uint startScan, uint scanLines,
            in uint bits, in BITMAPINFOHEADER info, uint colorUse);
    }

    [SupportedOSPlatform("windows")]
    internal sealed class Win32Window : IPlatformWindow
    {
        private readonly Queue<InputEvent> _events = new();
        private readonly WndProc _wndProc;
        private IntPtr _hwnd;
        private static readonly HashSet<WndProc> s_alive = new();
        public Win32Window(WindowOptions options)
        {

            _wndProc = HandleMessage;
            s_alive.Add(_wndProc);
            string className = "MyWindow_" + Guid.NewGuid();

            var wc = new WNDCLASSEXW
            {
                cbSize = (uint)Marshal.SizeOf<WNDCLASSEXW>(),
                lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_wndProc),
                hInstance = GetModuleHandleW(null),
                hCursor = LoadCursorW(IntPtr.Zero, 32512), // arrow yippe guess how long that took
                lpszClassName = className
            };
            if (RegisterClassExW(ref wc) == 0)
                throw new System.ComponentModel.Win32Exception();

            _ = SetProcessDpiAwarenessContext(-4);
            var rect = new RECT { right = options.Width, bottom = options.Height };
            if (!AdjustWindowRectEx(ref rect, 0x00CF0000, false, 0))
                throw new System.ComponentModel.Win32Exception();
            _hwnd = CreateWindowExW(
                0, className, options.Title,
                0x10CF0000,
                100, 100, rect.right - rect.left, rect.bottom - rect.top,
                IntPtr.Zero, IntPtr.Zero, wc.hInstance, IntPtr.Zero);
            if (_hwnd == IntPtr.Zero)
                throw new System.ComponentModel.Win32Exception();
        }

        private IntPtr HandleMessage(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            if (msg == 0x0010)
            {
                _events.Enqueue(new InputEvent(InputType.Close, 0, 0, 0));
                return IntPtr.Zero;
            }
            return DefWindowProcW(hwnd, msg, wParam, lParam);
        }

        public bool PollEvent(out InputEvent e)
        {
            while (PeekMessageW(out var m, IntPtr.Zero, 0, 0, 1))
            {
                TranslateMessage(ref m);
                DispatchMessageW(ref m);
            }
            return _events.TryDequeue(out e);
        }
        // i fucking HATE WIN32 this is straight BULLSHIT

        public void Display(ReadOnlySpan<uint> pixels, int width, int height)
        {
            IntPtr hdc = GetDC(_hwnd);
            try
            {
                if (width <= 0 || height <= 0 || pixels.Length < (long)width * height)
                    throw new ArgumentException("Invalid size or pixel buffer.");

                var info = new BITMAPINFOHEADER
                {
                    biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>(),
                    biWidth = width,
                    biHeight = -height,
                    biPlanes = 1,
                    biBitCount = 32
                };

                if (SetDIBitsToDevice(
                        hdc, 0, 0, (uint)width, (uint)height,
                        0, 0, 0, (uint)height,
                        in MemoryMarshal.GetReference(pixels), in info, 0) == 0)
                {
                    System.Diagnostics.Debug.WriteLine("Win32Native [user32.dll]SetDIBitsToDevice failed.");
                }
            }
            finally
            {
                if (ReleaseDC(_hwnd, hdc) == 0)
                    System.Diagnostics.Debug.WriteLine("Win32Native [user32.dll]ReleaseDC failed.");
            }
        }
        public void Dispose()
        {
            if (_hwnd != IntPtr.Zero && DestroyWindow(_hwnd))
            {
                _hwnd = IntPtr.Zero;
                s_alive.Remove(_wndProc);
            }
        }
    }

    [SupportedOSPlatform("linux")]
    internal static class X11Native
    {
        [DllImport("libX11.so.6")]
        public static extern IntPtr XOpenDisplay(IntPtr displayName);

        [DllImport("libX11.so.6")]
        public static extern int XCloseDisplay(IntPtr display);
    }
    [SupportedOSPlatform("linux")]
    internal sealed class X11Window : IPlatformWindow
    {
        private readonly Queue<InputEvent> _events = new();

        public X11Window(WindowOptions options)
        {

        }
        public bool PollEvent(out InputEvent e)
        {
            return _events.TryDequeue(out e);
        }

        [SupportedOSPlatform("linux")]


        public void Display(ReadOnlySpan<uint> pixels, int width, int height)
        {
            X11Native.XOpenDisplay(new nint(123));
        }
        public void Dispose() { }
    }

    internal sealed class CocoaWindow(WindowOptions options) : IPlatformWindow
    {
        private readonly Queue<InputEvent> _events = new();

        public bool PollEvent(out InputEvent e)
        {
            return _events.TryDequeue(out e);
        }

        [SupportedOSPlatform("macos")]
        internal static class CocoaNative
        {
            [DllImport("/usr/lib/libobjc.dylib")]
            public static extern IntPtr objc_getClass(string name);
        }
        public void Display(ReadOnlySpan<uint> pixels, int width, int height) { }
        public void Dispose() { }
    }
}
