using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimeDisplayer.Models;
using TimeDisplayer.Services;

namespace TimeDisplayer.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly ConfigService _configService;
    private Timer _timer;
    private ConfigModel _config;

    [ObservableProperty]
    private string _currentTime = string.Empty;

    [ObservableProperty]
    private ConfigModel _currentConfig;

    public event Action? OpenSettingsRequested;
    public event Action? ExitApplicationRequested;

    public MainWindowViewModel()
    {
        _configService = new ConfigService();
        LoadConfig();
        StartTimer();
    }

    private void LoadConfig()
    {
        _config = _configService.GetConfig();
        CurrentConfig = _config;
    }

    private void StartTimer()
    {
        UpdateTime();
        _timer = new Timer(UpdateTime, null, TimeSpan.Zero, TimeSpan.FromSeconds(1));
    }

    private void UpdateTime(object? state = null)
    {
        CurrentTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }

    [RelayCommand]
    private void OpenSettings()
    {
        OpenSettingsRequested?.Invoke();
    }

    [RelayCommand]
    private void ExitApplication()
    {
        ExitApplicationRequested?.Invoke();
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }
}