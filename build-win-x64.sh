#!/bin/bash

# TimeDisplayer Windows x64 编译脚本
# 快速编译 Windows 64位版本

set -e  # 遇到错误时退出

echo "🪟 开始编译 TimeDisplayer Windows x64 版本..."
echo "=================================="

# 获取项目根目录
PROJECT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$PROJECT_ROOT/TimeDisplayer"

# 清理之前的发布文件
echo "🧹 清理之前的发布文件..."
rm -rf bin/Release/net9.0/win-x64/publish

# 编译 Windows x64 版本
echo "🔄 正在编译 Windows x64 版本..."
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
    echo ""
    echo "✅ Windows x64 版本编译成功！"
    echo "📁 输出路径: bin/Release/net9.0/win-x64/publish/TimeDisplayer.exe"
    echo "📦 文件大小: $(ls -lh bin/Release/net9.0/win-x64/publish/TimeDisplayer.exe | awk '{print $5}')"
    echo ""
    echo "💡 提示:"
    echo "  - 这是单文件可执行程序，包含了所有依赖项"
    echo "  - 双击运行不会弹出控制台窗口"
    echo "  - 可以直接复制到其他 Windows 64位系统运行"
else
    echo "❌ Windows x64 版本编译失败！"
    exit 1
fi
echo "=================================="