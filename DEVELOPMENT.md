# 开发指南

## 开发环境设置

### 必需工具
- .NET 8.0 SDK
- IDE (推荐以下之一):
  - Visual Studio 2022 (带 Avalonia 扩展)
  - JetBrains Rider
  - VS Code (带 C# 和 Avalonia 扩展)

### Avalonia 扩展安装

#### Visual Studio
```bash
# 在 Visual Studio 中通过扩展管理器安装
Avalonia for Visual Studio 2022
```

#### VS Code
```bash
# 推荐安装以下扩展
- C# (Microsoft)
- Avalonia for VSCode
```

## 项目架构

### MVVM 模式
本项目遵循 MVVM (Model-View-ViewModel) 架构模式：

```
┌─────────────┐         ┌──────────────────┐         ┌────────────┐
│    View     │────────▶│   ViewModel      │────────▶│   Model    │
│   (XAML)    │◀────────│ (Logic & State)  │◀────────│   (Data)   │
└─────────────┘         └──────────────────┘         └────────────┘
                               │
                               ▼
                        ┌──────────────┐
                        │   Services   │
                        └──────────────┘
```

### 目录说明

- **Models/** - 数据模型和实体类
  - `ProjectInfo.cs` - 表示 .csproj 项目信息
  - `DockerfileConfig.cs` - Docker 配置选项
  - `AppConfig.cs` - 应用程序配置

- **ViewModels/** - 视图模型，处理 UI 逻辑
  - `MainWindowViewModel.cs` - 主窗口的业务逻辑

- **Views/** - XAML 视图文件
  - `MainWindow.axaml` - 主窗口 UI 定义
  - `MainWindow.axaml.cs` - 主窗口代码后置

- **Services/** - 业务逻辑服务
  - `ProjectAnalyzer.cs` - 分析 .csproj 文件
  - `DockerfileGenerator.cs` - 生成 Dockerfile
  - `ConfigService.cs` - 配置文件管理

- **Converters/** - 数据绑定值转换器
  - `ValueConverters.cs` - 布尔值到颜色/文本的转换

## 核心功能实现

### 1. 项目文件分析 (ProjectAnalyzer)

使用 `System.Xml.Linq` 解析 .csproj XML 文件：

```csharp
public ProjectInfo? AnalyzeProject(string csprojPath)
{
    var doc = XDocument.Load(csprojPath);
    // 提取 PropertyGroup 元素
    // 提取 PackageReference 元素
    // 检测项目类型
}
```

关键点：
- 支持新版 SDK 样式的 .csproj 格式
- 提取目标框架、输出类型等元数据
- 通过包引用判断项目类型

### 2. Dockerfile 生成 (DockerfileGenerator)

支持两种构建模式：

#### 多阶段构建（推荐）
```dockerfile
FROM sdk AS build
WORKDIR /src
COPY ["project.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet publish -o /app/publish

FROM runtime AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "app.dll"]
```

优点：
- 最终镜像体积小
- 不包含构建工具
- 更安全

#### 单阶段构建
```dockerfile
FROM sdk
WORKDIR /app
COPY . .
RUN dotnet build
ENTRYPOINT ["dotnet", "run"]
```

优点：
- 简单直接
- 适合开发调试

### 3. 配置持久化 (ConfigService)

使用 `System.Text.Json` 序列化配置到用户目录：

```csharp
var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
var configPath = Path.Combine(appDataPath, "BuildDockerfileProject", "config.json");
```

## 添加新功能

### 示例：添加新的项目检测逻辑

1. **修改 Model**
```csharp
// Models/ProjectInfo.cs
public bool IsBlazorProject { get; set; }
```

2. **更新 Service**
```csharp
// Services/ProjectAnalyzer.cs
private bool DetectBlazorProject(ProjectInfo projectInfo)
{
    return projectInfo.PackageReferences.Any(p =>
        p.Contains("Microsoft.AspNetCore.Components", StringComparison.OrdinalIgnoreCase));
}
```

3. **更新 ViewModel**
```csharp
// ViewModels/MainWindowViewModel.cs
[ObservableProperty]
private bool _isBlazorProject;

// 在 LoadProject 中
IsBlazorProject = _currentProjectInfo.IsBlazorProject;
```

4. **更新 View**
```xml
<!-- Views/MainWindow.axaml -->
<TextBlock Text="{Binding IsBlazorProject}" />
```

## 调试技巧

### 1. XAML 预览
在 Visual Studio 或 Rider 中可以实时预览 XAML：
- 使用 Design.DataContext 设置设计时数据
- 使用 d:DesignWidth 和 d:DesignHeight 设置预览尺寸

### 2. 数据绑定调试
在 App.axaml.cs 中启用跟踪日志：
```csharp
.LogToTrace(LogEventLevel.Debug)
```

### 3. 热重载
.NET 8 支持 XAML 热重载，修改后无需重启应用

## 测试

### 创建测试项目
```bash
dotnet new xunit -n BuildDockerfileProject.Tests
dotnet add BuildDockerfileProject.Tests reference src/BuildDockerfileProject/BuildDockerfileProject.csproj
```

### 单元测试示例
```csharp
public class ProjectAnalyzerTests
{
    [Fact]
    public void AnalyzeProject_ValidCsproj_ReturnsProjectInfo()
    {
        // Arrange
        var analyzer = new ProjectAnalyzer();
        var testCsproj = "path/to/test.csproj";

        // Act
        var result = analyzer.AnalyzeProject(testCsproj);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("test", result.ProjectName);
    }
}
```

## 构建和发布

### 开发构建
```bash
dotnet build
```

### 发布（单文件）
```bash
# Windows
dotnet publish -c Release -r win-x64 /p:PublishSingleFile=true --self-contained

# macOS
dotnet publish -c Release -r osx-x64 /p:PublishSingleFile=true --self-contained

# Linux
dotnet publish -c Release -r linux-x64 /p:PublishSingleFile=true --self-contained
```

### 发布（带修剪）
```bash
dotnet publish -c Release -r win-x64 /p:PublishTrimmed=true --self-contained
```

## 代码规范

### C# 编码规范
- 使用 C# 最新特性（C# 12）
- 启用 nullable 引用类型
- 使用 file-scoped namespaces
- 遵循 .NET 命名约定

### XAML 规范
- 使用有意义的 x:Name
- 合理使用 Grid、StackPanel、DockPanel
- 避免在 XAML 中硬编码尺寸
- 使用 Margin 和 Padding 保持间距一致

## 性能优化

### UI 性能
- 使用 CompiledBindings 而非反射绑定
- 虚拟化长列表（VirtualizingStackPanel）
- 避免在 UI 线程执行耗时操作

### 内存管理
- 及时释放事件订阅
- 使用 WeakEventManager 避免内存泄漏
- 合理使用 IDisposable

## 常见问题

### Q: Avalonia 预览器不工作
A: 确保安装了正确的 IDE 扩展，并且项目已成功构建。

### Q: 数据绑定不更新
A: 检查是否实现了 INotifyPropertyChanged 或使用了 [ObservableProperty]。

### Q: 跨平台问题
A: 避免使用平台特定的 API，使用 Avalonia 提供的抽象层。

## 参考资源

- [Avalonia 官方文档](https://docs.avaloniaui.net/)
- [CommunityToolkit.Mvvm 文档](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/)
- [.NET API 浏览器](https://learn.microsoft.com/en-us/dotnet/api/)
- [Docker 文档](https://docs.docker.com/)
