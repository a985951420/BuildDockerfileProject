using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input.Platform;
using BuildDockerfileProject.ViewModels;

namespace BuildDockerfileProject.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void BrowseProject_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            await viewModel.BrowseProject(this);
        }
    }

    private async void SaveDockerfile_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel)
        {
            await viewModel.SaveDockerfile(this);
        }
    }

    private async void CopyToClipboard_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel viewModel &&
            !string.IsNullOrEmpty(viewModel.GeneratedDockerfile))
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
            if (clipboard != null)
            {
                await clipboard.SetTextAsync(viewModel.GeneratedDockerfile);
                viewModel.StatusMessage = "Dockerfile copied to clipboard";
            }
        }
    }
}
