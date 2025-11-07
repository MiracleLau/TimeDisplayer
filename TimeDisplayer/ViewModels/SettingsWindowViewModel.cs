using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimeDisplayer.Models;
using TimeDisplayer.Services;

namespace TimeDisplayer.ViewModels;

public partial class SettingsWindowViewModel : ViewModelBase
{
    private readonly ConfigService _configService;
    private readonly MainWindowViewModel _mainWindowViewModel;

    [ObservableProperty]
    private int _windowWidth;

    [ObservableProperty]
    private int _windowHeight;

    [ObservableProperty]
    private string _backgroundColor = "#000000";

    [ObservableProperty]
    private string _fontColor = "#FFFFFF";

    [ObservableProperty]
    private double _opacity = 1.0;

    [ObservableProperty]
    private int _fontSize = 25;

    [ObservableProperty]
    private bool _isTopmost = true;

    [ObservableProperty]
    private string _windowTitle = "TimeDisplayer";

    public SettingsWindowViewModel(MainWindowViewModel mainWindowViewModel)
    {
        _configService = new ConfigService();
        _mainWindowViewModel = mainWindowViewModel;
        LoadCurrentSettings();
    }

    private void LoadCurrentSettings()
    {
        var config = _configService.GetConfig();
        WindowWidth = config.WindowWidth;
        WindowHeight = config.WindowHeight;
        BackgroundColor = config.BackgroundColor;
        FontColor = config.FontColor;
        Opacity = config.Opacity;
        FontSize = config.FontSize;
        IsTopmost = config.IsTopmost;
        WindowTitle = config.WindowTitle;
    }

    partial void OnWindowWidthChanged(int value)
    {
        UpdateConfig();
    }

    partial void OnWindowHeightChanged(int value)
    {
        UpdateConfig();
    }

    partial void OnBackgroundColorChanged(string value)
    {
        UpdateConfig();
    }

    partial void OnFontColorChanged(string value)
    {
        UpdateConfig();
    }

    partial void OnOpacityChanged(double value)
    {
        UpdateConfig();
    }

    partial void OnFontSizeChanged(int value)
    {
        UpdateConfig();
    }

    partial void OnIsTopmostChanged(bool value)
    {
        UpdateConfig();
    }

    partial void OnWindowTitleChanged(string value)
    {
        UpdateConfig();
    }

    private void UpdateConfig()
    {
        var newConfig = new ConfigModel
        {
            WindowWidth = WindowWidth,
            WindowHeight = WindowHeight,
            BackgroundColor = BackgroundColor,
            FontColor = FontColor,
            Opacity = Opacity,
            FontSize = FontSize,
            IsTopmost = IsTopmost,
            WindowTitle = WindowTitle
        };

        _configService.UpdateConfig(newConfig);
        
        // 更新主窗口的ViewModel
        if (_mainWindowViewModel != null)
        {
            _mainWindowViewModel.CurrentConfig = newConfig;
        }
    }

    [RelayCommand]
    private void CloseSettings()
    {
        // 关闭逻辑现在在View层处理
    }
}