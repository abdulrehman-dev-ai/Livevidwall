using System;
using System.IO;
using System.Text.Json;
using Microsoft.Win32;

namespace Livevidwall
{
    public class ConfigManager
    {
        private readonly string _configPath;
        private readonly string _configDirectory;
        private const string CONFIG_FILENAME = "config.json";
        private const string REGISTRY_KEY = @"SOFTWARE\Livevidwall";

        public ConfigManager()
        {
            _configDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Livevidwall");
            _configPath = Path.Combine(_configDirectory, CONFIG_FILENAME);
            
            // Ensure config directory exists
            if (!Directory.Exists(_configDirectory))
            {
                Directory.CreateDirectory(_configDirectory);
            }
        }

        public void SaveSettings(WallpaperSettings settings)
        {
            try
            {
                var config = new ConfigData
                {
                    VideoPath = settings.VideoPath,
                    Loop = settings.Loop,
                    Mute = settings.Mute,
                    HardwareAcceleration = settings.HardwareAcceleration,
                    Scaling = settings.Scaling,
                    Monitor = settings.Monitor,
                    Quality = settings.Quality,
                    LastUpdated = DateTime.Now
                };

                var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_configPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving settings: {ex.Message}");
            }
        }

        public WallpaperSettings LoadSettings()
        {
            try
            {
                if (!File.Exists(_configPath))
                {
                    return GetDefaultSettings();
                }

                var json = File.ReadAllText(_configPath);
                var config = JsonSerializer.Deserialize<ConfigData>(json);

                return new WallpaperSettings
                {
                    VideoPath = config.VideoPath,
                    Loop = config.Loop,
                    Mute = config.Mute,
                    HardwareAcceleration = config.HardwareAcceleration,
                    Scaling = config.Scaling,
                    Monitor = config.Monitor,
                    Quality = config.Quality
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
                return GetDefaultSettings();
            }
        }

        public void SaveVideoPath(string videoPath)
        {
            try
            {
                using (var key = Registry.CurrentUser.CreateSubKey(REGISTRY_KEY))
                {
                    key?.SetValue("LastVideoPath", videoPath);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving video path to registry: {ex.Message}");
            }
        }

        public string GetVideoPath()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(REGISTRY_KEY))
                {
                    return key?.GetValue("LastVideoPath")?.ToString() ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error reading video path from registry: {ex.Message}");
                return string.Empty;
            }
        }

        public void SaveWindowSettings(double left, double top, double width, double height, bool isMinimized)
        {
            try
            {
                var windowConfig = new WindowConfig
                {
                    Left = left,
                    Top = top,
                    Width = width,
                    Height = height,
                    IsMinimized = isMinimized
                };

                var windowConfigPath = Path.Combine(_configDirectory, "window.json");
                var json = JsonSerializer.Serialize(windowConfig, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(windowConfigPath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving window settings: {ex.Message}");
            }
        }

        public WindowConfig LoadWindowSettings()
        {
            try
            {
                var windowConfigPath = Path.Combine(_configDirectory, "window.json");
                if (!File.Exists(windowConfigPath))
                {
                    return new WindowConfig();
                }

                var json = File.ReadAllText(windowConfigPath);
                return JsonSerializer.Deserialize<WindowConfig>(json) ?? new WindowConfig();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading window settings: {ex.Message}");
                return new WindowConfig();
            }
        }

        public void ClearSettings()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    File.Delete(_configPath);
                }

                using (var key = Registry.CurrentUser.OpenSubKey(REGISTRY_KEY, true))
                {
                    key?.DeleteValue("LastVideoPath", false);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error clearing settings: {ex.Message}");
            }
        }

        private WallpaperSettings GetDefaultSettings()
        {
            return new WallpaperSettings
            {
                VideoPath = string.Empty,
                Loop = true,
                Mute = true,
                HardwareAcceleration = true,
                Scaling = ScalingMode.MaintainAspectRatio,
                Monitor = MonitorMode.Primary,
                Quality = QualityMode.Medium
            };
        }
    }

    public class ConfigData
    {
        public string VideoPath { get; set; } = string.Empty;
        public bool Loop { get; set; } = true;
        public bool Mute { get; set; } = true;
        public bool HardwareAcceleration { get; set; } = true;
        public ScalingMode Scaling { get; set; } = ScalingMode.MaintainAspectRatio;
        public MonitorMode Monitor { get; set; } = MonitorMode.Primary;
        public QualityMode Quality { get; set; } = QualityMode.Medium;
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }

    public class WindowConfig
    {
        public double Left { get; set; } = 100;
        public double Top { get; set; } = 100;
        public double Width { get; set; } = 600;
        public double Height { get; set; } = 500;
        public bool IsMinimized { get; set; } = false;
    }
}