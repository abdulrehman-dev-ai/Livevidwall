using System;
using System.Diagnostics;
using System.Management;
using System.Text;
using System.Windows;

namespace Livevidwall
{
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SystemInfoButton_Click(object sender, RoutedEventArgs e)
        {
            ShowSystemInformation();
        }

        private void ShowSystemInformation()
        {
            try
            {
                var systemInfo = GetSystemInformation();
                var infoWindow = new SystemInfoWindow(systemInfo);
                infoWindow.Owner = this;
                infoWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving system information: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private string GetSystemInformation()
        {
            var info = new StringBuilder();
            
            try
            {
                // Operating System
                info.AppendLine("=== OPERATING SYSTEM ===");
                info.AppendLine($"OS: {Environment.OSVersion}");
                info.AppendLine($"Platform: {Environment.OSVersion.Platform}");
                info.AppendLine($"64-bit OS: {Environment.Is64BitOperatingSystem}");
                info.AppendLine($"64-bit Process: {Environment.Is64BitProcess}");
                info.AppendLine($"Machine Name: {Environment.MachineName}");
                info.AppendLine($"User Name: {Environment.UserName}");
                info.AppendLine();

                // Hardware Information
                info.AppendLine("=== HARDWARE ===");
                info.AppendLine($"Processor Count: {Environment.ProcessorCount}");
                
                // Memory
                var totalMemory = GetTotalPhysicalMemory();
                if (totalMemory > 0)
                {
                    info.AppendLine($"Total Physical Memory: {totalMemory / (1024 * 1024 * 1024):F1} GB");
                }
                
                var availableMemory = GetAvailablePhysicalMemory();
                if (availableMemory > 0)
                {
                    info.AppendLine($"Available Physical Memory: {availableMemory / (1024 * 1024):F0} MB");
                }
                
                info.AppendLine();

                // .NET Runtime
                info.AppendLine("=== RUNTIME ===");
                info.AppendLine($".NET Version: {Environment.Version}");
                info.AppendLine($"Framework Description: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
                info.AppendLine($"Runtime Identifier: {System.Runtime.InteropServices.RuntimeInformation.RuntimeIdentifier}");
                info.AppendLine();

                // Application Information
                info.AppendLine("=== APPLICATION ===");
                var process = Process.GetCurrentProcess();
                info.AppendLine($"Working Set: {process.WorkingSet64 / (1024 * 1024):F1} MB");
                info.AppendLine($"Private Memory: {process.PrivateMemorySize64 / (1024 * 1024):F1} MB");
                info.AppendLine($"Virtual Memory: {process.VirtualMemorySize64 / (1024 * 1024):F1} MB");
                info.AppendLine($"Threads: {process.Threads.Count}");
                info.AppendLine($"Start Time: {process.StartTime}");
                info.AppendLine($"Total Processor Time: {process.TotalProcessorTime}");
                info.AppendLine();

                // Display Information
                info.AppendLine("=== DISPLAY ===");
                info.AppendLine($"Primary Screen Resolution: {SystemParameters.PrimaryScreenWidth} x {SystemParameters.PrimaryScreenHeight}");
                info.AppendLine($"Virtual Screen Resolution: {SystemParameters.VirtualScreenWidth} x {SystemParameters.VirtualScreenHeight}");
                info.AppendLine($"Work Area: {SystemParameters.WorkArea}");
                info.AppendLine();

                // Graphics Information
                try
                {
                    var gpuInfo = GetGPUInformation();
                    if (!string.IsNullOrEmpty(gpuInfo))
                    {
                        info.AppendLine("=== GRAPHICS ===");
                        info.AppendLine(gpuInfo);
                    }
                }
                catch
                {
                    // Ignore GPU info errors
                }
            }
            catch (Exception ex)
            {
                info.AppendLine($"Error gathering system information: {ex.Message}");
            }

            return info.ToString();
        }

        private long GetTotalPhysicalMemory()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return Convert.ToInt64(obj["TotalPhysicalMemory"]);
                    }
                }
            }
            catch
            {
                // Ignore errors
            }
            return 0;
        }

        private long GetAvailablePhysicalMemory()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT AvailableBytes FROM Win32_PerfRawData_PerfOS_Memory"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return Convert.ToInt64(obj["AvailableBytes"]);
                    }
                }
            }
            catch
            {
                // Ignore errors
            }
            return 0;
        }

        private string GetGPUInformation()
        {
            var gpuInfo = new StringBuilder();
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Name, AdapterRAM, DriverVersion FROM Win32_VideoController"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        var name = obj["Name"]?.ToString();
                        var ram = obj["AdapterRAM"];
                        var driver = obj["DriverVersion"]?.ToString();
                        
                        if (!string.IsNullOrEmpty(name))
                        {
                            gpuInfo.AppendLine($"GPU: {name}");
                            
                            if (ram != null && Convert.ToUInt32(ram) > 0)
                            {
                                var ramMB = Convert.ToUInt32(ram) / (1024 * 1024);
                                gpuInfo.AppendLine($"VRAM: {ramMB} MB");
                            }
                            
                            if (!string.IsNullOrEmpty(driver))
                            {
                                gpuInfo.AppendLine($"Driver: {driver}");
                            }
                            
                            gpuInfo.AppendLine();
                        }
                    }
                }
            }
            catch
            {
                // Ignore GPU info errors
            }
            return gpuInfo.ToString();
        }
    }
}