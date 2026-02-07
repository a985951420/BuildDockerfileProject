namespace BuildDockerfileProject.Models;

public class DockerfileConfig
{
    public string BaseImage { get; set; } = "mcr.microsoft.com/dotnet/aspnet:8.0";
    public string BuildImage { get; set; } = "mcr.microsoft.com/dotnet/sdk:8.0";
    public string WorkDir { get; set; } = "/app";
    public int? ExposePort { get; set; }
    public bool UseMultiStage { get; set; } = true;
    public bool OptimizeLayerCaching { get; set; } = true;
    public string? EntryPoint { get; set; }
}
