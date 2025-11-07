using System;
using Avalonia.Controls;
using TimeDisplayer.ViewModels;

namespace TimeDisplayer.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow(MainWindowViewModel mainWindowViewModel)
    {
        InitializeComponent();
        DataContext = new SettingsWindowViewModel(mainWindowViewModel);
    }

    private void CloseButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}