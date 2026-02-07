using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using BuildDockerfileProject.Models;

namespace BuildDockerfileProject.Services;

public class ProjectAnalyzer
{
    public ProjectInfo? AnalyzeProject(string csprojPath)
    {
        if (!File.Exists(csprojPath))
            return null;

        try
        {
            var doc = XDocument.Load(csprojPath);
            var projectElement = doc.Root;

            if (projectElement == null)
                return null;

            var projectInfo = new ProjectInfo
            {
                ProjectPath = csprojPath,
                ProjectName = Path.GetFileNameWithoutExtension(csprojPath)
            };

            // Extract PropertyGroup elements
            var propertyGroups = projectElement.Elements("PropertyGroup");
            foreach (var propertyGroup in propertyGroups)
            {
                var targetFramework = propertyGroup.Element("TargetFramework")?.Value;
                if (!string.IsNullOrEmpty(targetFramework))
                    projectInfo.TargetFramework = targetFramework;

                var outputType = propertyGroup.Element("OutputType")?.Value;
                if (!string.IsNullOrEmpty(outputType))
                    projectInfo.OutputType = outputType;

                var runtimeIdentifier = propertyGroup.Element("RuntimeIdentifier")?.Value;
                if (!string.IsNullOrEmpty(runtimeIdentifier))
                    projectInfo.RuntimeIdentifier = runtimeIdentifier;

                var assemblyName = propertyGroup.Element("AssemblyName")?.Value;
                if (!string.IsNullOrEmpty(assemblyName))
                    projectInfo.AssemblyName = assemblyName;
            }

            // Extract package references
            var itemGroups = projectElement.Elements("ItemGroup");
            foreach (var itemGroup in itemGroups)
            {
                var packageRefs = itemGroup.Elements("PackageReference");
                foreach (var packageRef in packageRefs)
                {
                    var include = packageRef.Attribute("Include")?.Value;
                    var version = packageRef.Attribute("Version")?.Value;
                    if (!string.IsNullOrEmpty(include))
                    {
                        projectInfo.PackageReferences.Add(
                            string.IsNullOrEmpty(version) ? include : $"{include} ({version})");
                    }
                }
            }

            // Detect if it's a web project
            projectInfo.IsWebProject = DetectWebProject(projectInfo);

            return projectInfo;
        }
        catch (Exception)
        {
            return null;
        }
    }

    private bool DetectWebProject(ProjectInfo projectInfo)
    {
        var webIndicators = new[]
        {
            "Microsoft.AspNetCore",
            "Microsoft.NET.Sdk.Web"
        };

        return projectInfo.PackageReferences.Any(p =>
            webIndicators.Any(indicator => p.Contains(indicator, StringComparison.OrdinalIgnoreCase)));
    }
}
