using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BuildDockerfileProject.Models;
using BuildDockerfileProject.Services;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System.Collections.ObjectModel;

namespace BuildDockerfileProject.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly ProjectAnalyzer _projectAnalyzer;
    private readonly DockerfileGenerator _dockerfileGenerator;
    private readonly ConfigService _configService;
    private AppConfig _appConfig;

    [ObservableProperty]
    private string _selectedProjectPath = string.Empty;

    [ObservableProperty]
    private string _projectName = string.Empty;

    [ObservableProperty]
    private string _targetFramework = string.Empty;

    [ObservableProperty]
    private string _outputType = string.Empty;

    [ObservableProperty]
    private bool _isWebProject;

    [ObservableProperty]
    private ObservableCollection<string> _packageReferences = new();

    [ObservableProperty]
    private string _baseImage = "mcr.microsoft.com/dotnet/aspnet:8.0";

    [ObservableProperty]
    private string _buildImage = "mcr.microsoft.com/dotnet/sdk:8.0";

    [ObservableProperty]
    private string _workDir = "/app";

    [ObservableProperty]
    private string _exposePort = "80";

    [ObservableProperty]
    private bool _useMultiStage = true;

    [ObservableProperty]
    private bool _optimizeLayerCaching = true;

    [ObservableProperty]
    private string _generatedDockerfile = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private bool _hasProjectLoaded;

    private ProjectInfo? _currentProjectInfo;

    public MainWindowViewModel()
    {
        _projectAnalyzer = new ProjectAnalyzer();
        _dockerfileGenerator = new DockerfileGenerator();
        _configService = new ConfigService();
        _appConfig = _configService.LoadConfig();

        // Load last used settings
        LoadSettings();
    }

    // Method to be called from View with Window parameter
    public async Task BrowseProject(Window? window)
    {
        if (window == null) return;

        var storageProvider = window.StorageProvider;
        var files = await storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select .csproj file",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("C# Project Files")
                {
                    Patterns = new[] { "*.csproj" }
                }
            }
        });

        if (files.Count > 0)
        {
            var filePath = files[0].Path.LocalPath;
            LoadProject(filePath);
        }
    }

    [RelayCommand]
    private void LoadProject(string projectPath)
    {
        try
        {
            StatusMessage = "Analyzing project...";
            _currentProjectInfo = _projectAnalyzer.AnalyzeProject(projectPath);

            if (_currentProjectInfo != null)
            {
                SelectedProjectPath = projectPath;
                ProjectName = _currentProjectInfo.ProjectName;
                TargetFramework = _currentProjectInfo.TargetFramework;
                OutputType = _currentProjectInfo.OutputType ?? "N/A";
                IsWebProject = _currentProjectInfo.IsWebProject;

                PackageReferences.Clear();
                foreach (var package in _currentProjectInfo.PackageReferences)
                {
                    PackageReferences.Add(package);
                }

                // Auto-configure based on project type
                if (IsWebProject)
                {
                    BaseImage = GetBaseImageForFramework(_currentProjectInfo.TargetFramework, true);
                    BuildImage = GetBuildImageForFramework(_currentProjectInfo.TargetFramework);
                    ExposePort = "8080";
                }
                else
                {
                    BaseImage = GetBaseImageForFramework(_currentProjectInfo.TargetFramework, false);
                    BuildImage = GetBuildImageForFramework(_currentProjectInfo.TargetFramework);
                }

                HasProjectLoaded = true;
                StatusMessage = $"Project loaded: {ProjectName}";

                // Save to config
                _appConfig.LastProjectPath = projectPath;
                _configService.SaveConfig(_appConfig);

                // Auto-generate
                GenerateDockerfileCommand.Execute(null);
            }
            else
            {
                StatusMessage = "Failed to analyze project";
                HasProjectLoaded = false;
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            HasProjectLoaded = false;
        }
    }

    [RelayCommand]
    private void GenerateDockerfile()
    {
        if (_currentProjectInfo == null)
        {
            StatusMessage = "Please load a project first";
            return;
        }

        try
        {
            StatusMessage = "Generating Dockerfile...";

            var config = new DockerfileConfig
            {
                BaseImage = BaseImage,
                BuildImage = BuildImage,
                WorkDir = WorkDir,
                ExposePort = int.TryParse(ExposePort, out var port) ? port : null,
                UseMultiStage = UseMultiStage,
                OptimizeLayerCaching = OptimizeLayerCaching
            };

            GeneratedDockerfile = _dockerfileGenerator.GenerateDockerfile(_currentProjectInfo, config);
            StatusMessage = "Dockerfile generated successfully";

            // Save settings
            SaveSettings();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error generating Dockerfile: {ex.Message}";
        }
    }

    // Method to be called from View with Window parameter
    public async Task SaveDockerfile(Window? window)
    {
        if (window == null || string.IsNullOrEmpty(GeneratedDockerfile)) return;

        var storageProvider = window.StorageProvider;
        var file = await storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save Dockerfile",
            SuggestedFileName = "Dockerfile",
            DefaultExtension = ""
        });

        if (file != null)
        {
            try
            {
                await File.WriteAllTextAsync(file.Path.LocalPath, GeneratedDockerfile);
                StatusMessage = $"Dockerfile saved to {file.Path.LocalPath}";

                // Also save .dockerignore
                var dockerignorePath = Path.Combine(
                    Path.GetDirectoryName(file.Path.LocalPath) ?? "",
                    ".dockerignore"
                );
                await File.WriteAllTextAsync(dockerignorePath, _dockerfileGenerator.GenerateDockerignore());
                StatusMessage += " and .dockerignore created";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error saving file: {ex.Message}";
            }
        }
    }

    [RelayCommand]
    private void CopyToClipboard()
    {
        // This will be handled by the view with platform-specific clipboard access
    }

    private void LoadSettings()
    {
        if (!string.IsNullOrEmpty(_appConfig.LastProjectPath) && File.Exists(_appConfig.LastProjectPath))
        {
            // Optionally auto-load last project
        }

        if (_appConfig.DockerfileConfig != null)
        {
            BaseImage = _appConfig.DockerfileConfig.BaseImage;
            BuildImage = _appConfig.DockerfileConfig.BuildImage;
            WorkDir = _appConfig.DockerfileConfig.WorkDir;
            UseMultiStage = _appConfig.DockerfileConfig.UseMultiStage;
            OptimizeLayerCaching = _appConfig.DockerfileConfig.OptimizeLayerCaching;
        }
    }

    private void SaveSettings()
    {
        _appConfig.DockerfileConfig = new DockerfileConfig
        {
            BaseImage = BaseImage,
            BuildImage = BuildImage,
            WorkDir = WorkDir,
            ExposePort = int.TryParse(ExposePort, out var port) ? port : null,
            UseMultiStage = UseMultiStage,
            OptimizeLayerCaching = OptimizeLayerCaching
        };

        _configService.SaveConfig(_appConfig);
    }

    private string GetBaseImageForFramework(string framework, bool isWeb)
    {
        var version = ExtractVersionFromFramework(framework);
        return isWeb
            ? $"mcr.microsoft.com/dotnet/aspnet:{version}"
            : $"mcr.microsoft.com/dotnet/runtime:{version}";
    }

    private string GetBuildImageForFramework(string framework)
    {
        var version = ExtractVersionFromFramework(framework);
        return $"mcr.microsoft.com/dotnet/sdk:{version}";
    }

    private string ExtractVersionFromFramework(string framework)
    {
        // Extract version from formats like "net8.0", "net7.0", etc.
        if (framework.StartsWith("net") && framework.Contains("."))
        {
            var versionPart = framework.Substring(3); // Remove "net"
            return versionPart;
        }
        return "8.0"; // Default
    }
}
