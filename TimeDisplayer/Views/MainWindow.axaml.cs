using System;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using TimeDisplayer.ViewModels;

namespace TimeDisplayer.Views;

public partial class MainWindow : Window
{
    private SettingsWindow? _settingsWindow;

    public MainWindow()
    {
        InitializeComponent();
        
        if (DataContext is MainWindowViewModel vm)
        {
            vm.PropertyChanged += ViewModelPropertyChanged;
            vm.OpenSettingsRequested += OpenSettingsWindow;
            vm.ExitApplicationRequested += ExitApplication;
        }
    }

    private void SettingsMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        // 直接打开设置窗口
        OpenSettingsWindow();
    }

    private void ExitMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        // 直接关闭应用程序
        Close();
    }

    private void AboutMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        // 显示关于信息
        ShowAboutMessage();
    }





    private void ViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.CurrentConfig))
        {
            UpdateWindowProperties();
        }
    }

    private void UpdateWindowProperties()
    {
        if (DataContext is MainWindowViewModel vm && vm.CurrentConfig != null)
        {
            Width = vm.CurrentConfig.WindowWidth;
            Height = vm.CurrentConfig.WindowHeight;
            Background = Avalonia.Media.Brush.Parse(vm.CurrentConfig.BackgroundColor);
            Opacity = vm.CurrentConfig.Opacity;
            Topmost = vm.CurrentConfig.IsTopmost;
        }
    }

    private void WindowPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }



    private void OpenSettingsWindow()
    {
        if (_settingsWindow == null || !_settingsWindow.IsVisible)
        {
            _settingsWindow = new SettingsWindow(DataContext as MainWindowViewModel);
            _settingsWindow.Show();
        }
        else
        {
            _settingsWindow.Activate();
        }
    }

    private void ExitApplication()
    {
        Close();
    }

    private void ShowAboutMessage()
    {
        var aboutWindow = new Window
        {
            Title = "关于",
            Width = 350,
            Height = 250,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            CanResize = false,
            SystemDecorations = SystemDecorations.BorderOnly,
            Topmost = true // 确保窗口在最前面
        };

        var border = new Border
        {
            Background = Avalonia.Media.Brushes.White,
            Padding = new Avalonia.Thickness(20)
        };

        var stackPanel = new StackPanel
        {
            Spacing = 10
        };

        var titleText = new TextBlock
        {
            Text = "TimeDisplayer",
            FontSize = 18,
            FontWeight = Avalonia.Media.FontWeight.Bold,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
        };

        var authorText = new TextBlock
        {
            Text = "作者：打赢北极熊的小企鹅",
            FontSize = 14,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            Margin = new Avalonia.Thickness(0, 20, 0, 0)
        };

        var versionText = new TextBlock
        {
            Text = "版本：1.0.0",
            FontSize = 12,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            Foreground = Avalonia.Media.Brushes.Gray
        };

        var repoButton = new Button
        {
            Content = "仓库：https://github.com/MiracleLau/TimeDisplayer",
            FontSize = 12,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            Background = Avalonia.Media.Brushes.Transparent,
            BorderBrush = Avalonia.Media.Brushes.Transparent,
            BorderThickness = new Avalonia.Thickness(0),
            Margin = new Avalonia.Thickness(0, 5, 0, 0),
            Cursor = new Avalonia.Input.Cursor(Avalonia.Input.StandardCursorType.Hand)
        };

        // 设置按钮文字颜色为蓝色
        repoButton.Foreground = Avalonia.Media.Brushes.Blue;

        var closeButton = new Button
        {
            Content = "确定",
            Width = 80,
            Height = 30,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            Margin = new Avalonia.Thickness(0, 20, 0, 0)
        };

        closeButton.Click += (s, e) => aboutWindow.Close();

        repoButton.Click += (s, e) =>
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/MiracleLau/TimeDisplayer",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                // 如果打开浏览器失败，可以在这里处理异常
                Console.WriteLine($"打开链接失败: {ex.Message}");
            }
        };

        stackPanel.Children.Add(titleText);
        stackPanel.Children.Add(authorText);
        stackPanel.Children.Add(versionText);
        stackPanel.Children.Add(repoButton);
        stackPanel.Children.Add(closeButton);

        border.Child = stackPanel;
        aboutWindow.Content = border;

        // 添加鼠标拖动功能
        border.PointerPressed += (s, e) =>
        {
            if (e.GetCurrentPoint(aboutWindow).Properties.IsLeftButtonPressed)
            {
                aboutWindow.BeginMoveDrag(e);
            }
        };

        // 使用Show而不是ShowDialog，这样不会阻塞主窗口
        aboutWindow.Show();
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);
        _settingsWindow?.Close();
        
        if (DataContext is MainWindowViewModel vm)
        {
            vm.PropertyChanged -= ViewModelPropertyChanged;
            vm.OpenSettingsRequested -= OpenSettingsWindow;
            vm.ExitApplicationRequested -= ExitApplication;
            vm.Dispose();
        }
    }
}