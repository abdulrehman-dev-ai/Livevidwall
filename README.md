# Livevidwall - Live Video Wallpaper for Windows

![Livevidwall Logo](Resources/icon.svg)

A modern, lightweight application that allows you to set video files as your Windows desktop wallpaper. Transform your desktop with beautiful animated backgrounds while maintaining system performance.

## ✨ Features

- **Native Windows Integration**: Seamlessly integrates with Windows desktop wallpaper system
- **Multiple Video Formats**: Supports MP4, AVI, MOV, WMV, MKV, WebM, and FLV formats
- **Hardware Acceleration**: Optional hardware acceleration for smooth playback
- **System Tray Integration**: Minimize to system tray for unobtrusive operation
- **Auto-Start Support**: Automatically start with Windows
- **Flexible Scaling Options**: 
  - Stretch to fit screen
  - Maintain aspect ratio
  - Original size
- **Performance Optimization**: Multiple quality settings for different hardware capabilities
- **Multi-Monitor Support**: Primary monitor or all monitors
- **Audio Control**: Mute/unmute video audio
- **Loop Control**: Continuous video playback
- **Persistent Settings**: Automatically saves and restores your preferences

## 🚀 Quick Start

1. **Download** the latest release from the releases page
2. **Run** `Livevidwall.exe`
3. **Browse** and select your video file
4. **Click** "Start Wallpaper" to apply
5. **Enjoy** your animated desktop!

## 📋 System Requirements

- **Operating System**: Windows 10 or later
- **Framework**: .NET 6.0 Runtime (automatically installed if missing)
- **Memory**: 512 MB RAM minimum
- **Storage**: 50 MB available space
- **Graphics**: DirectX 9.0c compatible graphics card

## 🛠️ Installation

### Option 1: Portable Executable
1. Download the latest `Livevidwall.exe` from releases
2. Place it in your desired folder
3. Run the application

### Option 2: Build from Source
```bash
git clone https://github.com/yourusername/Livevidwall.git
cd Livevidwall
dotnet restore
dotnet build --configuration Release
```

## 📖 Usage Guide

### Setting Up Your First Video Wallpaper

1. **Launch Livevidwall**
2. **Select Video**: Click "Browse" to choose your video file
3. **Configure Settings** (optional):
   - **Playback**: Enable/disable looping and audio
   - **Display**: Choose scaling mode and monitor selection
   - **Performance**: Select quality level based on your hardware
4. **Apply**: Click "▶ Start Wallpaper"
5. **Minimize**: The app will minimize to system tray

### System Tray Operations

Right-click the system tray icon to:
- Show/hide the main window
- Start/stop wallpaper playback
- Exit the application

### Auto-Start Configuration

Enable "Start with Windows" in settings to automatically launch Livevidwall when your computer starts.

## ⚙️ Configuration Options

### Playback Settings
- **Loop video continuously**: Restart video when it ends
- **Mute audio**: Disable video sound
- **Hardware acceleration**: Use GPU for better performance

### Display Options
- **Scaling Mode**:
  - *Stretch to fit*: Fill entire screen (may distort aspect ratio)
  - *Maintain aspect ratio*: Keep original proportions (recommended)
  - *Original size*: Display at native resolution
- **Monitor Selection**:
  - *Primary monitor*: Apply only to main display
  - *All monitors*: Apply to all connected displays

### Performance Settings
- **Quality Levels**:
  - *Low*: Better performance, lower quality
  - *Medium*: Balanced performance and quality (recommended)
  - *High*: Best quality, higher resource usage

## 🔧 Troubleshooting

### Common Issues

**Video not playing**
- Ensure the video file format is supported
- Check if the file path is accessible
- Try disabling hardware acceleration

**Performance issues**
- Lower the quality setting
- Enable hardware acceleration (if available)
- Close other resource-intensive applications

**Application not starting**
- Ensure .NET 6.0 Runtime is installed
- Run as administrator if needed
- Check Windows Event Viewer for error details

**Wallpaper not appearing behind desktop icons**
- Restart Windows Explorer (Ctrl+Shift+Esc → Restart explorer.exe)
- Try running the application as administrator

### Log Files

Application logs are stored in:
```
%APPDATA%\Livevidwall\logs\
```

## 🤝 Contributing

We welcome contributions! Please see our [Contributing Guidelines](CONTRIBUTING.md) for details.

### Development Setup

1. Clone the repository
2. Install .NET 6.0 SDK
3. Open in Visual Studio or VS Code
4. Build and run:
   ```bash
   dotnet run
   ```

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Built with WPF and .NET 6.0
- Uses Windows API for desktop integration
- Icon design inspired by modern Windows design language

## 📞 Support

If you encounter any issues or have questions:

- 🐛 **Bug Reports**: [Open an issue](https://github.com/yourusername/Livevidwall/issues)
- 💡 **Feature Requests**: [Start a discussion](https://github.com/yourusername/Livevidwall/discussions)
- 📧 **Email**: support@livevidwall.com

---

**Made with ❤️ for the Windows community**

*Transform your desktop experience with Livevidwall!*