#!/bin/bash

# TimeDisplayer 跨平台编译脚本
# 一键编译 Windows x64、macOS x64 和 macOS ARM64 版本

set -e  # 遇到错误时退出

echo "🚀 开始编译 TimeDisplayer 跨平台版本..."
echo "=================================="

# 获取项目根目录
PROJECT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$PROJECT_ROOT/TimeDisplayer"

# 清理之前的发布文件
echo "🧹 清理之前的发布文件..."
rm -rf bin/Release/net9.0/*/publish

# 编译 Windows x64 版本（保持原有配置不变，已适配无控制台）
echo ""
echo "🪟 正在编译 Windows x64 版本..."
dotnet publish -c Release -r win-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true \
  -p:DebugType=embedded \
  -p:IncludeAllContentForSelfExtract=true \
  -p:UseAppHost=true \
  -p:StartupObject=TimeDisplayer.Program

if [ $? -eq 0 ]; then
    echo "✅ Windows x64 版本编译成功！"
    echo "📁 输出路径: bin/Release/net9.0/win-x64/publish/TimeDisplayer.exe"
else
    echo "❌ Windows x64 版本编译失败！"
    exit 1
fi

# 编译 macOS x64 版本（新增 2 个关键参数，取消控制台弹窗）
echo ""
echo "🍎 正在编译 macOS x64 版本..."
dotnet publish -c Release -r osx-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true \
  -p:DebugType=embedded \
  -p:IncludeAllContentForSelfExtract=true \
  -p:OutputType=WinExe \
  -p:UseAppHost=true

if [ $? -eq 0 ]; then
    echo "✅ macOS x64 版本编译成功！"
    echo "📁 输出路径: bin/Release/net9.0/osx-x64/publish/TimeDisplayer.app" # 改为 .app 路径
else
    echo "❌ macOS x64 版本编译失败！"
    exit 1
fi

# 编译 macOS ARM64 版本（同 x64，新增 2 个关键参数）
echo ""
echo "🍎💪 正在编译 macOS ARM64 (Apple Silicon) 版本..."
dotnet publish -c Release -r osx-arm64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true \
  -p:DebugType=embedded \
  -p:IncludeAllContentForSelfExtract=true \
  -p:OutputType=WinExe \
  -p:UseAppHost=true

if [ $? -eq 0 ]; then
    echo "✅ macOS ARM64 版本编译成功！"
    echo "📁 输出路径: bin/Release/net9.0/osx-arm64/publish/TimeDisplayer.app" # 改为 .app 路径
else
    echo "❌ macOS ARM64 版本编译失败！"
    exit 1
fi

# 显示编译结果（更新 macOS 输出路径和提示）
echo ""
echo "=================================="
echo "🎉 所有平台编译完成！"
echo ""
echo "📦 编译结果:"
echo "  🪟 Windows x64: bin/Release/net9.0/win-x64/publish/TimeDisplayer.exe"
echo "  🍎 macOS x64:   bin/Release/net9.0/osx-x64/publish/TimeDisplayer.app" # 改为 .app
echo "  🍎💪 macOS ARM64: bin/Release/net9.0/osx-arm64/publish/TimeDisplayer.app" # 改为 .app
echo ""
echo "💡 提示:"
echo "  - Windows 版本为 .exe 可执行文件，双击运行不会弹出控制台窗口"
echo "  - macOS 版本为 .app 捆绑包，双击直接运行（无需手动加执行权限，无控制台弹窗）"
echo "  - 所有版本都是单文件发布，包含了所有依赖项"
echo "=================================="
