#!/bin/bash

# TimeDisplayer macOS 编译脚本
# 编译 macOS x64 和 ARM64 版本

set -e  # 遇到错误时退出

echo "🍎 开始编译 TimeDisplayer macOS 版本..."
echo "=================================="

# 获取项目根目录
PROJECT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$PROJECT_ROOT/TimeDisplayer"

# 清理之前的发布文件
echo "🧹 清理之前的发布文件..."
rm -rf bin/Release/net9.0/osx-*/publish

# 编译 macOS x64 版本
echo ""
echo "🔄 正在编译 macOS x64 版本..."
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
    echo "📁 输出路径: bin/Release/net9.0/osx-x64/publish/TimeDisplayer"
else
    echo "❌ macOS x64 版本编译失败！"
    exit 1
fi

# 编译 macOS ARM64 版本
echo ""
echo "🔄 正在编译 macOS ARM64 (Apple Silicon) 版本..."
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
    echo "📁 输出路径: bin/Release/net9.0/osx-arm64/publish/TimeDisplayer"
else
    echo "❌ macOS ARM64 版本编译失败！"
    exit 1
fi

# 显示编译结果
echo ""
echo "=================================="
echo "🎉 macOS 版本编译完成！"
echo ""
echo "📦 编译结果:"
echo "  🍎 macOS x64:   bin/Release/net9.0/osx-x64/publish/TimeDisplayer ($(ls -lh bin/Release/net9.0/osx-x64/publish/TimeDisplayer | awk '{print $5}'))"
echo "  🍎💪 macOS ARM64: bin/Release/net9.0/osx-arm64/publish/TimeDisplayer ($(ls -lh bin/Release/net9.0/osx-arm64/publish/TimeDisplayer | awk '{print $5}'))"
echo ""
echo "💡 使用说明:"
echo "  - 在Intel Mac上运行x64版本"
echo "  - 在Apple Silicon Mac上运行ARM64版本"
echo "  - 需要给予执行权限: chmod +x TimeDisplayer"
echo "  - 或者直接双击运行（macOS会自动处理）"
echo "=================================="