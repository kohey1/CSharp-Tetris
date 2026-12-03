# C# 俄罗斯方块（.NET 10 Console 版）

## 运行环境要求
- **.NET 10 SDK (LTS)**
- Visual Studio 2022/2026（勾选 `.NET 桌面开发` 工作负载）或任意支持 `.NET 10` 的命令行环境

## 构建与运行命令
在项目根目录（`D:\Ccode\CSharp\FinalWork`）执行：

```powershell
# 编译整个解决方案
dotnet build Tetris.sln

# 运行主程序
dotnet run --project TetrisApp

# 运行单元测试
dotnet test
```

或使用 Visual Studio 直接打开 `Tetris.sln`，将 `TetrisApp` 设为启动项目后按 `F5` 运行。

## 项目结构
- `TetrisApp/`：主程序（后续按 `Core/` 核心逻辑与 `UI/` 控制台渲染分层）
- `Tetris.Tests/`：MSTest 单元测试项目
