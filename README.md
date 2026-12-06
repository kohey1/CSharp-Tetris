# C# 俄罗斯方块（.NET 10 Console 版）

## 1. 运行环境要求
- **目标框架**：`.NET 10 (LTS)`（`net10.0`）
- **实测兼容环境**：`.NET SDK 11.0.100` + `Microsoft.NETCore.App 10.0.15` 运行时
- **推荐 IDE**：Visual Studio 2022/2026（安装 `.NET 桌面开发` 工作负载），或任意支持 `.NET 10` 的终端

## 2. 项目结构
- `Tetris.sln`：Visual Studio 解决方案入口
- `TetrisApp/Core/`：纯游戏逻辑层（零 `System.Console` 依赖）
  - `Board.cs`：12 列 × 16 行棋盘、越界/碰撞检测、消行与 `Clone()`
  - `Piece.cs` & `PieceCatalog.cs`：方块模型、顺时针 90° 旋转、JSON 配置加载与安全回退
  - `IScoringRule.cs`：可扩展计分接口（默认 `100 × k` 与等级加成扩展规则）
  - `GameState.cs`：游戏主状态、重力推进、硬降、等级加速、踢墙与 `Clone()`
  - `HighScoreStorage.cs`：基于 `XmlSerializer` 的最高分本地持久化与异常降级
- `TetrisApp/UI/`：控制台交互与渲染层
  - `ConsoleRenderer.cs`：无闪烁绘制、十六进制分数展示、窗口过小安全保护
  - `InputHandler.cs`：键盘映射、非法键过滤与快速连按防积压
- `TetrisApp/config/shapes.json`：外部方块形状配置文件
- `Tetris.Tests/`：MSTest 单元测试项目（14 项核心与异常测试）

## 3. 构建、运行与发布命令
在项目根目录（`D:\Ccode\CSharp\FinalWork`）执行：

```powershell
# 1. 编译解决方案
dotnet build Tetris.sln

# 2. 运行游戏（启动时可按 1/2 选择计分规则）
dotnet run --project TetrisApp

# 3. 直接以扩展计分规则启动
dotnet run --project TetrisApp -- --bonus

# 4. 运行核心单元测试（14 项 MSTest）
dotnet test Tetris.sln

# 5. 运行单帧核心逻辑性能基准（用于量化统计）
dotnet run --project TetrisApp -- --bench

# 6. 生成 Release 发布产物
dotnet publish TetrisApp/TetrisApp.csproj -c Release -o ./publish
```

使用 Visual Studio 时，直接打开 `Tetris.sln`，将 `TetrisApp` 设为启动项目后按 `F5` 即可运行。

## 4. 操作说明与显示规则
- **游戏区域**：固定 **12 列 × 16 行**
- **按键控制**：
  - `← / →` 或 `A / D`：左右移动
  - `↑` 或 `W`：顺时针旋转（支持贴墙自动微调）
  - `↓` 或 `S`：软降
  - `Space`：硬降（直接落底）
  - `P`：暂停 / 继续
  - `R`：游戏结束后重新开始
  - `Q` / `Esc`：退出游戏
- **计分与显示**：
  - 默认计分规则：一次消除 $k$ 行得 `100 × k` 分
  - 当前分数与历史最高分均以**十六进制**（`0x...`）显示
  - 历史最高分保存至运行目录下的 `highscore.xml`

## 5. 可扩展架构说明
1. **新增方块形状（无需改核心代码）**：直接编辑输出目录或 `TetrisApp/config/shapes.json`，在 `"shapes"` 数组中添加二维 `0/1` 矩阵即可。
2. **新增计分规则（无需改 `GameState`）**：新建实现 `IScoringRule` 接口的类，在启动时传入 `GameState` 即可生效。

## 6. 异常处理与健壮性验证
程序针对以下极端场景均做了防崩溃、防假死保护：
- **存档异常**：删除 `highscore.xml`、向其中写入乱码、将其设为只读或在游戏运行时用其他程序独占打开，底部会给出友好提示且不闪退。
- **配置异常**：删除或写坏 `config/shapes.json`，自动安全回退到内置 7 种经典方块。
- **窗口缩放**：运行中将控制台拖窄至小于 `54 × 22`，程序暂停棋盘绘制并提示拉大窗口，拉大后自动恢复。
- **极端输入**：长按、快速连按或同时按多键时自动清理多余缓冲，忽略 `Ctrl/Alt` 组合键与未绑定按键。
