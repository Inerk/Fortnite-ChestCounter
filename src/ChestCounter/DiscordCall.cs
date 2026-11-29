using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ChestCounter;

/// <summary>
/// Contestar o rechazar una llamada de Discord sin salir del juego (versión Escuadrón).
///
/// Discord solo acepta llamadas con Ctrl+Enter (y las rechaza con Esc) cuando su ventana está al frente. Aquí se pone
/// Discord al frente un instante, se manda la tecla y se regresa al juego. El juego debe estar en "Pantalla completa en
/// ventana" (como pide la ventanita); en pantalla completa exclusiva Windows minimizaría el juego al cambiar de ventana.
/// </summary>
public static class DiscordCall
{
    public static void Answer() => Send(accept: true);

    public static void Decline() => Send(accept: false);

    private static void Send(bool accept)
    {
        try
        {
            var discord = FindDiscordWindow();
            if (discord == IntPtr.Zero)
            {
                Say("Discord: no encontré la ventana de Discord abierta.");
                return;
            }
            var game = GetForegroundWindow();
            var wasMinimized = IsIconic(discord);
            if (wasMinimized)
            {
                ShowWindow(discord, SW_RESTORE);
            }
            Front(discord);
            Thread.Sleep(120);

            if (accept)
            {
                Keys(VK_CONTROL, VK_RETURN);
            }
            else
            {
                Keys(VK_ESCAPE);
            }
            Thread.Sleep(150);

            if (wasMinimized)
            {
                ShowWindow(discord, SW_MINIMIZE);
            }
            if (game != IntPtr.Zero && game != discord)
            {
                Front(game);
            }
            Say(accept ? "Discord: llamada contestada (Ctrl+Mayús+A)." : "Discord: llamada rechazada (Ctrl+Mayús+X).");
        }
        catch (Exception ex)
        {
            Say($"Discord: {ex.Message}");
        }
    }

    /// <summary>Pone la ventana al frente. Si Windows lo impide, un toque de Alt lo desbloquea (truco estándar).</summary>
    private static void Front(IntPtr hwnd)
    {
        if (SetForegroundWindow(hwnd) && GetForegroundWindow() == hwnd)
        {
            return;
        }
        Keys(VK_MENU);
        SetForegroundWindow(hwnd);
    }

    /// <summary>La ventana principal de Discord (estable, PTB o Canary).</summary>
    private static IntPtr FindDiscordWindow()
    {
        foreach (var name in new[] { "Discord", "DiscordPTB", "DiscordCanary" })
        {
            foreach (var p in Process.GetProcessesByName(name))
            {
                try
                {
                    if (p.MainWindowHandle != IntPtr.Zero)
                    {
                        return p.MainWindowHandle;
                    }
                }
                catch { /* proceso que se cerró */ }
            }
        }
        return IntPtr.Zero;
    }

    /// <summary>Presiona las teclas en orden y las suelta en orden inverso (ej. Ctrl+Enter).</summary>
    private static void Keys(params ushort[] vks)
    {
        var inputs = new List<INPUT>();
        foreach (var vk in vks)
        {
            inputs.Add(Key(vk, up: false));
        }
        for (var i = vks.Length - 1; i >= 0; i--)
        {
            inputs.Add(Key(vks[i], up: true));
        }
        SendInput((uint)inputs.Count, inputs.ToArray(), Marshal.SizeOf<INPUT>());
    }

    private static INPUT Key(ushort vk, bool up) => new()
    {
        type = INPUT_KEYBOARD,
        U = new InputUnion { ki = new KEYBDINPUT { wVk = vk, dwFlags = up ? KEYEVENTF_KEYUP : 0 } },
    };

    private static void Say(string text)
    {
        try
        {
            Console.WriteLine($"{L.Stamp} {text}");
        }
        catch { }
    }

    private const int SW_RESTORE = 9, SW_MINIMIZE = 6;
    private const uint INPUT_KEYBOARD = 1, KEYEVENTF_KEYUP = 0x2;
    private const ushort VK_CONTROL = 0x11, VK_RETURN = 0x0D, VK_ESCAPE = 0x1B, VK_MENU = 0x12;

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
        [FieldOffset(0)] public KEYBDINPUT ki;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx, dy;
        public uint mouseData, dwFlags, time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk, wScan;
        public uint dwFlags, time;
        public IntPtr dwExtraInfo;
    }

    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool ShowWindow(IntPtr hwnd, int cmd);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hwnd);
    [DllImport("user32.dll", SetLastError = true)] private static extern uint SendInput(uint n, INPUT[] inputs, int size);
}
