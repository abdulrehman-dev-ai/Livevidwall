using System;
using System.Windows;
using System.Threading;
using System.Diagnostics;

namespace Livevidwall
{
    public partial class App : Application
    {
        private static Mutex _mutex = null;
        private const string AppName = "Livevidwall";

        protected override void OnStartup(StartupEventArgs e)
        {
            // Ensure only one instance is running
            bool createdNew;
            _mutex = new Mutex(true, AppName, out createdNew);
            
            if (!createdNew)
            {
                // Another instance is already running
                MessageBox.Show("Livevidwall is already running. Check the system tray.", 
                    "Livevidwall", MessageBoxButton.OK, MessageBoxImage.Information);
                Current.Shutdown();
                return;
            }

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _mutex?.ReleaseMutex();
            _mutex?.Dispose();
            base.OnExit(e);
        }
    }
}