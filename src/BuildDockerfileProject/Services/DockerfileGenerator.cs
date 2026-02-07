using System;
using System.IO;
using System.Linq;
using System.Text;
using BuildDockerfileProject.Models;

namespace BuildDockerfileProject.Services;

public class DockerfileGenerator
{
    public string GenerateDockerfile(ProjectInfo projectInfo, DockerfileConfig config)
    {
        var sb = new StringBuilder();

        if (config.UseMultiStage)
        {
            GenerateMultiStageDockerfile(sb, projectInfo, config);
        }
        else
        {
            GenerateSingleStageDockerfile(sb, projectInfo, config);
        }

        return sb.ToString();
    }

    private void GenerateMultiStageDockerfile(StringBuilder sb, ProjectInfo projectInfo, DockerfileConfig config)
    {
        var projectDir = Path.GetDirectoryName(projectInfo.ProjectPath) ?? "";
        var projectFileName = Path.GetFileName(projectInfo.ProjectPath);
        var assemblyName = projectInfo.AssemblyName ?? projectInfo.ProjectName;

        // Build stage
        sb.AppendLine($"# Build stage");
        sb.AppendLine($"FROM {config.BuildImage} AS build");
        sb.AppendLine($"WORKDIR /src");
        sb.AppendLine();

        // Copy csproj and restore
        if (config.OptimizeLayerCaching)
        {
            sb.AppendLine("# Copy csproj and restore dependencies (for layer caching)");
            sb.AppendLine($"COPY [\"{projectFileName}\", \"./\"]");
            sb.AppendLine("RUN dotnet restore");
            sb.AppendLine();
        }

        // Copy everything else and build
        sb.AppendLine("# Copy everything else and build");
        sb.AppendLine("COPY . .");

        if (!config.OptimizeLayerCaching)
        {
            sb.AppendLine("RUN dotnet restore");
        }

        sb.AppendLine($"RUN dotnet publish -c Release -o /app/publish");
        sb.AppendLine();

        // Runtime stage
        sb.AppendLine("# Runtime stage");
        sb.AppendLine($"FROM {config.BaseImage} AS runtime");
        sb.AppendLine($"WORKDIR {config.WorkDir}");

        if (config.ExposePort.HasValue)
        {
            sb.AppendLine($"EXPOSE {config.ExposePort.Value}");
        }

        sb.AppendLine();
        sb.AppendLine("# Copy published files from build stage");
        sb.AppendLine("COPY --from=build /app/publish .");
        sb.AppendLine();

        // Entry point
        var entryPoint = config.EntryPoint ?? $"dotnet {assemblyName}.dll";
        sb.AppendLine($"ENTRYPOINT [\"{entryPoint.Split(' ')[0]}\", \"{string.Join("\", \"", entryPoint.Split(' ').Skip(1))}\"]");
    }

    private void GenerateSingleStageDockerfile(StringBuilder sb, ProjectInfo projectInfo, DockerfileConfig config)
    {
        var projectFileName = Path.GetFileName(projectInfo.ProjectPath);
        var assemblyName = projectInfo.AssemblyName ?? projectInfo.ProjectName;

        sb.AppendLine($"FROM {config.BuildImage}");
        sb.AppendLine($"WORKDIR {config.WorkDir}");
        sb.AppendLine();

        sb.AppendLine("# Copy csproj and restore");
        sb.AppendLine($"COPY [\"{projectFileName}\", \"./\"]");
        sb.AppendLine("RUN dotnet restore");
        sb.AppendLine();

        sb.AppendLine("# Copy everything else and build");
        sb.AppendLine("COPY . .");
        sb.AppendLine("RUN dotnet build -c Release");
        sb.AppendLine();

        if (config.ExposePort.HasValue)
        {
            sb.AppendLine($"EXPOSE {config.ExposePort.Value}");
        }

        var entryPoint = config.EntryPoint ?? $"dotnet run --no-build -c Release";
        sb.AppendLine($"ENTRYPOINT [\"{entryPoint.Split(' ')[0]}\", \"{string.Join("\", \"", entryPoint.Split(' ').Skip(1))}\"]");
    }

    public string GenerateDockerignore()
    {
        return @"**/.classpath
**/.dockerignore
**/.env
**/.git
**/.gitignore
**/.project
**/.settings
**/.toolstarget
**/.vs
**/.vscode
**/*.*proj.user
**/*.dbmdl
**/*.jfm
**/azds.yaml
**/bin
**/charts
**/docker-compose*
**/Dockerfile*
**/node_modules
**/npm-debug.log
**/obj
**/secrets.dev.yaml
**/values.dev.yaml
LICENSE
README.md";
    }
}
