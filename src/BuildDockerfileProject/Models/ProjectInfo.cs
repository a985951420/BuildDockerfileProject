using System.Collections.Generic;

namespace BuildDockerfileProject.Models;

public class ProjectInfo
{
    public string ProjectPath { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string TargetFramework { get; set; } = string.Empty;
    public string? OutputType { get; set; }
    public bool IsWebProject { get; set; }
    public List<string> PackageReferences { get; set; } = new();
    public string? RuntimeIdentifier { get; set; }
    public string? AssemblyName { get; set; }
}
