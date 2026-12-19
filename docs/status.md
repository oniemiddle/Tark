# 当前状态

> 核对日期：2026-12-19；分支 `dev`；最新提交 `2f0bfa9 feat: unify work item composer and editor with full field editing`。
> 本文区分“已有用例/领域能力”“已有界面入口”“尚未实现”，避免把后端能力误认为产品可用。

## 1. 一句话结论

Tark 已具备完整的分层骨架、SQLite 持久化、Plane 风格领域模型、首次启动与工作区上下文，
并完成了一个可用的工作区工作台与统一的工作项编辑器；但距离“Plane 单用户本地版”仍缺少
详情页、项目设置、计划管理、保存视图、Pages 等大量 UI 与工作流能力，且目前没有自动化测试。

## 2. 当前可用的端到端功能

| 能力 | 状态 | 说明 |
|------|------|------|
| 首次启动 Setup | ✅ | 创建首个工作区，校验名称长度/重复 slug；取消则退出 |
| 工作区上下文 | ✅ | 记住并恢复上次工作区（`ApplicationSettings.LastWorkspaceId`），关闭前等待保存 |
| 导航壳 | ✅ | Arc 侧栏、面包屑、前进/后退、页面生命周期与最长前缀解析 |
| Home / Projects 概览 | ✅ | 工作区统计（Open/Completed/Overdue）、最近工作项、项目卡片、搜索 |
| 项目 | ✅ 创建 / 浏览 | 新建项目表单校验标识符；自动生成默认状态与 Task 类型；项目名/标识符唯一性校验（用例/UI 层） |
| 工作项列表与看板 | ✅ | 跨项目/项目内列表、按状态分组看板、搜索、筛选（all/open/done/overdue）、草稿筛选 |
| 工作项新建/编辑 | ✅ | 统一 `IssueEditor`：项目、类型、标题、富文本描述、状态、优先级、起止日期、标签、父级、Cycle、Module；支持“创建更多”与草稿发布 |
| 草稿（Drafts） | ✅ | 在 Drafts 视图创建草稿，转换为正式工作项（`PublishDraft`） |
| Cycle / Module | ⚠️ 部分 | 可按项目列出并新建；无编辑/删除/归档 UI，无成员管理与进度视图 |
| 本地化 | ✅ | 中英文资源、默认 zh-CN，支持 en-US/zh-CN/zh-TW |
| 日志与崩溃诊断 | ✅ | Serilog 文件/控制台日志、致命错误窗口、原生回退 |

## 3. 已有用例/领域能力但 UI 未接入（或接入有限）

### 工作项
- 子工作项：已有 `AddSubIssueCommand`、`RemoveSubIssueCommand` 与父级编辑；详情页/子项树未做。
- 标签管理：`AddIssueLabel` / `RemoveIssueLabel` / 标签 CRUD 用例存在；UI 仅在编辑器中多选已有标签，不能创建/管理标签。
- 工作项类型：CRUD 用例存在；UI 只能选择已有类型（项目创建时默认 Task）。
- 阻塞与关联：`AddIssueBlocker`、`AddIssueRelation`、`RemoveIssueRelation`、`RemoveIssueBlocker` 等存在；无 UI。
- 外部链接：`AddIssueLink`、`RemoveIssueLink`、`GetIssueLinks` 存在；无 UI。
- 状态流转快捷操作：`CompleteIssue`、`ReopenIssue`、`MoveIssueState`、`ArchiveIssue`、`UnarchiveIssue`、`DeleteIssue` 存在；UI 目前通过编辑器改状态，无右键/行内快捷操作、无删除/归档入口。
- 估算：`Estimate` / `EstimatePoint` 全套 CRUD 与 `Issue.EstimatePointId` 字段存在；无估算设置 UI，编辑器也未暴露估算点。

### 项目 / 工作区 / 计划
- 项目：`UpdateProject`、`ArchiveProject`、`UnarchiveProject`、`DeleteProject` 存在；UI 只有创建与展示。
- 工作区：`CreateWorkspace`、`UpdateWorkspace`、`DeleteWorkspace` 存在；UI 只有首次 Setup 创建与切换。
- 状态：`CreateState` / `UpdateState` / `DeleteState` 等存在；无设置 UI。
- Cycle：`AddIssueToCycle`、`RemoveIssueFromCycle`、`UpdateCycle`、`DeleteCycle` 存在；Cycle 至多一个的 UI 选择（模型是多对多），无开始/结束迭代等流程。
- Module：`AddIssueToModule`、`RemoveIssueFromModule`、`UpdateModule`、`DeleteModule`、`ModuleLink` CRUD 存在；UI 只选单个 Module，无链接/状态变更/进度 UI。

### 视图与个人空间
- 侧栏已有 `workspace/drafts`、`workspace/your-work`、`workspace/stickies`、项目内 `views`、`pages` 等路径；
  实际由 `WorkspaceBoard` 的路径规则映射：
  - `your-work` / `views` 复用工作项列表/看板（`views` 默认看板布局），不是独立的保存视图或个人工作流；
  - `stickies`、`more`、`pages` 显示占位空状态；
  - 真正可持久化的视图筛选/排序/分组、日历、甘特、时间线均未实现。

## 4. 已知缺口与技术债

1. **没有自动化测试**：`test/` 下 `Tark.Application.Tests`、`Tark.Domain.Tests`、`Tark.Infrastructure.Tests`、`Tark.Tests`
   只有 `bin/obj`，无源码且不在 `Tark.slnx` 中。`Directory.Packages.props` 中测试包版本被注释。
2. **旧文档过时**：
   - `README.md` 仍写“项目管理界面尚未接入用例”，且引用旧路径/文件名（如 `Strings-zh.json`、`src/Tark/ViewModels/SetupViewModel`）。
   - `docs/TODOs.md` 基于更早的目录结构与 TODO；其中 `SetupWindow` 已重做、工作区记忆已实现等。
   - 本目录下的 `architecture.md` / `status.md` / `plane-port.md` 与 `AGENTS.md` 为当前基准。
3. **应用设置未完全接线**：`ApplicationSettings.DataDirectory`、`Theme` 字段存在但未被 Setup 或 UI 使用；
   外观目前固定跟随系统（`ArcAppearance.System`）。TODO 中关于数据目录/主题的项仍待处理（需按当前代码重新核对）。
4. **工作台数据加载方式**：`GetWorkspaceWork` 一次加载工作区下所有未归档工作项与状态，适合本地个人规模；
   数据量增大后需考虑分页/增量刷新。
5. **Cycle/Module 关系为单值 UI**：领域模型支持工作项属于多个 Cycle/Module，但编辑器目前只加载/保存第一个并单选，
   在非 UI 写入多条关系时可能展示不完整。
6. **列表/看板交互较基础**：无拖拽改状态、无键盘快捷键、无批量选择、无虚拟化调优的明确记录。
7. **构建/运行环境**：依赖 .NET 11 与本地可用字体/Arc 包；`artifacts/` 为本地忽略目录，含实验性检查程序与 Plane UI 对比截图，不属于产品代码。

## 5. 质量与验证现状

- 构建：`dotnet build Tark.slnx`（无测试步骤）。
- 手动验证路径：
  1. 空数据库启动 → Setup 创建工作区 → 进入 Home；
  2. 创建项目 → 侧栏出现项目及 Overview/Work items/Cycles/Modules/Views/Pages；
  3. 新建工作项/草稿，编辑描述与属性，验证列表/看板/筛选/搜索；
  4. 重启验证上次工作区恢复；
  5. 查看 `%LOCALAPPDATA%\Tark\logs\` 日志。
- 无 CI 配置记录在仓库中。

## 6. 建议的近期工作顺序

1. **工程基础**：恢复测试项目与 CI 构建；为核心领域不变量与关键用例（CreateIssue、UpdateIssue、Cascade delete）补测试。
2. **项目设置**：状态、标签、类型、估算；项目编辑/归档/删除。
3. **工作项详情**：独立详情页/面板，子工作项树、关联/阻塞/链接、删除与归档、估算点。
4. **计划管理**：Cycle/Module 编辑、状态、工作项多选归属与进度。
5. **保存视图与交互**：筛选/排序/分组持久化、看板拖拽、日历/时间线。
6. **个人空间**：Pages（本地文档）、Stickies、Your Work 聚合。
7. **数据安全**：本地备份/导出/导入。
