using System;
using System.Windows;

namespace Livevidwall
{
    public partial class SystemInfoWindow : Window
    {
        private string _systemInfo;

        public SystemInfoWindow(string systemInfo)
        {
            InitializeComponent();
            _systemInfo = systemInfo;
            SystemInfoTextBox.Text = _systemInfo;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Clipboard.SetText(_systemInfo);
                MessageBox.Show("System information copied to clipboard!", "Livevidwall", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error copying to clipboard: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Get fresh system information
                var aboutWindow = new AboutWindow();
                var refreshedInfo = aboutWindow.GetType().GetMethod("GetSystemInformation", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
                if (refreshedInfo != null)
                {
                    _systemInfo = refreshedInfo.Invoke(aboutWindow, null)?.ToString() ?? _systemInfo;
                    SystemInfoTextBox.Text = _systemInfo;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error refreshing system information: {ex.Message}", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}