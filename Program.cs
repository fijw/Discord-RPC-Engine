using System;
using System.Runtime.InteropServices;
using System.Threading;
using DiscordRPC;
using DiscordRPC.Logging;
using Newtonsoft.Json;

class Program
{
    // DLL IMPORTS SECTION
    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern IntPtr GetConsoleWindow();

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
    // DLL IMPORTS SECTION


    private const int GWL_STYLE = -16;
    private const int WS_MAXIMIZEBOX = 0x00010000;


    // VARIABLES SECTION
    const string DISCORD_APP_ID = "1431884307386994721";
    static DiscordRpcClient client;


    static string logo
    = @"
         ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ 
        |___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|
                                                                                                         
                                                                                                         
         _                                                                                                   _   
        | |           ____  _                   _    _____ _____ _____    _____         _                   | |  
        | |          |    \|_|___ ___ ___ ___ _| |  | __  |  _  |     |  |   __|___ ___|_|___ ___           | |  
        | |          |  |  | |_ -|  _| . |  _| . |  |    -|   __|   --|  |   __|   | . | |   | -_|          | |  
        | |          |____/|_|___|___|___|_| |___|  |__|__|__|  |_____|  |_____|_|_|_  |_|_|_|___|          | |  
        |_|                                                                        |___|                    |_|  
         _              _ _                                                                                  _   
        | |     _____ _| | |_    _____                 _        _____         _ _         _   _             | |  
        | |    |     |_     _|  |     |___ ___ ___ ___| |___   |  _  |___ ___| |_|___ ___| |_|_|___ ___     | |  
        | |    |   --|_     _|  |   --| . |   |_ -| . | | -_|  |     | . | . | | |  _| .'|  _| | . |   |    | |  
        | |    |_____| |_|_|    |_____|___|_|_|___|___|_|___|  |__|__|  _|  _|_|_|___|__,|_| |_|___|_|_|    | |  
        |_|                                                          |_| |_|                                |_|  
         _                                                                                                   _   
        | |                                 _        _          _____     _                                 | |  
        | |                     _____ ___ _| |___   | |_ _ _   |  |  |___|_|___ ___ ___                     | |  
        | |                    |     | .'| . | -_|  | . | | |  |    -| .'| |  _| . |_ -|                    | |  
        | |                    |_|_|_|__,|___|___|  |___|_  |  |__|__|__,|_|_| |___|___|                    | |  
        |_|                                             |___|                                               |_|  
                                                                                                         
                                                                                                         
         ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ ___ 
        |___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|___|

    ";


    static int consoleHeight = 40;
    static int consoleWidth = 120;
    // VARIABLES SECTION


    // UTILITIES SECTION
    static async void ChangeDisplaySizeLoop()
    {
        // Constantly change the console's size as to lock it.
        while (true)
        {
            try
            {
                Console.SetWindowSize(consoleWidth, consoleHeight);

                Console.BufferWidth = consoleWidth;
                Console.BufferHeight = consoleHeight;
            }
            catch { continue; }
        }
    }
    // UTILITIES SECTION


    // MAIN SECTION
    static void Main()
    {
        // Start the display size loop thread.
        Thread DisplayLoopThread = new Thread(ChangeDisplaySizeLoop);
        DisplayLoopThread.Start();

        // Disable the maximize button.
        IntPtr hwnd = GetConsoleWindow();
        int style = GetWindowLong(hwnd, GWL_STYLE);
        SetWindowLong(hwnd, GWL_STYLE, style & ~WS_MAXIMIZEBOX);

        Console.WriteLine(logo);

        client = new DiscordRpcClient(DISCORD_APP_ID) { Logger = new ConsoleLogger(LogLevel.Info, true) };
        client.OnReady += (sender, e) => { Console.WriteLine("Connected to Discord as {0}", e.User.Username); };

        client.Initialize();

        client.SetPresence(
            new RichPresence()
            {
                Details = "My own custom C# RPC Engine!",
                State = "My important links are below.",

                Assets = new Assets()
                {
                    LargeImageKey = "prof_icon",
                    LargeImageText = "Kairos' C# RPC Engine",
                    SmallImageKey = "prof_icon"
                },

                Buttons = new Button[]
                {
                    new Button() { Label = "My GitHub", Url = "https://github.com/fijw" },
                    new Button() { Label = "My Roblox Account", Url = "https://www.roblox.com/users/5618502527/profile" }
                }
            }
        );

        Console.ReadLine();

        client.Dispose();
    }
    // MAIN SECTION
}
