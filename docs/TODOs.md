# TODOs

> 汇总自代码中的 `TODO` 注释。搜索时间：2026-12-13；范围：仓库全部源码与文档（排除 `bin/`、`obj/`、`.git/` 及 EF Core 生成的迁移文件）。共 **6 处**。

## 概览

| # | 模块 | 位置 | 摘要 | 建议优先级 |
|---|------|------|------|-----------|
| 1 | 持久化 | `src/Tark.Infrastructure/DependencyInjection.cs:25` | `db.sqlite` 按工作目录解析，位置不稳定 | 高 |
| 2 | 初始化流程 | `src/Tark.Application/UseCases/Setup/CompleteSetup.cs:46` | 未持久化 `DataDirectory` / `Theme` 等设置 | 中 |
| 3 | 初始化流程 | `src/Tark/ViewModels/SetupViewModel.cs:16` | 未校验 `FirstWorkspace`，未纳入 Lead 等字段 | 中 |
| 4 | 初始化流程 | `src/Tark/Views/SetupWindow.axaml:32` | "Pick a lead" 步骤为硬编码演示数据 | 中 |
| 5 | 初始化流程 | `src/Tark/SetupWindowService.cs:13` | 服务只能使用一次，无法重新执行 Setup | 低 |
| 6 | 导航 / 工作区 | `src/Tark/ViewModels/MainViewModel.cs:61` | 启动时打开第一个 Workspace，而非上一个 | 低 |

> 优先级为按影响面给出的建议，非代码中原有标注。

---

## 1. SQLite 数据库路径不稳定

- **位置**：`src/Tark.Infrastructure/DependencyInjection.cs:25`
- **原文**：
  > `db.sqlite` 目前按进程工作目录解析，位置不稳定；应改为固定路径（如 `%LOCALAPPDATA%\Tark\db.sqlite`），并接入 `ApplicationSettings.DataDirectory`。
- **现状**：连接串来自配置 `DefaultConnection`，相对路径会随启动目录变化。
- **建议**：在注册 `AppDbContext` 前解析固定数据目录（`%LOCALAPPDATA%\Tark\`），或读取 `ApplicationSettings.DataDirectory`；不同启动方式下保持一致。

## 2. Setup 完成时未持久化应用设置

- **位置**：`src/Tark.Application/UseCases/Setup/CompleteSetup.cs:46`
- **原文**：
  > 同时持久化 Setup 里的 `DataDirectory` / `Theme` 等设置。
- **现状**：`CompleteSetupHandler` 只创建首个 Workspace 并置 `IsSetupCompleted = true`，`ApplicationSettings` 的 `DataDirectory`、`Theme` 保持默认值。
- **建议**：扩展 `SetupDto` 承载设置字段，在同一个 `SaveChangesAsync` 中写入 `settings.DataDirectory`、`settings.Theme` 等。

## 3. Setup 视图模型缺少校验与字段

- **位置**：`src/Tark/ViewModels/SetupViewModel.cs:16`
- **原文**：
  > 校验 `FirstWorkspace` 非空，并把向导第二步的 Lead 等字段纳入 `SetupDto`。
- **现状**：`Completed()` 直接以 `FirstWorkspace` 构造 `SetupDto`；空值要到 Handler 才抛异常，且 Lead 未被采集。
- **建议**：在 `Completed()`（或命令的 `CanExecute`）中校验非空并给出 UI 反馈；把 Lead 等字段加入 `SetupDto` 与后续用例。

## 4. "Pick a lead" 步骤为硬编码

- **位置**：`src/Tark/Views/SetupWindow.axaml:32`
- **原文**：
  > "Pick a lead" 步骤是硬编码演示数据，未绑定 `SetupViewModel`，也未持久化。
- **现状**：`Combobox` 内是三个固定的 `SelectItem`（Priya Raman / Tomás Ortega / June Whitfield），`SelectedIndex="0"`。
- **建议**：由 `SetupViewModel` 提供选项集合与选中项绑定，并随 `SetupDto` 一起提交、持久化。

## 5. `SetupWindowService` 只能使用一次

- **位置**：`src/Tark/SetupWindowService.cs:13`
- **原文**：
  > 该服务目前只能使用一次（窗口和 TCS 在构造时创建）；如需重新执行 Setup，应在每次 `ShowAsync` 时新建窗口和 TCS，并以主窗口为 owner 使用 `ShowDialog`。
- **现状**：`SetupWindow` 与 `TaskCompletionSource` 在构造函数中创建，无法再次 `ShowAsync`。
- **建议**：把窗口 / TCS / 取消注册的创建移入 `ShowAsync`；需要重跑 Setup 时改用 `ShowDialog(owner)` 并每次新建实例。

## 6. 启动时打开第一个而非上一个 Workspace

- **位置**：`src/Tark/ViewModels/MainViewModel.cs:61`
- **原文**：
  > 暂时先打开第一个 Workspace 用作测试，这里其实是打开上一个 Workspace。
- **现状**：`GetCurrentWorkspaceAsync()` 返回 `workspaces.FirstOrDefault()`。
- **建议**：在 `ApplicationSettings`（或 Workspace 上的最近访问字段）中记录上次打开的 Workspace Id，启动时按 Id 查找并回退到第一个。

---

## 附：README 中记录的未完成能力

以下不是代码中的 `TODO` 注释，但 `README.md` 明确说明尚未完成，一并列出便于规划：

- 项目、任务、风险和问题管理界面尚未接入 Application 用例（`README.md:3`、`README.md:132`）。
- 侧边栏中的收件箱与项目条目目前是占位内容（`README.md:132`）。

## 附：非 TODO 的搜索命中

- `src/Tark.Application/UseCases/Projects/CreateProject.cs:55` 中的 `"Todo"` 是默认状态（State）名称，不是待办标记，已排除。

## 变更记录

- 2026-12-13：已解决 `SetupCoordinator` 从根容器解析的问题，改为按 Setup 流程创建 scope。
