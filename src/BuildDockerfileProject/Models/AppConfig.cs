using System.ComponentModel;

namespace BuildDockerfileProject.Models;

public class AppConfig : INotifyPropertyChanged
{
    private string _lastProjectPath = string.Empty;
    private string _defaultOutputPath = string.Empty;
    private DockerfileConfig _dockerfileConfig = new();

    public string LastProjectPath
    {
        get => _lastProjectPath;
        set
        {
            _lastProjectPath = value;
            OnPropertyChanged(nameof(LastProjectPath));
        }
    }

    public string DefaultOutputPath
    {
        get => _defaultOutputPath;
        set
        {
            _defaultOutputPath = value;
            OnPropertyChanged(nameof(DefaultOutputPath));
        }
    }

    public DockerfileConfig DockerfileConfig
    {
        get => _dockerfileConfig;
        set
        {
            _dockerfileConfig = value;
            OnPropertyChanged(nameof(DockerfileConfig));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
