# 快速开始指南

## 运行应用

### 开发模式
```bash
# 在项目根目录运行
dotnet run --project src/BuildDockerfileProject/BuildDockerfileProject.csproj
```

### 发布应用

#### Windows
```bash
dotnet publish src/BuildDockerfileProject/BuildDockerfileProject.csproj -c Release -r win-x64 --self-contained -o publish/win-x64
```

#### macOS
```bash
dotnet publish src/BuildDockerfileProject/BuildDockerfileProject.csproj -c Release -r osx-x64 --self-contained -o publish/osx-x64
```

#### Linux
```bash
dotnet publish src/BuildDockerfileProject/BuildDockerfileProject.csproj -c Release -r linux-x64 --self-contained -o publish/linux-x64
```

## 使用步骤

### 1. 启动应用
运行编译好的应用程序，您将看到现代化的界面。

### 2. 选择项目
- 点击 **"Browse .csproj File"** 按钮
- 导航到您的 .NET 项目目录
- 选择 `.csproj` 文件

### 3. 查看分析结果
应用会自动分析并显示：
- 项目名称
- 目标框架版本（如 net8.0）
- 输出类型（如 Exe、Library）
- 项目类型（Web 应用或控制台应用）
- 所有 NuGet 包引用

### 4. 配置 Docker 选项

#### 自动配置
应用会根据项目类型自动推荐配置：

**Web 应用：**
- Base Image: `mcr.microsoft.com/dotnet/aspnet:8.0`
- Build Image: `mcr.microsoft.com/dotnet/sdk:8.0`
- Expose Port: `8080`

**控制台应用：**
- Base Image: `mcr.microsoft.com/dotnet/runtime:8.0`
- Build Image: `mcr.microsoft.com/dotnet/sdk:8.0`
- 不暴露端口

#### 手动调整
您可以根据需求修改：
- **Base Image**: 运行时镜像
- **Build Image**: 构建镜像
- **Work Directory**: 容器内工作目录（默认 `/app`）
- **Expose Port**: 需要暴露的端口号
- **Use Multi-Stage Build**: ✅ 推荐开启（减小镜像体积）
- **Optimize Layer Caching**: ✅ 推荐开启（加快构建速度）

### 5. 生成 Dockerfile
点击绿色的 **"Generate Dockerfile"** 按钮，右侧将显示生成的 Dockerfile。

### 6. 保存或复制

#### 复制到剪贴板
点击 **"Copy to Clipboard"** 按钮，将 Dockerfile 内容复制到剪贴板。

#### 保存到文件
1. 点击蓝色的 **"Save Dockerfile"** 按钮
2. 选择保存位置
3. 应用会同时生成 `Dockerfile` 和 `.dockerignore` 文件

## 生成的 Dockerfile 示例

### ASP.NET Core Web 应用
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

### 控制台应用
```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies (for layer caching)
COPY ["MyConsoleApp.csproj", "./"]
RUN dotnet restore

# Copy everything else and build
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

# Copy published files from build stage
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "MyConsoleApp.dll"]
```

## 使用生成的 Dockerfile

### 1. 将文件复制到项目根目录
确保 `Dockerfile` 和 `.dockerignore` 与 `.csproj` 文件在同一目录。

### 2. 构建 Docker 镜像
```bash
docker build -t my-app:latest .
```

### 3. 运行容器

#### Web 应用
```bash
docker run -d -p 8080:8080 my-app:latest
```

然后访问 `http://localhost:8080`

#### 控制台应用
```bash
docker run --rm my-app:latest
```

## 高级技巧

### 自定义端口映射
如果您的应用监听不同的端口，可以在配置中修改 "Expose Port"。

### 环境变量
如果需要环境变量，可以在生成 Dockerfile 后手动添加：
```dockerfile
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
```

### 多项目解决方案
对于包含多个项目的解决方案，请选择主项目（入口点）的 `.csproj` 文件。

### .dockerignore 的作用
生成的 `.dockerignore` 文件会排除：
- `bin/` 和 `obj/` 目录
- `.git/` 目录
- `.vs/` 和 `.vscode/` 目录
- 其他不需要的文件

这可以显著加快 Docker 构建速度。

## 常见问题

### Q: 为什么推荐多阶段构建？
A: 多阶段构建可以：
- 大幅减小最终镜像体积（只包含运行时，不包含 SDK）
- 提高安全性（减少攻击面）
- 加快容器启动速度

### Q: 层缓存优化是什么？
A: 先复制 `.csproj` 并执行 `restore`，再复制其他文件。这样当源代码改变但依赖不变时，Docker 可以重用缓存的依赖层。

### Q: 如何修改生成的 Dockerfile？
A: 生成后您可以自由编辑 Dockerfile。应用生成的是一个优化的起点，您可以根据具体需求进行调整。

### Q: 应用支持哪些 .NET 版本？
A: 支持所有使用 SDK 样式 `.csproj` 格式的项目，包括 .NET 6、7、8 及更高版本。

## 配置文件位置

应用配置自动保存在：
- **Windows**: `%APPDATA%\BuildDockerfileProject\config.json`
- **macOS**: `~/Library/Application Support/BuildDockerfileProject/config.json`
- **Linux**: `~/.config/BuildDockerfileProject/config.json`

包含：
- 最后使用的项目路径
- Docker 配置偏好设置

## 需要帮助？

如果遇到问题：
1. 检查 `.csproj` 文件格式是否正确
2. 确保项目可以正常 `dotnet build`
3. 查看应用底部的状态栏消息
4. 参考 [README.md](README.md) 和 [DEVELOPMENT.md](DEVELOPMENT.md)
