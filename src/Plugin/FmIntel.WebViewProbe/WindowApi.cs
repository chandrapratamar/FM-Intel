using System.Drawing;
using System.Runtime.InteropServices;

namespace FmIntel.WebViewProbe;

internal static class WindowApi
{
    internal const uint F7 = 0x76;
    private const uint Child = 0x40000000;
    private const uint ClipChildren = 0x02000000;
    private const uint ClipSiblings = 0x04000000;
    private const uint BlackRectangle = 0x00000004;
    private const uint Layered = 0x00080000;
    private const uint Transparent = 0x00000020;
    private const uint LayeredAlpha = 0x00000002;
    private const byte BackdropOpacity = 160;
    private const uint NoActivate = 0x0010;
    private const uint Root = 2;
    private const uint RemoveMessage = 1;

    internal static nint CreateHost(nint parent) =>
        CreateWindowEx(0, "Static", "FM Intel WebView host", Child | ClipChildren | ClipSiblings,
            0, 0, 1, 1, parent, 0, 0, 0);

    internal static nint CreateBackdrop(nint parent)
    {
        // A layered, transparent child dims the game while letting clicks outside the WebView reach FM.
        var window = CreateWindowEx(Layered | Transparent, "Static", "FM Intel backdrop",
            Child | ClipSiblings | BlackRectangle, 0, 0, 1, 1, parent, 0, 0, 0);
        if (window != 0 && !SetLayeredWindowAttributes(window, 0, BackdropOpacity, LayeredAlpha))
        {
            DestroyWindow(window);
            return 0;
        }

        return window;
    }

    internal static bool F7IsDown() => (GetAsyncKeyState((int)F7) & 0x8000) != 0;

    internal static bool IsForeground(nint parent) =>
        parent != 0 && GetAncestor(GetForegroundWindow(), Root) == parent;

    internal static Rectangle ClientBounds(nint window)
    {
        return GetClientRect(window, out var rect)
            ? Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom)
            : Rectangle.Empty;
    }

    internal static void Place(nint window, Rectangle bounds, nint behind = 0) =>
        SetWindowPos(window, behind, bounds.X, bounds.Y, bounds.Width, bounds.Height, NoActivate);

    internal static void PumpMessages()
    {
        while (PeekMessage(out var message, 0, 0, 0, RemoveMessage))
        {
            TranslateMessage(ref message);
            DispatchMessage(ref message);
        }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern nint CreateWindowEx(uint extendedStyle, string className, string windowName, uint style,
        int x, int y, int width, int height, nint parent, nint menu, nint instance, nint parameter);

    [DllImport("user32.dll")]
    internal static extern bool DestroyWindow(nint window);

    [DllImport("user32.dll")]
    internal static extern bool IsWindow(nint window);

    [DllImport("user32.dll")]
    internal static extern bool IsIconic(nint window);

    [DllImport("user32.dll")]
    internal static extern bool ShowWindow(nint window, int command);

    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern nint GetAncestor(nint window, uint flags);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(nint window, out NativeRect rect);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(nint window, nint insertAfter, int x, int y, int width, int height, uint flags);

    [DllImport("user32.dll")]
    private static extern bool SetLayeredWindowAttributes(nint window, uint colorKey, byte alpha, uint flags);

    [DllImport("user32.dll")]
    private static extern bool PeekMessage(out NativeMessage message, nint window, uint min, uint max, uint remove);

    [DllImport("user32.dll")]
    private static extern bool TranslateMessage(ref NativeMessage message);

    [DllImport("user32.dll")]
    private static extern nint DispatchMessage(ref NativeMessage message);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeMessage
    {
        public nint Window;
        public uint Message;
        public nuint WParam;
        public nint LParam;
        public uint Time;
        public int X, Y;
        public uint Private;
    }
}
