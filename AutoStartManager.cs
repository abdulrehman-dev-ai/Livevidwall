using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.Win32;

namespace Livevidwall
{
    public static class AutoStartManager
    {
        private const string APP_NAME = "Livevidwall";
        private const string REGISTRY_KEY = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

        public static void EnableAutoStart()
        {
            try
            {
                var executablePath = GetExecutablePath();
                if (string.IsNullOrEmpty(executablePath))
                {
                    throw new InvalidOperationException("Could not determine executable path");
                }

                using (var key = Registry.CurrentUser.OpenSubKey(REGISTRY_KEY, true))
                {
                    if (key != null)
                    {
                        // Add quotes around path to handle spaces
                        key.SetValue(APP_NAME, $"\"{executablePath}\"");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error enabling auto-start: {ex.Message}");
                throw new InvalidOperationException($"Failed to enable auto-start: {ex.Message}", ex);
            }
        }

        public static void DisableAutoStart()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(REGISTRY_KEY, true))
                {
                    if (key != null)
                    {
                        key.DeleteValue(APP_NAME, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error disabling auto-start: {ex.Message}");
                throw new InvalidOperationException($"Failed to disable auto-start: {ex.Message}", ex);
            }
        }

        public static bool IsAutoStartEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(REGISTRY_KEY, false))
                {
                    if (key != null)
                    {
                        var value = key.GetValue(APP_NAME);
                        return value != null && !string.IsNullOrEmpty(value.ToString());
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking auto-start status: {ex.Message}");
                return false;
            }
        }

        private static string GetExecutablePath()
        {
            try
            {
                // Try to get the executable path from the current process
                var process = Process.GetCurrentProcess();
                if (process.MainModule != null)
                {
                    return process.MainModule.FileName;
                }

                // Fallback to assembly location
                var assembly = Assembly.GetExecutingAssembly();
                return assembly.Location;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting executable path: {ex.Message}");
                return string.Empty;
            }
        }

        public static string GetAutoStartCommand()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(REGISTRY_KEY, false))
                {
                    if (key != null)
                    {
                        var value = key.GetValue(APP_NAME);
                        return value?.ToString() ?? string.Empty;
                    }
                }
                return string.Empty;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting auto-start command: {ex.Message}");
                return string.Empty;
            }
        }

        public static bool ValidateAutoStartEntry()
        {
            try
            {
                var registeredPath = GetAutoStartCommand();
                if (string.IsNullOrEmpty(registeredPath))
                {
                    return false;
                }

                // Remove quotes if present
                registeredPath = registeredPath.Trim('"');
                
                var currentPath = GetExecutablePath();
                return string.Equals(registeredPath, currentPath, StringComparison.OrdinalIgnoreCase) && File.Exists(registeredPath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error validating auto-start entry: {ex.Message}");
                return false;
            }
        }

        public static void RepairAutoStartEntry()
        {
            try
            {
                if (IsAutoStartEnabled() && !ValidateAutoStartEntry())
                {
                    // Re-enable auto-start with correct path
                    EnableAutoStart();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error repairing auto-start entry: {ex.Message}");
            }
        }
    }
}