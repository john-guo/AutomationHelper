using Gma.System.MouseKeyHook;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Helper
{
    /// <summary>
    /// Interaction logic for Hint.xaml
    /// </summary>
    public partial class Hint : Window
    {
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        private static extern int GetDpiForWindow(IntPtr hwnd);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        private const int HWND_TOPMOST = -1;
        private const int SWP_NOSIZE = 0x0001;
        private const int SWP_NOMOVE = 0x0002;

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

        public static void EnsureAlwaysOnTop(IntPtr hWnd)
        {
            SetWindowPos(hWnd, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOSIZE | SWP_NOMOVE);
        }
        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(POINT point);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);


        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromPoint(POINT pt, uint flags);

        [DllImport("user32.dll")]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [StructLayout(LayoutKind.Sequential)]
        private struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
        private static RECT GetScreenSizeUnderCursor(POINT point)
        {
            IntPtr hMonitor = MonitorFromPoint(point, 2); 
            MONITORINFO monitorInfo = new MONITORINFO();
            monitorInfo.cbSize = Marshal.SizeOf(typeof(MONITORINFO));

            if (GetMonitorInfo(hMonitor, ref monitorInfo))
            {
                return monitorInfo.rcMonitor;
            }

            return new RECT(); 
        }

        private DispatcherTimer timer;
        private volatile bool ishow = true;
        private volatile bool isenable = true;
        private IKeyboardMouseEvents _hooker;

        public Hint()
        {
            InitializeComponent();

            _hooker = Hook.GlobalEvents();
            _hooker.KeyDown += _hooker_KeyDown;
            _hooker.KeyUp += _hooker_KeyUp;

            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(10)
            };
            timer.Tick += Timer_Tick;
            timer.Start();

            showme(false);
        }


        private void _hooker_KeyUp(object? sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.LMenu)
            {
                showme(false);
            }
        }

        private void _hooker_KeyDown(object? sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.LMenu)
            {
                showme(true);
            }
            if (e.KeyCode == System.Windows.Forms.Keys.C)
            {
                if (e.Control == true && e.Alt == true)
                {
                    CopyControl();
                }
                else if (e.Alt == true)
                {
                    Clipboard.SetText(FollowText.Text);
                }
            }
            if (e.KeyCode == System.Windows.Forms.Keys.Z && e.Control == true && e.Shift == true)
            {
                isenable = !isenable;
            }
        }

        private void showme(bool show)
        {
            ishow = show;
            if (ishow && isenable)
                Show();
            else
                Hide();
        }

        private void CopyControl()
        {
            var hwd = new WindowInteropHelper(this).Handle;
            POINT point;
            if (GetCursorPos(out point))
            {
                IntPtr hwnd = WindowFromPoint(point);
                if (hwd != hwnd)
                {
                    var txt = AutoHelper.AutoHelper.Copy(hwnd);
                    Clipboard.SetText(txt);
                }
            }
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            if (!ishow || !isenable)
                return;

            var hwd = new WindowInteropHelper(this).Handle;
            var factor = GetDpiForWindow(hwd) / 96.0;
            EnsureAlwaysOnTop(hwd);
            POINT point;
            if (GetCursorPos(out point))
            {
                var w = SystemParameters.CursorWidth * factor;
                var h = SystemParameters.CursorHeight * factor;

                var rect = GetScreenSizeUnderCursor(point);

                this.Left = Math.Min(point.X + w , rect.Right - ActualWidth + 1);
                this.Top = Math.Min(point.Y + h, rect.Bottom - ActualHeight + 1);

                if (new Rect(Left, Top, ActualWidth, ActualHeight).Contains(point.X, point.Y))
                {
                    this.Left = point.X - ActualWidth - w;
                }

                var output = $@"POS: {point.X}, {point.Y}";

                IntPtr hwnd = WindowFromPoint(point);
                if (hwd != hwnd)
                {
                    GetWindowThreadProcessId(hwnd, out uint processId);
                    var automation = AutoHelper.AutoHelper.GetTips(hwnd, new System.Drawing.Point(point.X, point.Y));
                    output += $@"
PID: {processId}
HWD: {hwnd}
{automation}";
                }

                Debug.WriteLine(output);
                this.FollowText.Text = output;

            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            tray.Dispose();
            _hooker.KeyDown -= _hooker_KeyDown;
            _hooker.KeyUp -= _hooker_KeyUp;
            _hooker.Dispose();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
