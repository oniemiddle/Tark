# 当前状态

> 2026-12-20 更新，包含 M1 工作项详情与 M0 基础测试。项目设置、估算方案管理和计划管理仍属于后续阶段。

## 1. 一句话结论

Tark 已支持在本地创建工作区、项目和工作项，编辑工作项详情、管理关联，并在列表与看板切换状态。

## 2. 当前可用的端到端功能

| 能力 | 状态 | 说明 |
|------|------|------|
| 首次启动 Setup | ✅ | 创建首个工作区，校验名称长度/重复 slug；取消则退出 |
| 工作区上下文 | ✅ | 记住并恢复上次工作区（`ApplicationSettings.LastWorkspaceId`），关闭前等待保存 |
| 导航壳 | ✅ | Arc 侧栏、面包屑、前进/后退、页面生命周期与最长前缀解析 |
| Home / Projects 概览 | ✅ | 工作区统计（Open/Completed/Overdue）、最近工作项、项目卡片、搜索 |
| 项目 | ✅ 创建 / 浏览 | 新建项目表单校验标识符；自动生成默认状态与 Task 类型；项目名/标识符唯一性校验（用例/UI 层） |
| 工作项列表与看板 | ✅ | 跨项目/项目内列表、按状态分组看板、搜索、筛选（all/open/done/overdue/archived）、草稿筛选 |
| 工作项新建/编辑 | ✅ | 统一 `IssueEditor`：项目、类型、标题、富文本描述、状态、优先级、起止日期、标签、父级、迭代及模块多选、估算点。支持“创建更多”与草稿发布 |
| 工作项详情 | ✅ | 新建和编辑时均可从描述下方进入子工作项、依赖、关联和链接。支持从已有工作项选择、新建或解除直属子项、查看多级子项，维护双向阻塞关系和外部链接。变更随主表单提交，取消时丢弃 |
| 快捷操作 | ✅ | 右键列表行或看板卡片，在浮层菜单中可执行完成、重新打开、改状态、归档、恢复与确认删除。删除保留子工作项 |
| 草稿（Drafts） | ✅ | 在 Drafts 视图创建草稿，转换为正式工作项（`PublishDraft`） |
| Cycle / Module | ⚠️ 部分 | 可按项目列出并新建；无编辑/删除/归档 UI，无成员管理与进度视图 |
| 本地化 | ✅ | 中英文资源、默认 zh-CN，支持 en-US/zh-CN/zh-TW |
| 日志与崩溃诊断 | ✅ | Serilog 文件/控制台日志、致命错误窗口、原生回退 |

## 3. 已有用例/领域能力但 UI 未接入（或接入有限）

### 工作项
- 子工作项树展示当前项目中未归档的正式工作项。草稿发布后可添加子工作项。从已有任务选择时只列出无父项的工作项，排除当前项和它的上级。已有子树会跟随移动。
- 链接支持网页地址和本地文件引用。“关联页面”选择本地 Markdown 文档。点击本地引用会打开所在文件夹。文件不会被复制，移动或删除源文件后需要重新关联。内置 Pages 仍属 M5。
- 标签管理：`AddIssueLabel` / `RemoveIssueLabel` / 标签 CRUD 用例存在；UI 仅在编辑器中多选已有标签，不能创建/管理标签。
- 工作项类型：CRUD 用例存在；UI 只能选择已有类型（项目创建时默认 Task）。
- 估算点：编辑器可选择或清除当前项目已有的估算点。估算方案和点数的设置界面留给 M2。

### 项目 / 工作区 / 计划
- 项目：`UpdateProject`、`ArchiveProject`、`UnarchiveProject`、`DeleteProject` 存在；UI 只有创建与展示。
- 工作区：`CreateWorkspace`、`UpdateWorkspace`、`DeleteWorkspace` 存在；UI 只有首次 Setup 创建与切换。
- 状态：`CreateState` / `UpdateState` / `DeleteState` 等存在；无设置 UI。
- Cycle：`AddIssueToCycle`、`RemoveIssueFromCycle`、`UpdateCycle`、`DeleteCycle` 存在；支持多选，无开始/结束迭代等流程。
- Module：`AddIssueToModule`、`RemoveIssueFromModule`、`UpdateModule`、`DeleteModule`、`ModuleLink` CRUD 存在；支持多选，无链接/状态变更/进度 UI。

### 视图与个人空间
- 侧栏已有 `workspace/drafts`、`workspace/your-work`、`workspace/stickies`、项目内 `views`、`pages` 等路径；
  实际由 `WorkspaceBoard` 的路径规则映射：
  - `your-work` / `views` 复用工作项列表/看板（`views` 默认看板布局），不是独立的保存视图或个人工作流；
  - `stickies`、`more`、`pages` 显示占位空状态；
  - 真正可持久化的视图筛选/排序/分组、日历、甘特、时间线均未实现。

## 4. 已知缺口与技术债

1. **测试覆盖**：`test/Tark.Tests` 已接入解决方案，覆盖部分领域规则、工作项用例、SQLite 迁移和无头界面测试。尚无 CI。
2. **旧文档过时**：
   - `README.md` 仍写“项目管理界面尚未接入用例”，且引用旧路径/文件名（如 `Strings-zh.json`、`src/Tark/ViewModels/SetupViewModel`）。
   - `docs/TODOs.md` 基于更早的目录结构与 TODO；其中 `SetupWindow` 已重做、工作区记忆已实现等。
   - 本目录下的 `architecture.md` / `status.md` / `plane-port.md` 与 `AGENTS.md` 为当前基准。
3. **应用设置未完全接线**：`ApplicationSettings.DataDirectory`、`Theme` 字段存在但未被 Setup 或 UI 使用；
   外观目前固定跟随系统（`ArcAppearance.System`）。TODO 中关于数据目录/主题的项仍待处理（需按当前代码重新核对）。
4. **工作台数据加载方式**：`GetWorkspaceWork` 一次加载工作区中未归档项目的工作项与状态（包含已归档工作项），适合本地个人规模；
   数据量增大后需考虑分页/增量刷新。
5. **列表/看板交互**：缺少拖拽和批量选择。
6. **构建/运行环境**：依赖 .NET 11 与本地可用字体/Arc 包；`artifacts/` 为本地忽略目录，含实验性检查程序与 Plane UI 对比截图，不属于产品代码。

## 5. 质量与验证现状

- 发布版验证：`dotnet build Tark.slnx -c Release` 和 `dotnet test Tark.slnx -c Release --no-build`。测试为每个用例创建独立临时数据库。
- 工作项行获得焦点时，`F2` 编辑，`Ctrl+Enter` 完成或重新打开，`Delete` 显示确认，`Esc` 收起操作。编辑器内 `Ctrl+Enter` 保存。
- 手动验证路径：
  1. 空数据库启动 → Setup 创建工作区 → 进入 Home；
  2. 创建项目 → 侧栏出现项目及 Overview/Work items/Cycles/Modules/Views/Pages；
  3. 新建工作项/草稿，编辑描述与属性，验证列表/看板/筛选/搜索；
  4. 右键新建窗口空白处，从二级菜单选择已有工作项或直接新建子项。选择多个迭代和模块，添加依赖、关联、网页链接和本地文件。分别取消、保存后重开，核对内容；
     在列表行和看板卡片上右键，检查菜单浮层未改变行高，切换状态后验证筛选和统计；
  5. 让两个工作项互相阻塞，确认保存被拒绝，之前的内容保持不变；
  6. 在看板归档工作项，从“已归档”恢复，验证搜索和状态筛选；
  7. 重启验证上次工作区恢复；
  8. 查看 `%LOCALAPPDATA%\Tark\logs\` 日志。
- 无 CI 配置记录在仓库中。

## 6. 建议的近期工作顺序

1. **工程基础**：配置 CI，扩展跨项目校验和批量操作测试。
2. **项目设置**：状态、标签、类型、估算；项目编辑/归档/删除。
3. **工作项详情**：完善深层子工作项导航。
4. **计划管理**：Cycle/Module 编辑、状态、批量调整归属与进度。
5. **保存视图与交互**：筛选/排序/分组持久化、看板拖拽、日历/时间线。
6. **个人空间**：Pages（本地文档）、Stickies、Your Work 聚合。
7. **数据安全**：本地备份/导出/导入。
