using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Livevidwall
{
    public class VideoWallpaperManager
    {
        private MediaElement _mediaElement;
        private Window _wallpaperWindow;
        private bool _isPlaying = false;
        private WallpaperSettings _currentSettings;

        // Windows API declarations
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        private const int SWP_NOACTIVATE = 0x0010;
        private const int SWP_NOZORDER = 0x0004;
        private const int SWP_SHOWWINDOW = 0x0040;
        private const int SW_HIDE = 0;
        private const int SW_SHOW = 5;

        public void StartWallpaper(WallpaperSettings settings)
        {
            Debug.WriteLine($"Starting wallpaper with video: {settings.VideoPath}");
            
            if (_isPlaying)
            {
                StopWallpaper();
            }

            _currentSettings = settings;
            CreateWallpaperWindow();
            _isPlaying = true;
        }

        public void StopWallpaper()
        {
            if (_wallpaperWindow != null)
            {
                _wallpaperWindow.Close();
                _wallpaperWindow = null;
            }
            
            _mediaElement = null;
            _isPlaying = false;
        }

        private void CreateWallpaperWindow()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                Debug.WriteLine("Creating wallpaper window...");
                
                _wallpaperWindow = new Window
                {
                    WindowStyle = WindowStyle.None,
                    ResizeMode = ResizeMode.NoResize,
                    AllowsTransparency = true,
                    Background = Brushes.Black,
                    ShowInTaskbar = false,
                    Topmost = false
                };

                // Set window size and position
                var workingArea = SystemParameters.WorkArea;
                _wallpaperWindow.Left = workingArea.Left;
                _wallpaperWindow.Top = workingArea.Top;
                _wallpaperWindow.Width = workingArea.Width;
                _wallpaperWindow.Height = workingArea.Height;
                
                Debug.WriteLine($"Window size: {workingArea.Width}x{workingArea.Height} at ({workingArea.Left}, {workingArea.Top})");

                // Create media element
                _mediaElement = new MediaElement
                {
                    Source = new Uri(_currentSettings.VideoPath),
                    LoadedBehavior = MediaState.Manual,
                    UnloadedBehavior = MediaState.Manual,
                    IsMuted = _currentSettings.Mute,
                    Stretch = GetStretchMode(_currentSettings.Scaling)
                };
                
                Debug.WriteLine($"MediaElement created with source: {_currentSettings.VideoPath}");

                // Handle media events
                _mediaElement.MediaOpened += MediaElement_MediaOpened;
                _mediaElement.MediaEnded += MediaElement_MediaEnded;
                _mediaElement.MediaFailed += MediaElement_MediaFailed;

                _wallpaperWindow.Content = _mediaElement;
                _wallpaperWindow.Show();
                
                Debug.WriteLine("Wallpaper window shown");

                // Embed behind desktop icons
                EmbedBehindDesktop();
            });
        }

        private void EmbedBehindDesktop()
        {
            try
            {
                Debug.WriteLine("Starting desktop embedding process...");
                
                // Find the desktop window
                IntPtr progman = FindWindow("Progman", null);
                Debug.WriteLine($"Progman window handle: {progman}");
                
                // Send message to spawn WorkerW
                IntPtr result = IntPtr.Zero;
                SendMessageTimeout(progman, 0x052C, new IntPtr(0), IntPtr.Zero, SendMessageTimeoutFlags.SMTO_NORMAL, 1000, out result);
                Debug.WriteLine("Sent message to spawn WorkerW");

                // Find WorkerW window
                IntPtr workerw = IntPtr.Zero;
                EnumWindows(new EnumWindowsProc((tophandle, topparamhandle) =>
                {
                    IntPtr p = FindWindowEx(tophandle, IntPtr.Zero, "SHELLDLL_DefView", null);
                    if (p != IntPtr.Zero)
                    {
                        workerw = FindWindowEx(IntPtr.Zero, tophandle, "WorkerW", null);
                        Debug.WriteLine($"Found WorkerW window: {workerw}");
                    }
                    return true;
                }), IntPtr.Zero);

                if (workerw != IntPtr.Zero)
                {
                    // Hide the WorkerW window
                    ShowWindow(workerw, SW_HIDE);
                    Debug.WriteLine("WorkerW window hidden");
                }
                else
                {
                    Debug.WriteLine("WorkerW window not found");
                }

                // Set our window as child of Progman
                var windowHandle = new System.Windows.Interop.WindowInteropHelper(_wallpaperWindow).Handle;
                Debug.WriteLine($"Our window handle: {windowHandle}");
                
                bool success = SetParent(windowHandle, progman);
                Debug.WriteLine($"SetParent result: {success}");
                
                if (success)
                {
                    Debug.WriteLine("Successfully embedded window behind desktop");
                }
                else
                {
                    Debug.WriteLine("Failed to embed window behind desktop");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error embedding behind desktop: {ex.Message}");
            }
        }

        private Stretch GetStretchMode(ScalingMode scaling)
        {
            return scaling switch
            {
                ScalingMode.Stretch => Stretch.Fill,
                ScalingMode.MaintainAspectRatio => Stretch.Uniform,
                ScalingMode.OriginalSize => Stretch.None,
                _ => Stretch.Uniform
            };
        }

        private void MediaElement_MediaOpened(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine($"Media opened successfully: {_currentSettings.VideoPath}");
            _mediaElement.Play();
            Debug.WriteLine("Media playback started");
        }

        private void MediaElement_MediaEnded(object sender, RoutedEventArgs e)
        {
            if (_currentSettings.Loop)
            {
                _mediaElement.Position = TimeSpan.Zero;
                _mediaElement.Play();
            }
        }

        private void MediaElement_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            Debug.WriteLine($"Media failed to load: {e.ErrorException.Message}");
            MessageBox.Show($"Failed to load video: {e.ErrorException.Message}", "Error", 
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        // Additional Windows API declarations for desktop embedding
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam, 
            SendMessageTimeoutFlags fuFlags, uint uTimeout, out IntPtr lpdwResult);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [Flags]
        private enum SendMessageTimeoutFlags : uint
        {
            SMTO_NORMAL = 0x0,
            SMTO_BLOCK = 0x1,
            SMTO_ABORTIFHUNG = 0x2,
            SMTO_NOTIMEOUTIFNOTHUNG = 0x8
        }

        public bool IsPlaying => _isPlaying;
    }

    public class WallpaperSettings
    {
        public string VideoPath { get; set; }
        public bool Loop { get; set; } = true;
        public bool Mute { get; set; } = true;
        public bool HardwareAcceleration { get; set; } = true;
        public ScalingMode Scaling { get; set; } = ScalingMode.MaintainAspectRatio;
        public MonitorMode Monitor { get; set; } = MonitorMode.Primary;
        public QualityMode Quality { get; set; } = QualityMode.Medium;
    }

    public enum ScalingMode
    {
        Stretch,
        MaintainAspectRatio,
        OriginalSize
    }

    public enum MonitorMode
    {
        Primary,
        All
    }

    public enum QualityMode
    {
        Low,
        Medium,
        High
    }
}