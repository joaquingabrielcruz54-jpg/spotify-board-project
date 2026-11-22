using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;

class ConsoleApp
{
    private const byte VK_MEDIA_NEXT_TRACK = 0xB0;
    private const byte VK_MEDIA_PREV_TRACK = 0xB1;
    private const byte VK_MEDIA_PLAY_PAUSE = 0xB3;
    private const uint KEYEVENTF_EXTENDEDKEY = 0x0001;
    private const uint KEYEVENTF_KEYUP = 0x0002;

    private static bool isPlaying = true;
    private static int repeatMode = 0;

    [DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, nuint dwExtraInfo);

    static void Main()
    {
        Console.Title = "Spotify X Brain";
        Console.WriteLine("Spotify X Brain Started (No Hardware Mode)");
        Console.WriteLine("Active Spotify window: " + GetSpotifyWindowTitle());
        Console.WriteLine("[P] Play/Pause | [N] Next | [B] Prev | [R] Repeat Mode | [Q] Quit\n");

        while (true)
        {
            var key = Console.ReadKey(intercept: true).Key;

            if (key == ConsoleKey.Q) break;

            switch (key)
            {
                case ConsoleKey.P:
                    SendMediaKey(VK_MEDIA_PLAY_PAUSE);
                    isPlaying = !isPlaying;
                    Console.WriteLine($"Sent PLAY/PAUSE -> State: {(isPlaying ? "PLAYING" : "PAUSED")}");
                    break;

                case ConsoleKey.N:
                    SendMediaKey(VK_MEDIA_NEXT_TRACK);
                    isPlaying = true;
                    Console.WriteLine("Sent NEXT TRACK");
                    break;

                case ConsoleKey.B:
                    SendMediaKey(VK_MEDIA_PREV_TRACK);
                    isPlaying = true;
                    Console.WriteLine("Sent PREVIOUS TRACK");
                    break;

                case ConsoleKey.R:
                    repeatMode = (repeatMode + 1) % 3;
                    string rLabel = repeatMode == 0 ? "OFF" : repeatMode == 1 ? "ALL" : "ONE";
                    Console.WriteLine($"Repeat mode set to: {rLabel}");
                    break;
            }

            RenderSimulatedOled();
        }
    }

    private static void SendMediaKey(byte vk)
    {
        keybd_event(vk, 0, KEYEVENTF_EXTENDEDKEY, 0);
        keybd_event(vk, 0, KEYEVENTF_EXTENDEDKEY | KEYEVENTF_KEYUP, 0);
    }

    private static void RenderSimulatedOled()
    {
        string track = GetSpotifyWindowTitle();
        string status = isPlaying ? "PLAY" : "PAUSE";
        string rpt = repeatMode == 0 ? "RPT:OFF" : repeatMode == 1 ? "RPT:ALL" : "RPT:1";

        Console.WriteLine("--- [SIMULATED OLED] ---");
        Console.WriteLine($"Line 1: {Truncate(track, 21)}");
        Console.WriteLine($"Line 2: {status} | {rpt}");
        Console.WriteLine("------------------------\n");
    }

    private static string GetSpotifyWindowTitle()
    {
        var proc = Process.GetProcessesByName("Spotify")
            .FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.MainWindowTitle));

        if (proc == null) return "Spotify Not Open";

        string title = proc.MainWindowTitle;
        if (title.Equals("Spotify", StringComparison.OrdinalIgnoreCase) ||
            title.Equals("Spotify Free", StringComparison.OrdinalIgnoreCase))
        {
            return "Paused / Idle";
        }

        return title;
    }

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];
}