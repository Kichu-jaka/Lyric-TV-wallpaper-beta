using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Microsoft.Win32;

namespace LyricTVWallpaperApp
{
    internal static class NativeWin32
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsZoomed(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
        public static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
        public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool SystemParametersInfo(int uAction, int uParam, StringBuilder lpvParam, int fuWinIni);

        public const int SPI_SETDESKWALLPAPER = 20;
        public const int SPI_GETDESKWALLPAPER = 115;
        public const int SPIF_UPDATEINIFILE = 0x01;
        public const int SPIF_SENDWININICHANGE = 0x02;

        public const int GWL_STYLE = -16;
        public const int GWL_EXSTYLE = -20;

        public const long WS_CAPTION = 0x00C00000L;
        public const long WS_THICKFRAME = 0x00040000L;
        public const long WS_BORDER = 0x00800000L;
        public const long WS_DLGFRAME = 0x00400000L;
        public const long WS_SYSMENU = 0x00080000L;
        public const long WS_MINIMIZEBOX = 0x00020000L;
        public const long WS_MAXIMIZEBOX = 0x00010000L;
        public const long WS_POPUP = 0x80000000L;
        public const long WS_CHILD = 0x40000000L;
        public const long WS_VISIBLE = 0x10000000L;
        public const long WS_CLIPSIBLINGS = 0x04000000L;

        public const long WS_EX_WINDOWEDGE = 0x00000100L;
        public const long WS_EX_CLIENTEDGE = 0x00000200L;
        public const long WS_EX_DLGMODALFRAME = 0x00000001L;
        public const long WS_EX_STATICEDGE = 0x00020000L;
        public const long WS_EX_APPWINDOW = 0x00040000L;
        public const long WS_EX_TOOLWINDOW = 0x00000080L;
        public const long WS_EX_NOACTIVATE = 0x08000000L;

        public const uint SWP_NOZORDER = 0x0004;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_FRAMECHANGED = 0x0020;
        public const uint SWP_SHOWWINDOW = 0x0040;
        public const int SW_RESTORE = 9;

        private static readonly HashSet<string> ShellClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Progman",
            "WorkerW",
            "Shell_TrayWnd",
            "Shell_SecondaryTrayWnd",
            "NotifyIconOverflowWindow",
            "TopLevelWindowForOverflowXamlIsland",
            "DV2ControlHost",
            "Windows.UI.Core.CoreWindow",
            "EdgeUiInputTopWndClass",
            "EdgeUiInputWndClass"
        };

        public static IntPtr GetWallpaperWorkerW()
        {
            IntPtr progman = FindWindow("Progman", null);
            if (progman == IntPtr.Zero) return IntPtr.Zero;

            IntPtr res;
            SendMessageTimeout(progman, 0x052C, new IntPtr(0xD), new IntPtr(0x1), 0, 1000, out res);
            SendMessageTimeout(progman, 0x052C, IntPtr.Zero, IntPtr.Zero, 0, 1000, out res);

            IntPtr workerw = IntPtr.Zero;
            EnumWindows((tophandle, topparamhandle) =>
            {
                IntPtr shellView = FindWindowEx(tophandle, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (shellView != IntPtr.Zero)
                {
                    workerw = FindWindowEx(IntPtr.Zero, tophandle, "WorkerW", null);
                }
                return true;
            }, IntPtr.Zero);

            if (workerw == IntPtr.Zero)
            {
                workerw = FindWindowEx(progman, IntPtr.Zero, "WorkerW", null);
            }
            return workerw;
        }

        public static void MakeBorderlessChild(IntPtr hwnd, IntPtr workerW, int relX, int relY, int width, int height)
        {
            long style = GetWindowLongPtr(hwnd, GWL_STYLE).ToInt64();
            style &= ~(WS_CAPTION | WS_THICKFRAME | WS_BORDER | WS_DLGFRAME | WS_SYSMENU | WS_MINIMIZEBOX | WS_MAXIMIZEBOX | WS_POPUP);
            style |= (WS_CHILD | WS_VISIBLE | WS_CLIPSIBLINGS);
            SetWindowLongPtr(hwnd, GWL_STYLE, (IntPtr)style);

            long exStyle = GetWindowLongPtr(hwnd, GWL_EXSTYLE).ToInt64();
            exStyle &= ~(WS_EX_WINDOWEDGE | WS_EX_CLIENTEDGE | WS_EX_DLGMODALFRAME | WS_EX_STATICEDGE | WS_EX_APPWINDOW);
            exStyle |= (WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE);
            SetWindowLongPtr(hwnd, GWL_EXSTYLE, (IntPtr)exStyle);

            int cornerDoNotRound = 1; // DWMWCP_DONOTROUND
            DwmSetWindowAttribute(hwnd, 33, ref cornerDoNotRound, sizeof(int));
            int borderNone = unchecked((int)0xFFFFFFFE); // DWMWA_COLOR_NONE
            DwmSetWindowAttribute(hwnd, 34, ref borderNone, sizeof(int));
            int ncrpDisabled = 1; // DWMNCRP_DISABLED
            DwmSetWindowAttribute(hwnd, 2, ref ncrpDisabled, sizeof(int));

            SetParent(hwnd, workerW);
            SetWindowPos(hwnd, IntPtr.Zero, relX, relY, width, height, SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED | SWP_SHOWWINDOW);
        }

        public static string GetTitle(IntPtr hwnd)
        {
            int len = GetWindowTextLength(hwnd);
            if (len <= 0) return "";
            var sb = new StringBuilder(len + 1);
            GetWindowText(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }

        public static IntPtr FindVisibleWindowByTitle(string titleContains, string excludeContains, IntPtr excludeHwnd)
        {
            IntPtr found = IntPtr.Zero;
            EnumWindows((hwnd, lParam) =>
            {
                if (hwnd == excludeHwnd || !IsWindowVisible(hwnd)) return true;
                string title = GetTitle(hwnd);
                if (string.IsNullOrEmpty(title)) return true;
                if (!string.IsNullOrEmpty(excludeContains) && title.IndexOf(excludeContains, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
                if (title.IndexOf(titleContains, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    RECT r;
                    if (GetWindowRect(hwnd, out r) && (r.Right - r.Left) > 200 && (r.Bottom - r.Top) > 150)
                    {
                        found = hwnd;
                        return false;
                    }
                }
                return true;
            }, IntPtr.Zero);
            return found;
        }

        public static IntPtr FindVisibleWindowForPidSet(HashSet<int> pids, IntPtr excludeHwnd)
        {
            IntPtr found = IntPtr.Zero;
            EnumWindows((hwnd, lParam) =>
            {
                if (hwnd == excludeHwnd || !IsWindowVisible(hwnd)) return true;
                uint pid;
                GetWindowThreadProcessId(hwnd, out pid);
                if (pids.Contains((int)pid))
                {
                    RECT r;
                    if (GetWindowRect(hwnd, out r) && (r.Right - r.Left) > 200 && (r.Bottom - r.Top) > 150)
                    {
                        found = hwnd;
                        return false;
                    }
                }
                return true;
            }, IntPtr.Zero);
            return found;
        }

        public static string FindBlockingOpenApp(IntPtr wallpaperHwnd, string pauseMode, bool ignoreConsole, int screenArea)
        {
            if (string.Equals(pauseMode, "off", StringComparison.OrdinalIgnoreCase)) return "";
            bool onlyMaximized = string.Equals(pauseMode, "maximized", StringComparison.OrdinalIgnoreCase);
            string blocker = "";

            EnumWindows((hwnd, lParam) =>
            {
                if (hwnd == wallpaperHwnd) return true;
                if (!IsWindowVisible(hwnd) || IsIconic(hwnd)) return true;

                int cloaked = 0;
                if (DwmGetWindowAttribute(hwnd, 14, out cloaked, sizeof(int)) == 0 && cloaked != 0) return true;

                long exStyle = GetWindowLongPtr(hwnd, GWL_EXSTYLE).ToInt64();
                if ((exStyle & WS_EX_TOOLWINDOW) != 0) return true;

                var clsSb = new StringBuilder(128);
                GetClassName(hwnd, clsSb, clsSb.Capacity);
                string cls = clsSb.ToString();
                if (ShellClasses.Contains(cls)) return true;

                string title = GetTitle(hwnd).Trim();
                if (string.IsNullOrEmpty(title)) return true;

                if (ignoreConsole && title.IndexOf("Lyric TV Wallpaper Console", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }

                RECT r;
                if (!GetWindowRect(hwnd, out r)) return true;
                int w = r.Right - r.Left;
                int h = r.Bottom - r.Top;
                if (w < 160 || h < 100) return true;

                if (onlyMaximized)
                {
                    long area = (long)w * (long)h;
                    if (!IsZoomed(hwnd) && area < (long)(screenArea * 0.72)) return true;
                }

                blocker = title;
                return false;
            }, IntPtr.Zero);

            return blocker;
        }
    }

    internal sealed class AppConfig
    {
        public int port = 41937;
        public string template = "fav-mix";
        public string coreRepoPath = "";
        public string pauseMode = "any-app";
        public bool ignoreConsoleWindow = true;
        public int fps = 30;
        public double dprCap = 1.0;
        public string fxLevel = "full";
        public int glowIntensity = 100;
        public string revealMode = "type";
        public List<string> favorites = new List<string>();
        public bool checkUpdatesOnStart = true;
        public int updateIntervalMinutes = 360;
    }

    internal static class Program
    {
        private const string WpRepo = "Kichu-jaka/Lyric-TV-wallpaper-beta";
        private const string CoreRepo = "Kichu-jaka/Lyric-TV-beta-";
        private const string MutexName = @"Local\LyricTV_LiveWallpaper_Engine";

        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = 8 * 1024 * 1024 };
        private static readonly object ConfigLock = new object();

        private static string _wpDir;
        private static string _configPath;
        private static string _uiDir;
        private static string _appDataDir;
        private static string _wpProfileDir;
        private static string _consoleProfileDir;
        private static string _updateStatePath;
        private static string _backupPathFile;
        private static string _backupImgFile;

        private static AppConfig _cfg;
        private static Process _ownedServerProc;
        private static IntPtr _wallpaperHwnd = IntPtr.Zero;
        private static IntPtr _consoleHwnd = IntPtr.Zero;
        private static bool _wallpaperRunning = false;
        private static bool _isPaused = false;
        private static string _pauseReason = "";
        private static string _latestAlertUrl = "https://github.com/" + WpRepo + "/commits/main";

        private static HttpListener _consoleListener;
        private static int _consolePort = 41938;
        private static volatile bool _shuttingDown = false;

        private static NotifyIcon _tray;
        private static MenuItem _tplMenu;
        private static MenuItem _miToggleWp;
        private static System.Windows.Forms.Timer _monitorTimer;
        private static System.Windows.Forms.Timer _updTimer;

        private static readonly string[][] TemplateChoices = new string[][]
        {
            new string[] { "crt-vcr", "1. Midnight CRT" },
            new string[] { "constellation", "2. Starlight Constellation" },
            new string[] { "rose-briar", "3. Briar & Rose" },
            new string[] { "kinetic-pop", "4. Kinetic Pop" },
            new string[] { "fisheye-3d", "5. Fisheye 3D" },
            new string[] { "newsprint-cut", "6. Newsprint Match-Cut" },
            new string[] { "fav-mix", "7. Favourite Mix (Auto)" }
        };

        [STAThread]
        private static int Main(string[] args)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            _wpDir = AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar);
            _configPath = Path.Combine(_wpDir, "config.json");
            _uiDir = Path.Combine(_wpDir, "console-ui");
            _appDataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LyricTV");
            _wpProfileDir = Path.Combine(_appDataDir, "WallpaperProfile");
            _consoleProfileDir = Path.Combine(_appDataDir, "ConsoleProfile");
            _updateStatePath = Path.Combine(_appDataDir, "update_state.json");
            _backupPathFile = Path.Combine(_appDataDir, "backup_wallpaper_path.txt");
            _backupImgFile = Path.Combine(_appDataDir, "TranscodedWallpaper_backup.jpg");

            Directory.CreateDirectory(_appDataDir);
            Directory.CreateDirectory(_wpProfileDir);
            Directory.CreateDirectory(_consoleProfileDir);

            bool openConsoleArg = false;
            bool stopArg = false;
            bool restoreArg = false;
            foreach (string a in args)
            {
                if (string.Equals(a, "--console", StringComparison.OrdinalIgnoreCase)) openConsoleArg = true;
                if (string.Equals(a, "--stop", StringComparison.OrdinalIgnoreCase)) stopArg = true;
                if (string.Equals(a, "--restore-wallpaper", StringComparison.OrdinalIgnoreCase)) restoreArg = true;
            }

            if (restoreArg)
            {
                StopExistingEngine();
                string restored = RestoreDesktopWallpaper();
                if (!string.IsNullOrEmpty(restored))
                {
                    MessageBox.Show("Restored desktop wallpaper:\n" + restored, "Lyric TV Wallpaper", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Could not find a saved wallpaper file automatically. Opening Windows Background Settings so you can pick your image.", "Lyric TV Wallpaper", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    try { Process.Start(new ProcessStartInfo { FileName = "ms-settings:personalization-background", UseShellExecute = true }); } catch { }
                }
                return 0;
            }

            if (stopArg)
            {
                StopExistingEngine();
                return 0;
            }

            bool createdNew;
            using (var mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    // Already running: signal existing instance via local console port or focus console
                    SignalExistingInstance(openConsoleArg);
                    return 0;
                }

                _cfg = LoadConfig();
                StartConsoleHttpServer();
                SetupTrayIcon();

                if (!EnsureCoreServer())
                {
                    MessageBox.Show(
                        "Could not start or connect to Lyric TV backend on http://127.0.0.1:" + _cfg.port + "/.\nMake sure Lyric-TV-beta- is nearby or allow downloading it from GitHub.",
                        "Lyric TV Wallpaper",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    StartWallpaperWindow();
                }

                if (openConsoleArg)
                {
                    OpenConsoleWindow();
                }

                StartTimers();
                Application.Run();
                ShutdownAll();
                return 0;
            }
        }

        private static string CoreBaseUrl
        {
            get { return "http://127.0.0.1:" + _cfg.port + "/"; }
        }

        private static void StopExistingEngine()
        {
            for (int p = 41938; p <= 41945; p++)
            {
                try
                {
                    var req = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:" + p + "/api/console/exit");
                    req.Method = "POST";
                    req.ContentLength = 0;
                    req.Timeout = 800;
                    using (req.GetResponse()) { }
                    return;
                }
                catch { }
            }
        }

        private static void SignalExistingInstance(bool openConsole)
        {
            for (int p = 41938; p <= 41945; p++)
            {
                try
                {
                    if (!openConsole)
                    {
                        var wpReq = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:" + p + "/api/console/wallpaper");
                        wpReq.Method = "POST";
                        byte[] body = Encoding.UTF8.GetBytes("{\"action\":\"start\"}");
                        wpReq.ContentType = "application/json";
                        wpReq.ContentLength = body.Length;
                        wpReq.Timeout = 1200;
                        using (var s = wpReq.GetRequestStream()) { s.Write(body, 0, body.Length); }
                        using (wpReq.GetResponse()) { }
                    }
                    var req = (HttpWebRequest)WebRequest.Create("http://127.0.0.1:" + p + "/api/console/open");
                    req.Method = "POST";
                    req.ContentLength = 0;
                    req.Timeout = 900;
                    using (req.GetResponse()) { }
                    return;
                }
                catch { }
            }
            MessageBox.Show("Lyric TV Live Wallpaper is already running in the system tray.", "Lyric TV Wallpaper", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static AppConfig LoadConfig()
        {
            lock (ConfigLock)
            {
                var c = new AppConfig();
                if (!File.Exists(_configPath)) return c;
                try
                {
                    string raw = File.ReadAllText(_configPath, Encoding.UTF8);
                    var d = Json.Deserialize<Dictionary<string, object>>(raw);
                    if (d != null)
                    {
                        if (d.ContainsKey("port") && d["port"] != null) c.port = Convert.ToInt32(d["port"]);
                        if (d.ContainsKey("template") && d["template"] != null) c.template = Convert.ToString(d["template"]);
                        if (d.ContainsKey("coreRepoPath") && d["coreRepoPath"] != null) c.coreRepoPath = Convert.ToString(d["coreRepoPath"]);
                        if (d.ContainsKey("pauseMode") && d["pauseMode"] != null) c.pauseMode = Convert.ToString(d["pauseMode"]);
                        if (d.ContainsKey("ignoreConsoleWindow") && d["ignoreConsoleWindow"] != null) c.ignoreConsoleWindow = Convert.ToBoolean(d["ignoreConsoleWindow"]);
                        if (d.ContainsKey("fps") && d["fps"] != null) c.fps = Math.Max(10, Math.Min(60, Convert.ToInt32(d["fps"])));
                        if (d.ContainsKey("dprCap") && d["dprCap"] != null) c.dprCap = Math.Max(0.75, Math.Min(1.5, Convert.ToDouble(d["dprCap"])));
                        if (d.ContainsKey("fxLevel") && d["fxLevel"] != null) c.fxLevel = Convert.ToString(d["fxLevel"]);
                        if (d.ContainsKey("glowIntensity") && d["glowIntensity"] != null) c.glowIntensity = Math.Max(0, Math.Min(180, Convert.ToInt32(d["glowIntensity"])));
                        if (d.ContainsKey("revealMode") && d["revealMode"] != null) c.revealMode = Convert.ToString(d["revealMode"]);
                        if (d.ContainsKey("checkUpdatesOnStart") && d["checkUpdatesOnStart"] != null) c.checkUpdatesOnStart = Convert.ToBoolean(d["checkUpdatesOnStart"]);
                        if (d.ContainsKey("updateIntervalMinutes") && d["updateIntervalMinutes"] != null) c.updateIntervalMinutes = Math.Max(15, Convert.ToInt32(d["updateIntervalMinutes"]));
                        if (d.ContainsKey("favorites") && d["favorites"] is ArrayList)
                        {
                            var favList = new List<string>();
                            foreach (object item in (ArrayList)d["favorites"])
                            {
                                string s = Convert.ToString(item);
                                if (!string.IsNullOrEmpty(s) && !favList.Contains(s)) favList.Add(s);
                            }
                            c.favorites = favList;
                        }
                    }
                }
                catch { }
                return c;
            }
        }

        private static void SaveConfig()
        {
            lock (ConfigLock)
            {
                try
                {
                    var dict = ConfigToDict(_cfg);
                    File.WriteAllText(_configPath, Json.Serialize(dict), Encoding.UTF8);
                }
                catch { }
            }
        }

        private static Dictionary<string, object> ConfigToDict(AppConfig c)
        {
            return new Dictionary<string, object>
            {
                { "port", c.port },
                { "template", c.template },
                { "coreRepoPath", c.coreRepoPath },
                { "pauseMode", c.pauseMode },
                { "ignoreConsoleWindow", c.ignoreConsoleWindow },
                { "fps", c.fps },
                { "dprCap", c.dprCap },
                { "fxLevel", c.fxLevel },
                { "glowIntensity", c.glowIntensity },
                { "revealMode", c.revealMode },
                { "favorites", c.favorites.ToArray() },
                { "checkUpdatesOnStart", c.checkUpdatesOnStart },
                { "updateIntervalMinutes", c.updateIntervalMinutes }
            };
        }

        private static bool HttpGetOk(string url, int timeoutMs)
        {
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "GET";
                req.Timeout = timeoutMs;
                using (var resp = (HttpWebResponse)req.GetResponse())
                {
                    return (int)resp.StatusCode == 200;
                }
            }
            catch { return false; }
        }

        private static string HttpGetText(string url, int timeoutMs)
        {
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.Timeout = timeoutMs;
            req.UserAgent = "LyricTV-Wallpaper/2.0";
            req.Accept = "application/vnd.github+json";
            using (var resp = (HttpWebResponse)req.GetResponse())
            using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
            {
                return sr.ReadToEnd();
            }
        }

        private static bool HttpPostJson(string url, string jsonBody, int timeoutMs)
        {
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(jsonBody ?? "");
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.Method = "POST";
                req.ContentType = "application/json; charset=utf-8";
                req.ContentLength = bytes.Length;
                req.Timeout = timeoutMs;
                using (var s = req.GetRequestStream())
                {
                    if (bytes.Length > 0) s.Write(bytes, 0, bytes.Length);
                }
                using (var resp = (HttpWebResponse)req.GetResponse())
                {
                    return (int)resp.StatusCode >= 200 && (int)resp.StatusCode < 300;
                }
            }
            catch { return false; }
        }

        private static string FindCoreServerScript()
        {
            var candidates = new List<string>();
            if (!string.IsNullOrEmpty(_cfg.coreRepoPath))
            {
                candidates.Add(Path.Combine(_cfg.coreRepoPath, "server.ps1"));
            }
            string parent = Path.GetDirectoryName(_wpDir);
            if (!string.IsNullOrEmpty(parent))
            {
                candidates.Add(Path.Combine(parent, @"Lyric-TV-beta--main\Lyric-TV-beta--main\server.ps1"));
                candidates.Add(Path.Combine(parent, @"Lyric-TV-beta--main\server.ps1"));
                candidates.Add(Path.Combine(parent, @"Lyric-TV-beta-\server.ps1"));
            }
            candidates.Add(Path.Combine(_wpDir, @"core\Lyric-TV-beta--main\server.ps1"));
            candidates.Add(Path.Combine(_wpDir, @"core\Lyric-TV-beta-\server.ps1"));
            candidates.Add(Path.Combine(_wpDir, @"core\server.ps1"));

            foreach (string c in candidates)
            {
                if (File.Exists(c)) return c;
            }
            return null;
        }

        private static bool EnsureCoreServer()
        {
            string serverScript = FindCoreServerScript();
            if (HttpGetOk(CoreBaseUrl + "api/state", 900))
            {
                if (HttpGetOk(CoreBaseUrl + "api/wallpaper", 900) || string.IsNullOrEmpty(serverScript))
                {
                    return true;
                }
                // Stale server.ps1 running without /api/wallpaper: restart cleanly
                HttpPostJson(CoreBaseUrl + "api/shutdown", "", 1500);
                var swDown = Stopwatch.StartNew();
                while (swDown.ElapsedMilliseconds < 3500 && HttpGetOk(CoreBaseUrl + "api/state", 400))
                {
                    Thread.Sleep(150);
                }
            }

            if (string.IsNullOrEmpty(serverScript))
            {
                DialogResult ans = MessageBox.Show(
                    "Could not find Lyric TV core server (server.ps1) locally.\n\nDownload it now from GitHub (" + CoreRepo + ")?",
                    "Lyric TV Wallpaper",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
                if (ans != DialogResult.Yes) return false;

                try
                {
                    string coreDir = Path.Combine(_wpDir, "core");
                    Directory.CreateDirectory(coreDir);
                    string zipPath = Path.Combine(Path.GetTempPath(), "LyricTV_Core_Init.zip");
                    using (var wc = new WebClient())
                    {
                        wc.Headers.Add("User-Agent", "LyricTV-Wallpaper/2.0");
                        wc.DownloadFile("https://github.com/" + CoreRepo + "/archive/refs/heads/main.zip", zipPath);
                    }
                    // Extract via PowerShell Expand-Archive for .NET 4.0 compatibility
                    var exPsi = new ProcessStartInfo
                    {
                        FileName = "powershell.exe",
                        Arguments = string.Format("-NoProfile -ExecutionPolicy Bypass -Command \"Expand-Archive -Path '{0}' -DestinationPath '{1}' -Force\"", zipPath, coreDir),
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        WindowStyle = ProcessWindowStyle.Hidden
                    };
                    var exProc = Process.Start(exPsi);
                    if (exProc != null) exProc.WaitForExit(30000);
                    serverScript = FindCoreServerScript();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Download failed: " + ex.Message, "Lyric TV Wallpaper", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            if (string.IsNullOrEmpty(serverScript)) return false;

            _cfg.coreRepoPath = Path.GetDirectoryName(serverScript);
            SaveConfig();

            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = string.Format("-NoProfile -ExecutionPolicy Bypass -File \"{0}\" -Port {1} -NoBrowser", serverScript, _cfg.port),
                WorkingDirectory = Path.GetDirectoryName(serverScript),
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };
            _ownedServerProc = Process.Start(psi);

            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < 18000 && !_shuttingDown)
            {
                if (HttpGetOk(CoreBaseUrl + "api/state", 600)) return true;
                if (_ownedServerProc != null && _ownedServerProc.HasExited) return false;
                Thread.Sleep(200);
            }
            return HttpGetOk(CoreBaseUrl + "api/state", 800);
        }

        private static string FindEdgePath()
        {
            string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            string pf64 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            string[] candidates = new string[]
            {
                Path.Combine(pf86, @"Microsoft\Edge\Application\msedge.exe"),
                Path.Combine(pf64, @"Microsoft\Edge\Application\msedge.exe")
            };
            foreach (string c in candidates)
            {
                if (!string.IsNullOrEmpty(c) && File.Exists(c)) return c;
            }
            return null;
        }

        private static void TryDeleteStaleProfileLocks(string profileDir)
        {
            string[] locks = new string[] { "SingletonLock", "SingletonSocket", "SingletonCookie" };
            foreach (string name in locks)
            {
                try
                {
                    string p = Path.Combine(profileDir, name);
                    if (File.Exists(p)) File.Delete(p);
                }
                catch { }
            }
        }

        private static bool SyncAllSettingsToServer()
        {
            var payload = new Dictionary<string, object>
            {
                { "paused", _isPaused },
                { "pauseReason", _pauseReason },
                { "template", _cfg.template },
                { "fps", _cfg.fps },
                { "dprCap", _cfg.dprCap },
                { "fxLevel", _cfg.fxLevel },
                { "glowIntensity", _cfg.glowIntensity },
                { "revealMode", _cfg.revealMode },
                { "favorites", _cfg.favorites.ToArray() }
            };
            return HttpPostJson(CoreBaseUrl + "api/wallpaper", Json.Serialize(payload), 1500);
        }

        private static string GetCurrentDesktopWallpaperPath()
        {
            try
            {
                var sb = new StringBuilder(512);
                if (NativeWin32.SystemParametersInfo(NativeWin32.SPI_GETDESKWALLPAPER, sb.Capacity, sb, 0))
                {
                    string p = sb.ToString().Trim();
                    if (!string.IsNullOrEmpty(p) && File.Exists(p)) return p;
                }
            }
            catch { }
            try
            {
                object v = Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Desktop", "Wallpaper", null);
                string rp = v != null ? Convert.ToString(v).Trim() : "";
                if (!string.IsNullOrEmpty(rp) && File.Exists(rp)) return rp;
            }
            catch { }
            return "";
        }

        private static string FindRecoverableWallpaperPath()
        {
            try
            {
                if (File.Exists(_backupPathFile))
                {
                    string saved = File.ReadAllText(_backupPathFile, Encoding.UTF8).Trim();
                    if (!string.IsNullOrEmpty(saved) && File.Exists(saved)) return saved;
                }
            }
            catch { }

            string current = GetCurrentDesktopWallpaperPath();
            if (!string.IsNullOrEmpty(current)) return current;

            try
            {
                for (int i = 0; i <= 4; i++)
                {
                    object hv = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Wallpapers", "BackgroundHistoryPath" + i, null);
                    string hp = hv != null ? Convert.ToString(hv).Trim() : "";
                    if (!string.IsNullOrEmpty(hp) && File.Exists(hp) && hp.IndexOf("LyricTV", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        return hp;
                    }
                }
            }
            catch { }

            try
            {
                object rawObj = Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Desktop", "TranscodedImageCache", null);
                byte[] bytes = rawObj as byte[];
                if (bytes != null && bytes.Length > 24)
                {
                    string decoded = Encoding.Unicode.GetString(bytes);
                    var m = System.Text.RegularExpressions.Regex.Match(decoded, @"[A-Za-z]:\\[^\x00\r\n]+?\.(jpg|jpeg|png|bmp|gif|webp)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    if (m.Success && File.Exists(m.Value)) return m.Value;
                }
            }
            catch { }

            try
            {
                if (File.Exists(_backupImgFile)) return _backupImgFile;
            }
            catch { }

            try
            {
                string themesDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Themes");
                string transcoded = Path.Combine(themesDir, "TranscodedWallpaper");
                if (File.Exists(transcoded) && new FileInfo(transcoded).Length > 1024)
                {
                    File.Copy(transcoded, _backupImgFile, true);
                    return _backupImgFile;
                }
                string cachedDir = Path.Combine(themesDir, "CachedFiles");
                if (Directory.Exists(cachedDir))
                {
                    string[] files = Directory.GetFiles(cachedDir, "CachedImage_*.*");
                    if (files.Length > 0) return files[0];
                }
            }
            catch { }

            return "";
        }

        private static void BackupCurrentDesktopWallpaper()
        {
            try
            {
                string cur = GetCurrentDesktopWallpaperPath();
                if (!string.IsNullOrEmpty(cur) && cur.IndexOf("TranscodedWallpaper", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    File.WriteAllText(_backupPathFile, cur, Encoding.UTF8);
                }
                string transcoded = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\Windows\Themes\TranscodedWallpaper");
                if (File.Exists(transcoded) && new FileInfo(transcoded).Length > 1024 && !File.Exists(_backupImgFile))
                {
                    File.Copy(transcoded, _backupImgFile, false);
                }
            }
            catch { }
        }

        private static string RestoreDesktopWallpaper()
        {
            string target = FindRecoverableWallpaperPath();
            if (!string.IsNullOrEmpty(target) && File.Exists(target))
            {
                try
                {
                    NativeWin32.SystemParametersInfo(
                        NativeWin32.SPI_SETDESKWALLPAPER,
                        0,
                        target,
                        NativeWin32.SPIF_UPDATEINIFILE | NativeWin32.SPIF_SENDWININICHANGE
                    );
                    return target;
                }
                catch { }
            }
            return "";
        }

        private static void StopWallpaperWindow(bool restoreDesktop)
        {
            if (_wallpaperHwnd != IntPtr.Zero && NativeWin32.IsWindow(_wallpaperHwnd))
            {
                uint pid;
                NativeWin32.GetWindowThreadProcessId(_wallpaperHwnd, out pid);
                try
                {
                    Process proc = Process.GetProcessById((int)pid);
                    if (!proc.HasExited)
                    {
                        proc.CloseMainWindow();
                        if (!proc.WaitForExit(1000)) proc.Kill();
                    }
                }
                catch { }
            }
            _wallpaperHwnd = IntPtr.Zero;
            _wallpaperRunning = false;
            if (restoreDesktop)
            {
                RestoreDesktopWallpaper();
            }
        }

        private static bool StartWallpaperWindow()
        {
            BackupCurrentDesktopWallpaper();
            StopWallpaperWindow(false);
            string edge = FindEdgePath();
            if (string.IsNullOrEmpty(edge))
            {
                MessageBox.Show("Microsoft Edge (msedge.exe) is required to render Lyric TV Wallpaper.", "Lyric TV Wallpaper", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            Rectangle bounds = Screen.PrimaryScreen.Bounds;
            string url = string.Format(
                "{0}?wallpaper=1&template={1}&fps={2}&dpr={3}",
                CoreBaseUrl,
                Uri.EscapeDataString(_cfg.template ?? "fav-mix"),
                _cfg.fps,
                _cfg.dprCap.ToString(System.Globalization.CultureInfo.InvariantCulture)
            );

            for (int attempt = 0; attempt < 2; attempt++)
            {
                TryDeleteStaleProfileLocks(_wpProfileDir);
                HashSet<int> beforePids = SnapshotEdgePids();

                string args = string.Format(
                    "--app=\"{0}\" --new-window --user-data-dir=\"{1}\" --window-position={2},{3} --window-size={4},{5} --no-first-run --no-default-browser-check --disable-background-mode --mute-audio --disable-extensions --disable-sync --disable-background-networking --disable-component-update --disable-domain-reliability --disable-features=msEdgeSidebarV2,EdgeCollections",
                    url, _wpProfileDir, bounds.X, bounds.Y, bounds.Width, bounds.Height
                );

                Process launched = Process.Start(new ProcessStartInfo { FileName = edge, Arguments = args, UseShellExecute = false });
                IntPtr hwnd = WaitForEdgeWindow(beforePids, launched, "LyricTV", "Wallpaper Console", _consoleHwnd, 10000);
                if (hwnd != IntPtr.Zero)
                {
                    IntPtr workerW = NativeWin32.GetWallpaperWorkerW();
                    if (workerW != IntPtr.Zero)
                    {
                        NativeWin32.RECT wRect;
                        NativeWin32.GetWindowRect(workerW, out wRect);
                        int relX = bounds.X - wRect.Left;
                        int relY = bounds.Y - wRect.Top;
                        NativeWin32.MakeBorderlessChild(hwnd, workerW, relX, relY, bounds.Width, bounds.Height);
                    }
                    _wallpaperHwnd = hwnd;
                    _wallpaperRunning = true;
                    SyncAllSettingsToServer();
                    UpdateTrayState();
                    return true;
                }
                Thread.Sleep(300);
            }

            UpdateTrayState();
            return false;
        }

        private static void OpenConsoleWindow()
        {
            // If Console window is already open, restore and focus it cleanly!
            IntPtr existing = (_consoleHwnd != IntPtr.Zero && NativeWin32.IsWindow(_consoleHwnd))
                ? _consoleHwnd
                : NativeWin32.FindVisibleWindowByTitle("Lyric TV Wallpaper Console", null, _wallpaperHwnd);

            if (existing != IntPtr.Zero)
            {
                _consoleHwnd = existing;
                NativeWin32.ShowWindow(existing, NativeWin32.SW_RESTORE);
                NativeWin32.SetForegroundWindow(existing);
                return;
            }

            string edge = FindEdgePath();
            string url = "http://127.0.0.1:" + _consolePort + "/";
            if (string.IsNullOrEmpty(edge))
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
                return;
            }

            TryDeleteStaleProfileLocks(_consoleProfileDir);
            HashSet<int> beforePids = SnapshotEdgePids();
            string args = string.Format(
                "--app=\"{0}\" --new-window --user-data-dir=\"{1}\" --window-size=980,720 --no-first-run --no-default-browser-check",
                url, _consoleProfileDir
            );

            Process launched = Process.Start(new ProcessStartInfo { FileName = edge, Arguments = args, UseShellExecute = false });
            IntPtr hwnd = WaitForEdgeWindow(beforePids, launched, "Lyric TV Wallpaper Console", null, _wallpaperHwnd, 8000);
            if (hwnd != IntPtr.Zero)
            {
                _consoleHwnd = hwnd;
                NativeWin32.SetForegroundWindow(hwnd);
            }
        }

        private static HashSet<int> SnapshotEdgePids()
        {
            var set = new HashSet<int>();
            try
            {
                foreach (Process p in Process.GetProcessesByName("msedge")) set.Add(p.Id);
            }
            catch { }
            return set;
        }

        private static IntPtr WaitForEdgeWindow(HashSet<int> beforePids, Process launched, string titleHint, string excludeTitle, IntPtr excludeHwnd, int timeoutMs)
        {
            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs && !_shuttingDown)
            {
                IntPtr byTitle = NativeWin32.FindVisibleWindowByTitle(titleHint, excludeTitle, excludeHwnd);
                if (byTitle != IntPtr.Zero) return byTitle;

                var newPids = new HashSet<int>();
                if (launched != null)
                {
                    try { if (!launched.HasExited) newPids.Add(launched.Id); } catch { }
                }
                try
                {
                    foreach (Process p in Process.GetProcessesByName("msedge"))
                    {
                        if (!beforePids.Contains(p.Id)) newPids.Add(p.Id);
                    }
                }
                catch { }

                if (newPids.Count > 0)
                {
                    IntPtr byPid = NativeWin32.FindVisibleWindowForPidSet(newPids, excludeHwnd);
                    if (byPid != IntPtr.Zero) return byPid;
                }
                Thread.Sleep(120);
            }
            return IntPtr.Zero;
        }

        private static void StartConsoleHttpServer()
        {
            for (int port = 41938; port <= 41945; port++)
            {
                try
                {
                    var l = new HttpListener();
                    l.Prefixes.Add("http://127.0.0.1:" + port + "/");
                    l.Start();
                    _consoleListener = l;
                    _consolePort = port;
                    break;
                }
                catch { }
            }
            if (_consoleListener == null) return;

            var t = new Thread(ConsoleAcceptLoop) { IsBackground = true };
            t.Start();
        }

        private static void ConsoleAcceptLoop()
        {
            while (!_shuttingDown && _consoleListener != null && _consoleListener.IsListening)
            {
                try
                {
                    HttpListenerContext ctx = _consoleListener.GetContext();
                    ThreadPool.QueueUserWorkItem(_ => HandleConsoleRequest(ctx));
                }
                catch
                {
                    if (_shuttingDown) break;
                }
            }
        }

        private static void HandleConsoleRequest(HttpListenerContext ctx)
        {
            HttpListenerRequest req = ctx.Request;
            HttpListenerResponse res = ctx.Response;
            res.Headers.Add("Cache-Control", "no-store");

            try
            {
                string path = req.Url.AbsolutePath;

                if (path == "/api/console/config")
                {
                    if (req.HttpMethod == "POST")
                    {
                        using (var sr = new StreamReader(req.InputStream, Encoding.UTF8))
                        {
                            string body = sr.ReadToEnd();
                            var inc = Json.Deserialize<Dictionary<string, object>>(body);
                            if (inc != null)
                            {
                                lock (ConfigLock)
                                {
                                    if (inc.ContainsKey("template") && inc["template"] != null) _cfg.template = Convert.ToString(inc["template"]);
                                    if (inc.ContainsKey("pauseMode") && inc["pauseMode"] != null) _cfg.pauseMode = Convert.ToString(inc["pauseMode"]);
                                    if (inc.ContainsKey("ignoreConsoleWindow") && inc["ignoreConsoleWindow"] != null) _cfg.ignoreConsoleWindow = Convert.ToBoolean(inc["ignoreConsoleWindow"]);
                                    if (inc.ContainsKey("fps") && inc["fps"] != null) _cfg.fps = Math.Max(10, Math.Min(60, Convert.ToInt32(inc["fps"])));
                                    if (inc.ContainsKey("dprCap") && inc["dprCap"] != null) _cfg.dprCap = Math.Max(0.75, Math.Min(1.5, Convert.ToDouble(inc["dprCap"])));
                                    if (inc.ContainsKey("fxLevel") && inc["fxLevel"] != null) _cfg.fxLevel = Convert.ToString(inc["fxLevel"]);
                                    if (inc.ContainsKey("glowIntensity") && inc["glowIntensity"] != null) _cfg.glowIntensity = Math.Max(0, Math.Min(180, Convert.ToInt32(inc["glowIntensity"])));
                                    if (inc.ContainsKey("revealMode") && inc["revealMode"] != null) _cfg.revealMode = Convert.ToString(inc["revealMode"]);
                                    if (inc.ContainsKey("checkUpdatesOnStart") && inc["checkUpdatesOnStart"] != null) _cfg.checkUpdatesOnStart = Convert.ToBoolean(inc["checkUpdatesOnStart"]);
                                    if (inc.ContainsKey("favorites") && inc["favorites"] is ArrayList)
                                    {
                                        var favs = new List<string>();
                                        foreach (object item in (ArrayList)inc["favorites"])
                                        {
                                            string s = Convert.ToString(item);
                                            if (!string.IsNullOrEmpty(s) && !favs.Contains(s)) favs.Add(s);
                                        }
                                        _cfg.favorites = favs;
                                    }
                                }
                                SaveConfig();
                                UpdateTrayTemplateChecks();
                            }
                        }
                        bool synced = SyncAllSettingsToServer();
                        WriteJson(res, 200, new Dictionary<string, object> { { "config", ConfigToDict(_cfg) }, { "backendSynced", synced } });
                    }
                    else
                    {
                        WriteJson(res, 200, ConfigToDict(_cfg));
                    }
                    return;
                }

                if (path == "/api/console/status")
                {
                    bool serverUp = false;
                    string trackText = "Idle";
                    try
                    {
                        string stRaw = HttpGetText(CoreBaseUrl + "api/state", 900);
                        var st = Json.Deserialize<Dictionary<string, object>>(stRaw);
                        serverUp = true;
                        if (st != null && st.ContainsKey("hasSession") && Convert.ToBoolean(st["hasSession"]))
                        {
                            string art = st.ContainsKey("artist") ? Convert.ToString(st["artist"]) : "";
                            string tit = st.ContainsKey("title") ? Convert.ToString(st["title"]) : "";
                            string sta = st.ContainsKey("status") ? Convert.ToString(st["status"]) : "";
                            if (!string.IsNullOrEmpty(tit)) trackText = art + " - " + tit + " [" + sta + "]";
                        }
                        else
                        {
                            trackText = "Demo / Idle";
                        }
                    }
                    catch { }

                    bool wpAlive = _wallpaperRunning && _wallpaperHwnd != IntPtr.Zero && NativeWin32.IsWindow(_wallpaperHwnd);
                    WriteJson(res, 200, new Dictionary<string, object>
                    {
                        { "serverUp", serverUp },
                        { "trackText", trackText },
                        { "wpHostRunning", wpAlive },
                        { "wpPaused", _isPaused },
                        { "wpReason", _pauseReason }
                    });
                    return;
                }

                if (path == "/api/console/wallpaper" && req.HttpMethod == "POST")
                {
                    string act = req.QueryString["action"] ?? "";
                    if (act == "stop")
                    {
                        StopWallpaperWindow(true);
                        UpdateTrayState();
                    }
                    else
                    {
                        if (EnsureCoreServer()) StartWallpaperWindow();
                    }
                    WriteJson(res, 200, new Dictionary<string, object> { { "ok", true } });
                    return;
                }

                if (path == "/api/console/open" && req.HttpMethod == "POST")
                {
                    ThreadPool.QueueUserWorkItem(_ => OpenConsoleWindow());
                    WriteJson(res, 200, new Dictionary<string, object> { { "ok", true } });
                    return;
                }

                if (path == "/api/console/exit" && req.HttpMethod == "POST")
                {
                    WriteJson(res, 200, new Dictionary<string, object> { { "ok", true } });
                    if (_tray != null && _tray.ContextMenu != null)
                    {
                        Application.Exit();
                    }
                    return;
                }

                if (path == "/api/console/studio" && req.HttpMethod == "POST")
                {
                    Process.Start(new ProcessStartInfo { FileName = CoreBaseUrl, UseShellExecute = true });
                    WriteJson(res, 200, new Dictionary<string, object> { { "ok", true } });
                    return;
                }

                if (path == "/api/console/updates")
                {
                    try
                    {
                        var wpC = Json.Deserialize<Dictionary<string, object>>(HttpGetText("https://api.github.com/repos/" + WpRepo + "/commits/main", 5000));
                        var coC = Json.Deserialize<Dictionary<string, object>>(HttpGetText("https://api.github.com/repos/" + CoreRepo + "/commits/main", 5000));
                        string wpSha = Convert.ToString(wpC["sha"]).Substring(0, 7);
                        string coSha = Convert.ToString(coC["sha"]).Substring(0, 7);
                        var commitObj = (Dictionary<string, object>)coC["commit"];
                        string coMsg = Convert.ToString(commitObj["message"]).Split('\n')[0];
                        WriteJson(res, 200, new Dictionary<string, object>
                        {
                            { "summary", string.Format("Wallpaper ({0}) • Core ({1}): {2}", wpSha, coSha, coMsg) },
                            { "url", Convert.ToString(coC["html_url"]) }
                        });
                    }
                    catch
                    {
                        WriteJson(res, 200, new Dictionary<string, object>
                        {
                            { "summary", "Could not reach GitHub right now." },
                            { "url", "https://github.com/" + CoreRepo + "/commits/main" }
                        });
                    }
                    return;
                }

                // Serve static console-ui files
                string rel = (path == "/" || string.IsNullOrEmpty(path)) ? "index.html" : path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                string full = Path.GetFullPath(Path.Combine(_uiDir, rel));
                if (full.StartsWith(_uiDir, StringComparison.OrdinalIgnoreCase) && File.Exists(full))
                {
                    string ext = Path.GetExtension(full).ToLowerInvariant();
                    string mime = ext == ".html" ? "text/html; charset=utf-8"
                        : ext == ".css" ? "text/css; charset=utf-8"
                        : ext == ".js" ? "application/javascript; charset=utf-8"
                        : "application/octet-stream";
                    byte[] bytes = File.ReadAllBytes(full);
                    res.StatusCode = 200;
                    res.ContentType = mime;
                    res.ContentLength64 = bytes.Length;
                    res.OutputStream.Write(bytes, 0, bytes.Length);
                    res.Close();
                }
                else
                {
                    res.StatusCode = 404;
                    res.Close();
                }
            }
            catch
            {
                try { res.StatusCode = 500; res.Close(); } catch { }
            }
        }

        private static void WriteJson(HttpListenerResponse res, int code, object obj)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(Json.Serialize(obj));
            res.StatusCode = code;
            res.ContentType = "application/json; charset=utf-8";
            res.ContentLength64 = bytes.Length;
            res.OutputStream.Write(bytes, 0, bytes.Length);
            res.Close();
        }

        private static void SetupTrayIcon()
        {
            Icon appIcon = null;
            try { appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            var menu = new ContextMenu();
            menu.MenuItems.Add("Open Liquid Glass Console", (s, e) => OpenConsoleWindow());

            _tplMenu = new MenuItem("Switch Template");
            foreach (string[] tc in TemplateChoices)
            {
                string idCopy = tc[0];
                var mi = new MenuItem(tc[1]);
                mi.Checked = (_cfg.template == idCopy);
                mi.Click += (s, e) =>
                {
                    _cfg.template = idCopy;
                    SaveConfig();
                    UpdateTrayTemplateChecks();
                    SyncAllSettingsToServer();
                };
                _tplMenu.MenuItems.Add(mi);
            }
            menu.MenuItems.Add(_tplMenu);

            _miToggleWp = new MenuItem("Stop Live Wallpaper");
            _miToggleWp.Click += (s, e) =>
            {
                if (_wallpaperRunning && _wallpaperHwnd != IntPtr.Zero && NativeWin32.IsWindow(_wallpaperHwnd))
                {
                    StopWallpaperWindow(true);
                    UpdateTrayState();
                }
                else if (EnsureCoreServer())
                {
                    StartWallpaperWindow();
                }
            };
            menu.MenuItems.Add(_miToggleWp);

            menu.MenuItems.Add("Open Lyric TV Studio", (s, e) => Process.Start(new ProcessStartInfo { FileName = CoreBaseUrl, UseShellExecute = true }));
            menu.MenuItems.Add("-");
            menu.MenuItems.Add("Play / Pause", (s, e) => HttpPostJson(CoreBaseUrl + "api/control?action=toggle", "", 1500));
            menu.MenuItems.Add("Next Track", (s, e) => HttpPostJson(CoreBaseUrl + "api/control?action=next", "", 1500));
            menu.MenuItems.Add("-");
            menu.MenuItems.Add("Check GitHub for Updates", (s, e) => ThreadPool.QueueUserWorkItem(_ => CheckGitHubUpdates(true)));
            menu.MenuItems.Add("Open Wallpaper GitHub Page", (s, e) => Process.Start(new ProcessStartInfo { FileName = "https://github.com/" + WpRepo, UseShellExecute = true }));
            menu.MenuItems.Add("Open Core GitHub Page", (s, e) => Process.Start(new ProcessStartInfo { FileName = "https://github.com/" + CoreRepo, UseShellExecute = true }));
            menu.MenuItems.Add("-");
            menu.MenuItems.Add("Exit", (s, e) =>
            {
                ShutdownAll();
                Application.Exit();
            });

            _tray = new NotifyIcon
            {
                Text = "Lyric TV Live Wallpaper",
                Icon = appIcon ?? SystemIcons.Application,
                ContextMenu = menu,
                Visible = true
            };
            _tray.DoubleClick += (s, e) => OpenConsoleWindow();
            _tray.BalloonTipClicked += (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo { FileName = _latestAlertUrl, UseShellExecute = true }); } catch { }
            };
        }

        private static void UpdateTrayTemplateChecks()
        {
            if (_tplMenu == null) return;
            for (int i = 0; i < _tplMenu.MenuItems.Count && i < TemplateChoices.Length; i++)
            {
                _tplMenu.MenuItems[i].Checked = (_cfg.template == TemplateChoices[i][0]);
            }
        }

        private static void UpdateTrayState()
        {
            if (_miToggleWp != null)
            {
                bool alive = _wallpaperRunning && _wallpaperHwnd != IntPtr.Zero && NativeWin32.IsWindow(_wallpaperHwnd);
                _miToggleWp.Text = alive ? "Stop Live Wallpaper" : "Start Live Wallpaper";
            }
            if (_tray != null)
            {
                if (!_wallpaperRunning) _tray.Text = "Lyric TV Wallpaper (Stopped)";
                else if (_isPaused) _tray.Text = "Lyric TV Wallpaper (Paused: App Open)";
                else _tray.Text = "Lyric TV Wallpaper (Active)";
            }
        }

        private static void StartTimers()
        {
            _monitorTimer = new System.Windows.Forms.Timer { Interval = 350 };
            _monitorTimer.Tick += (s, e) =>
            {
                if (_wallpaperRunning && (_wallpaperHwnd == IntPtr.Zero || !NativeWin32.IsWindow(_wallpaperHwnd)))
                {
                    _wallpaperRunning = false;
                    _wallpaperHwnd = IntPtr.Zero;
                    UpdateTrayState();
                    return;
                }
                if (!_wallpaperRunning) return;

                Rectangle bounds = Screen.PrimaryScreen.Bounds;
                string blocker = NativeWin32.FindBlockingOpenApp(_wallpaperHwnd, _cfg.pauseMode, _cfg.ignoreConsoleWindow, bounds.Width * bounds.Height);
                bool shouldPause = !string.IsNullOrEmpty(blocker);

                if (shouldPause != _isPaused || blocker != _pauseReason)
                {
                    _isPaused = shouldPause;
                    _pauseReason = blocker;
                    HttpPostJson(CoreBaseUrl + "api/wallpaper", Json.Serialize(new Dictionary<string, object> { { "paused", shouldPause }, { "pauseReason", blocker } }), 1000);
                    SetWallpaperEdgePriority(shouldPause ? ProcessPriorityClass.Idle : ProcessPriorityClass.Normal);
                    _monitorTimer.Interval = shouldPause ? 700 : 350;
                    UpdateTrayState();
                }
            };
            _monitorTimer.Start();

            _updTimer = new System.Windows.Forms.Timer { Interval = Math.Max(60000, _cfg.updateIntervalMinutes * 60000) };
            _updTimer.Tick += (s, e) => ThreadPool.QueueUserWorkItem(_ => CheckGitHubUpdates(false));
            _updTimer.Start();

            if (_cfg.checkUpdatesOnStart)
            {
                var bootUpd = new System.Windows.Forms.Timer { Interval = 4000 };
                bootUpd.Tick += (s, e) =>
                {
                    bootUpd.Stop();
                    bootUpd.Dispose();
                    ThreadPool.QueueUserWorkItem(_ => CheckGitHubUpdates(false));
                };
                bootUpd.Start();
            }
        }

        private static void SetWallpaperEdgePriority(ProcessPriorityClass prio)
        {
            if (_wallpaperHwnd == IntPtr.Zero) return;
            try
            {
                uint pid;
                NativeWin32.GetWindowThreadProcessId(_wallpaperHwnd, out pid);
                if (pid > 0)
                {
                    Process p = Process.GetProcessById((int)pid);
                    if (!p.HasExited) p.PriorityClass = prio;
                }
            }
            catch { }
        }

        private static void CheckGitHubUpdates(bool manual)
        {
            try
            {
                var wpC = Json.Deserialize<Dictionary<string, object>>(HttpGetText("https://api.github.com/repos/" + WpRepo + "/commits/main", 5000));
                var coC = Json.Deserialize<Dictionary<string, object>>(HttpGetText("https://api.github.com/repos/" + CoreRepo + "/commits/main", 5000));

                string wpSha = Convert.ToString(wpC["sha"]).Substring(0, 7);
                string coSha = Convert.ToString(coC["sha"]).Substring(0, 7);
                string wpMsg = Convert.ToString(((Dictionary<string, object>)wpC["commit"])["message"]).Split('\n')[0];
                string coMsg = Convert.ToString(((Dictionary<string, object>)coC["commit"])["message"]).Split('\n')[0];

                string savedWp = "";
                string savedCo = "";
                if (File.Exists(_updateStatePath))
                {
                    var sv = Json.Deserialize<Dictionary<string, object>>(File.ReadAllText(_updateStatePath, Encoding.UTF8));
                    if (sv != null)
                    {
                        if (sv.ContainsKey("wpSha")) savedWp = Convert.ToString(sv["wpSha"]);
                        if (sv.ContainsKey("coreSha")) savedCo = Convert.ToString(sv["coreSha"]);
                    }
                }

                if (string.IsNullOrEmpty(savedWp) && string.IsNullOrEmpty(savedCo))
                {
                    File.WriteAllText(_updateStatePath, Json.Serialize(new Dictionary<string, object> { { "wpSha", wpSha }, { "coreSha", coSha } }), Encoding.UTF8);
                    if (manual && _tray != null)
                    {
                        _latestAlertUrl = "https://github.com/" + WpRepo + "/commits/main";
                        _tray.ShowBalloonTip(4500, "Lyric TV Up to Date", string.Format("Wallpaper ({0}) & Core ({1}) match GitHub.", wpSha, coSha), ToolTipIcon.Info);
                    }
                    return;
                }

                var alerts = new List<string>();
                if (!string.IsNullOrEmpty(savedWp) && wpSha != savedWp)
                {
                    alerts.Add("Wallpaper (" + wpSha + "): " + wpMsg);
                    _latestAlertUrl = Convert.ToString(wpC["html_url"]);
                }
                if (!string.IsNullOrEmpty(savedCo) && coSha != savedCo)
                {
                    alerts.Add("Core (" + coSha + "): " + coMsg);
                    _latestAlertUrl = Convert.ToString(coC["html_url"]);
                }

                if (alerts.Count > 0 && _tray != null)
                {
                    _tray.ShowBalloonTip(8000, "Lyric TV Update Available on GitHub!", string.Join("\n", alerts.ToArray()) + "\nClick to open GitHub.", ToolTipIcon.Info);
                }
                else if (manual && _tray != null)
                {
                    _latestAlertUrl = "https://github.com/" + WpRepo + "/commits/main";
                    _tray.ShowBalloonTip(4000, "Lyric TV Up to Date", string.Format("No new commits (Wallpaper: {0}, Core: {1}).", wpSha, coSha), ToolTipIcon.Info);
                }
            }
            catch
            {
                if (manual && _tray != null)
                {
                    _tray.ShowBalloonTip(4000, "Update Check Failed", "Could not reach GitHub API.", ToolTipIcon.Warning);
                }
            }
        }

        private static void ShutdownAll()
        {
            if (_shuttingDown) return;
            _shuttingDown = true;

            try { if (_monitorTimer != null) _monitorTimer.Stop(); } catch { }
            try { if (_updTimer != null) _updTimer.Stop(); } catch { }
            try { if (_consoleListener != null) _consoleListener.Stop(); } catch { }

            StopWallpaperWindow(true);

            if (_ownedServerProc != null && !_ownedServerProc.HasExited)
            {
                HttpPostJson(CoreBaseUrl + "api/shutdown", "", 1200);
            }

            if (_tray != null)
            {
                try { _tray.Visible = false; _tray.Dispose(); } catch { }
            }
        }
    }
}
