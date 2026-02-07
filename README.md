# Dockerfile Generator for .NET Projects

一个基于 Avalonia UI 开发的跨平台桌面应用，用于扫描 .NET 项目的 .csproj 文件并自动生成优化的 Dockerfile。

## 功能特性

### 🚀 核心功能
- **自动扫描分析** - 解析 .csproj 文件，提取项目信息
- **智能识别** - 自动检测项目类型（Web 应用 / 控制台应用 / 类库）
- **多框架支持** - 支持 .NET 6.0、7.0、8.0 及更高版本
- **多阶段构建** - 生成优化的多阶段 Dockerfile
- **层缓存优化** - 优化 Docker 层缓存以加快构建速度
- **配置持久化** - 自动保存和加载用户配置

### 📋 项目分析
- 目标框架（Target Framework）
- 输出类型（Output Type）
- 包引用列表（Package References）
- 项目类型检测（Web/Console）
- 运行时标识符（Runtime Identifier）

### 🐳 Docker 配置
- **基础镜像** - 自动根据框架版本选择合适的运行时镜像
- **构建镜像** - 自动选择对应的 SDK 镜像
- **工作目录** - 可配置容器内工作目录
- **端口暴露** - 自动为 Web 项目配置端口
- **构建选项**
  - 多阶段构建开关
  - 层缓存优化开关
  - 自定义入口点

### 💾 导出功能
- 预览生成的 Dockerfile
- 复制到剪贴板
- 保存到文件
- 自动生成 .dockerignore 文件

## 技术栈

- **UI 框架**: Avalonia UI 11.0
- **架构模式**: MVVM (Model-View-ViewModel)
- **依赖注入**: CommunityToolkit.Mvvm
- **响应式编程**: ReactiveUI
- **目标平台**: .NET 8.0
- **支持系统**: Windows, macOS, Linux

## 项目结构

```
BuildDockerfileProject/
├── src/
│   └── BuildDockerfileProject/
│       ├── Models/                 # 数据模型
│       │   ├── ProjectInfo.cs      # 项目信息模型
│       │   ├── DockerfileConfig.cs # Docker 配置模型
│       │   └── AppConfig.cs        # 应用配置模型
│       ├── ViewModels/             # 视图模型
│       │   └── MainWindowViewModel.cs
│       ├── Views/                  # 视图
│       │   ├── MainWindow.axaml
│       │   └── MainWindow.axaml.cs
│       ├── Services/               # 业务逻辑服务
│       │   ├── ProjectAnalyzer.cs  # .csproj 文件分析器
│       │   ├── DockerfileGenerator.cs # Dockerfile 生成器
│       │   └── ConfigService.cs    # 配置管理服务
│       ├── Converters/             # 值转换器
│       │   └── ValueConverters.cs
│       ├── App.axaml               # 应用程序资源
│       ├── App.axaml.cs            # 应用程序入口
│       └── Program.cs              # 主程序入口
├── BuildDockerfileProject.sln      # 解决方案文件
└── README.md                       # 项目说明
```

## 快速开始

### 前置要求
- .NET 8.0 SDK 或更高版本
- Visual Studio 2022 / JetBrains Rider / VS Code

### 构建项目

```bash
# 克隆仓库
git clone <repository-url>
cd BuildDockerfileProject

# 恢复依赖
dotnet restore

# 构建项目
dotnet build

# 运行应用
dotnet run --project src/BuildDockerfileProject/BuildDockerfileProject.csproj
```

### 发布应用

#### Windows
```bash
dotnet publish -c Release -r win-x64 --self-contained
```

#### macOS
```bash
dotnet publish -c Release -r osx-x64 --self-contained
```

#### Linux
```bash
dotnet publish -c Release -r linux-x64 --self-contained
```

## 使用指南

### 1. 选择项目
点击 "Browse .csproj File" 按钮，选择你的 .NET 项目文件（.csproj）。

### 2. 查看项目信息
应用会自动分析并显示：
- 项目名称
- 目标框架
- 输出类型
- 项目类型（Web/Console）
- 所有包引用

### 3. 配置 Docker 选项
根据需要调整以下配置：
- **Base Image**: 运行时基础镜像（自动推荐）
- **Build Image**: 构建镜像（自动推荐）
- **Work Directory**: 容器内工作目录（默认 /app）
- **Expose Port**: 暴露的端口号（Web 项目自动设置为 8080）
- **Use Multi-Stage Build**: 启用多阶段构建（推荐）
- **Optimize Layer Caching**: 优化层缓存（推荐）

### 4. 生成 Dockerfile
点击 "Generate Dockerfile" 按钮，在右侧查看生成的 Dockerfile。

### 5. 导出结果
- **Copy to Clipboard**: 复制 Dockerfile 到剪贴板
- **Save Dockerfile**: 保存 Dockerfile 到文件（同时生成 .dockerignore）

## 生成的 Dockerfile 示例

### Web 应用（多阶段构建）
```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies (for layer caching)
COPY ["MyWebApp.csproj", "./"]
RUN dotnet restore

# Copy everything else and build
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

# Copy published files from build stage
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "MyWebApp.dll"]
```

## 配置文件位置

应用配置保存在：
- **Windows**: `%APPDATA%\BuildDockerfileProject\config.json`
- **macOS**: `~/Library/Application Support/BuildDockerfileProject/config.json`
- **Linux**: `~/.config/BuildDockerfileProject/config.json`

## 特性说明

### 智能项目类型检测
通过分析包引用自动检测项目类型：
- 包含 `Microsoft.AspNetCore.*` → Web 应用
- 其他 → 控制台应用/类库

### 自动镜像选择
根据目标框架自动选择合适的镜像：
- `net8.0` → `mcr.microsoft.com/dotnet/aspnet:8.0` (Web) 或 `runtime:8.0` (Console)
- `net7.0` → `mcr.microsoft.com/dotnet/aspnet:7.0` (Web) 或 `runtime:7.0` (Console)
- 构建镜像自动匹配 SDK 版本

### 层缓存优化
启用层缓存优化时，会先复制 .csproj 文件并执行 restore，然后再复制其他文件，这样可以充分利用 Docker 层缓存。

## 贡献指南

欢迎提交 Issue 和 Pull Request！

### 开发建议
1. Fork 本仓库
2. 创建特性分支 (`git checkout -b feature/AmazingFeature`)
3. 提交更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 开启 Pull Request

## 许可证

本项目采用 MIT 许可证 - 查看 [LICENSE](LICENSE) 文件了解详情。

## 作者

Your Name

## 致谢

- [Avalonia UI](https://avaloniaui.net/) - 跨平台 UI 框架
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet) - MVVM 工具包
- [.NET](https://dotnet.microsoft.com/) - 应用程序框架

## 更新日志

### v1.0.0 (2026-02-07)
- ✨ 初始版本发布
- 🎯 支持 .csproj 文件分析
- 🐳 自动生成优化的 Dockerfile
- 💾 配置持久化功能
- 🎨 现代化 UI 设计
