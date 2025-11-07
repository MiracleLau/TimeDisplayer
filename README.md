# TimeDisplayer - 时间悬浮窗

一个基于Avalonia的跨平台时间悬浮窗应用程序，支持自定义外观和行为设置。

## 功能特性

### 核心功能
- **实时时间显示** - 显示当前时间，每秒自动更新
- **无边框窗口** - 简洁的悬浮窗设计，不干扰其他应用
- **窗口拖动** - 支持鼠标左键拖动窗口到任意位置
- **右键菜单** - 右键点击窗口可打开设置菜单

### 自定义设置
- **窗口大小** - 可调整窗口宽度和高度
- **外观设置** - 自定义背景颜色、字体颜色、字体大小
- **透明度** - 支持0.1-1.0的不透明度调节
- **窗口置顶** - 可选择是否让窗口始终置顶显示

### 配置管理
- **自动保存** - 设置更改自动保存到配置文件
- **持久化存储** - 配置保存在本地，下次启动自动应用

## 技术栈

- **框架**: Avalonia UI (跨平台.NET UI框架)
- **语言**: C# 
- **架构**: MVVM (Model-View-ViewModel)
- **依赖注入**: CommunityToolkit.Mvvm

## 项目结构

```
TimeDisplayer/
├── Models/                 # 数据模型
│   └── ConfigModel.cs     # 配置数据模型
├── Services/              # 服务层
│   └── ConfigService.cs   # 配置管理服务
├── ViewModels/            # 视图模型
│   ├── MainWindowViewModel.cs    # 主窗口视图模型
│   ├── SettingsWindowViewModel.cs # 设置窗口视图模型
│   └── ViewModelBase.cs          # 视图模型基类
├── Views/                 # 视图层
│   ├── MainWindow.axaml   # 主窗口视图
│   ├── MainWindow.axaml.cs
│   ├── SettingsWindow.axaml # 设置窗口视图
│   └── SettingsWindow.axaml.cs
├── App.axaml             # 应用程序配置
├── App.axaml.cs
└── Program.cs            # 程序入口点
```

## 使用方法

### 运行应用
```bash
cd TimeDisplayer/TimeDisplayer
dotnet run
```

### 基本操作
1. **移动窗口**: 鼠标左键按住窗口拖动
2. **打开设置**: 右键点击窗口，选择"设置"
3. **退出应用**: 右键点击窗口，选择"退出"

### 设置说明
- **窗口宽度/高度**: 调整悬浮窗的大小
- **背景颜色**: 支持颜色名称(如"Black")或十六进制值(如"#000000")
- **字体颜色**: 支持颜色名称或十六进制值
- **字体大小**: 调整时间显示的字体大小
- **不透明度**: 调整窗口透明度(0.1-1.0)
- **窗口置顶**: 勾选后窗口将始终显示在最上层

## 配置存储

配置文件保存在用户目录下，路径根据操作系统不同：
- Windows: `%APPDATA%/TimeDisplayer/config.json`
- macOS: `~/Library/Application Support/TimeDisplayer/config.json`
- Linux: `~/.config/TimeDisplayer/config.json`

## 开发说明

### 构建项目
```bash
dotnet build
```

### 发布应用

#### 一键编译脚本（推荐）
```bash
# 编译所有平台
./build-all-platforms.sh

# 只编译 Windows x64
./build-win-x64.sh

# 只编译 macOS (x64 + ARM64)
./build-macos.sh
```

#### 手动编译
```bash
# Windows (推荐 - 无控制台窗口)
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true

# macOS x64 (Intel)
dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishSingleFile=true

# macOS ARM64 (Apple Silicon)
dotnet publish -c Release -r osx-arm64 --self-contained true -p:PublishSingleFile=true

# Linux
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
```

支持的运行时标识符：
- `win-x64` - Windows 64位
- `osx-x64` - macOS Intel 64位
- `osx-arm64` - macOS Apple Silicon
- `linux-x64` - Linux 64位

**注意**：
- 在Windows上发布时，确保使用`--self-contained true`和`-p:PublishSingleFile=true`参数可以避免控制台窗口弹出
- 编译后的可执行文件在 `bin/Release/net9.0/{运行时标识符}/publish/` 目录下
- macOS版本需要给予执行权限：`chmod +x TimeDisplayer`

## 许可证

MIT License

## 贡献

欢迎提交Issue和Pull Request来改进这个项目。