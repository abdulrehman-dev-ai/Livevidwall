using System;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Diagnostics;
using System.ComponentModel;

namespace Livevidwall
{
    public partial class MainWindow : Window
    {
        private NotifyIcon _notifyIcon;
        private VideoWallpaperManager _wallpaperManager;
        private ConfigManager _configManager;
        private bool _isClosing = false;

        public MainWindow()
        {
            InitializeComponent();
            InitializeComponents();
            LoadSettings();
        }

        private void InitializeComponents()
        {
            _configManager = new ConfigManager();
            _wallpaperManager = new VideoWallpaperManager();
            
            // Setup system tray
            SetupSystemTray();
            
            // Handle window state changes
            StateChanged += MainWindow_StateChanged;
            Closing += MainWindow_Closing;
            
            // Load saved video path
            var savedPath = _configManager.GetVideoPath();
            if (!string.IsNullOrEmpty(savedPath) && File.Exists(savedPath))
            {
                VideoPathTextBox.Text = savedPath;
                PlayButton.IsEnabled = true;
            }
        }

        private void SetupSystemTray()
        {
            _notifyIcon = new NotifyIcon
            {
                Icon = CreateIconFromSvg("Resources/icon.svg"),
                Text = "Livevidwall",
                Visible = true
            };

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Show", null, (s, e) => ShowWindow());
            contextMenu.Items.Add("-");
            contextMenu.Items.Add("Play Wallpaper", null, (s, e) => PlayWallpaper());
            contextMenu.Items.Add("Stop Wallpaper", null, (s, e) => StopWallpaper());
            contextMenu.Items.Add("-");
            contextMenu.Items.Add("Exit", null, (s, e) => ExitApplication());
            
            _notifyIcon.ContextMenuStrip = contextMenu;
            _notifyIcon.DoubleClick += (s, e) => ShowWindow();
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select Video File",
                Filter = "Video Files|*.mp4;*.avi;*.mov;*.wmv;*.mkv;*.webm;*.flv|All Files|*.*",
                FilterIndex = 1
            };

            if (openFileDialog.ShowDialog() == true)
            {
                VideoPathTextBox.Text = openFileDialog.FileName;
                PlayButton.IsEnabled = true;
                _configManager.SaveVideoPath(openFileDialog.FileName);
            }
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            PlayWallpaper();
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            StopWallpaper();
        }

        private void PlayWallpaper()
        {
            if (string.IsNullOrEmpty(VideoPathTextBox.Text) || !File.Exists(VideoPathTextBox.Text))
            {
                System.Windows.MessageBox.Show("Please select a valid video file first.", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var settings = new WallpaperSettings
                {
                    VideoPath = VideoPathTextBox.Text,
                    Loop = LoopCheckBox.IsChecked ?? true,
                    Mute = MuteCheckBox.IsChecked ?? true,
                    HardwareAcceleration = HardwareAccelCheckBox.IsChecked ?? true,
                    Scaling = (ScalingMode)ScalingComboBox.SelectedIndex,
                    Monitor = (MonitorMode)MonitorComboBox.SelectedIndex,
                    Quality = (QualityMode)QualityComboBox.SelectedIndex
                };

                _wallpaperManager.StartWallpaper(settings);
                
                PlayButton.IsEnabled = false;
                StopButton.IsEnabled = true;
                StatusText.Text = "Playing";
                
                _configManager.SaveSettings(settings);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error starting wallpaper: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StopWallpaper()
        {
            try
            {
                _wallpaperManager.StopWallpaper();
                
                PlayButton.IsEnabled = true;
                StopButton.IsEnabled = false;
                StatusText.Text = "Stopped";
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error stopping wallpaper: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AutoStartCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            AutoStartManager.EnableAutoStart();
        }

        private void AutoStartCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            AutoStartManager.DisableAutoStart();
        }

        private void SaveSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var settings = new WallpaperSettings
            {
                VideoPath = VideoPathTextBox.Text,
                Loop = LoopCheckBox.IsChecked ?? true,
                Mute = MuteCheckBox.IsChecked ?? true,
                HardwareAcceleration = HardwareAccelCheckBox.IsChecked ?? true,
                Scaling = (ScalingMode)ScalingComboBox.SelectedIndex,
                Monitor = (MonitorMode)MonitorComboBox.SelectedIndex,
                Quality = (QualityMode)QualityComboBox.SelectedIndex
            };
            
            _configManager.SaveSettings(settings);
            System.Windows.MessageBox.Show("Settings saved successfully!", "Livevidwall", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AboutButton_Click(object sender, RoutedEventArgs e)
        {
            var aboutWindow = new AboutWindow();
            aboutWindow.Owner = this;
            aboutWindow.ShowDialog();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MainWindow_StateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Minimized && (MinimizeToTrayCheckBox.IsChecked ?? true))
            {
                Hide();
                _notifyIcon.ShowBalloonTip(2000, "Livevidwall", "Application minimized to tray", ToolTipIcon.Info);
            }
        }

        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            if (!_isClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }
            
            _wallpaperManager?.StopWallpaper();
            _notifyIcon?.Dispose();
        }

        private void ShowWindow()
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
        }

        private void ExitApplication()
        {
            _isClosing = true;
            Close();
            System.Windows.Application.Current.Shutdown();
        }

        private void LoadSettings()
        {
            var settings = _configManager.LoadSettings();
            if (settings != null)
            {
                LoopCheckBox.IsChecked = settings.Loop;
                MuteCheckBox.IsChecked = settings.Mute;
                HardwareAccelCheckBox.IsChecked = settings.HardwareAcceleration;
                ScalingComboBox.SelectedIndex = (int)settings.Scaling;
                MonitorComboBox.SelectedIndex = (int)settings.Monitor;
                QualityComboBox.SelectedIndex = (int)settings.Quality;
            }
            
            // Check if auto-start is enabled
            AutoStartCheckBox.IsChecked = AutoStartManager.IsAutoStartEnabled();
        }

        private System.Drawing.Icon CreateIconFromSvg(string svgPath)
        {
            try
            {
                // For simplicity, create a basic icon programmatically
                // In a production app, you'd want to use a proper SVG to Icon converter
                var bitmap = new System.Drawing.Bitmap(32, 32);
                using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
                {
                    graphics.Clear(System.Drawing.Color.Transparent);
                    graphics.FillEllipse(new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(74, 144, 226)), 2, 2, 28, 28);
                    
                    // Draw play triangle
                    var points = new System.Drawing.Point[]
                    {
                        new System.Drawing.Point(12, 10),
                        new System.Drawing.Point(12, 22),
                        new System.Drawing.Point(22, 16)
                    };
                    graphics.FillPolygon(System.Drawing.Brushes.White, points);
                }
                
                var handle = bitmap.GetHicon();
                return System.Drawing.Icon.FromHandle(handle);
            }
            catch
            {
                // Fallback to a simple default icon
                return System.Drawing.SystemIcons.Application;
            }
        }
    }
}