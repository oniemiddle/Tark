# Plane 单用户本地版移植说明

> 目标：把 [makeplane/plane](https://github.com/makeplane/plane) 的核心产品体验带到 Tark，
> 但形态是**单用户、本地桌面、离线 SQLite**，而不是复刻 Plane 的 Web 技术栈或团队协作功能。

## 1. 范围边界

### 1.1 要做

- 个人项目与工作项管理：项目、工作项（Issue）、子工作项、状态、优先级、标签、日期、估算。
- 计划：Cycle（迭代/时间盒）、Module（分组/里程碑）。
- 规划视图：列表、看板、筛选/排序/分组，后续考虑日历、时间线。
- 个人知识空间：Pages、Stickies（作为本地个人内容）。
- 本地优先体验：无需登录、无需网络、单机 SQLite、可备份/导出。

### 1.2 明确不做（除非需求变更）

- 用户、成员、邀请、角色与权限、Workspace/Project 成员管理。
- 团队协作：评论、动态/Activity、@提及、通知、邮件、实时同步、协同编辑。
- 云端与平台服务：Web API 服务、认证、API Token、Webhooks、OAuth、SSO、工作区切换（云端）。
- 第三方集成：GitHub/Slack/Figma/Jira 导入同步、Intake 外部渠道、分析报表服务。
- 多端同步（Web/Mobile/Space 客户端）；桌面端保持单一本地数据源。

用户名/头像等字段不落到领域模型；若未来需要“当前用户”概念，只作为本地显示偏好，不引入多用户关系表。

## 2. Plane 概念 → Tark 映射

| Plane 概念 | Tark 现状 | 备注 |
|-----------|-----------|------|
| Workspace | `Workspace` + `ApplicationSettings.LastWorkspaceId` | 单机可多个工作区，无成员 |
| Project | `Project`（Identifier、Emoji、Cover、Timezone、DefaultState、Estimate、ArchivedAt 等） | 创建时自动生成默认状态与 Task 类型 |
| Issue / Work item | `Issue`（SequenceId、ParentId、State、Type、Priority、Dates、Description、Point、EstimatePoint、Draft、Archived） | 核心实体；Assignee 等团队成员字段不需要 |
| Sub-issue | `Issue.ParentId` 自引用 + 子工作项用例 | 新建和编辑支持多级展示、选择已有项、新建与解除直属子项 |
| State | `State`（Name、Slug、Color、Sequence、Group、IsTriage、IsDefault） | 分组：Backlog/Unstarted/Started/Completed/Cancelled/Triage |
| Issue Type | `IssueType`（ProjectId、Name、IsActive、LogoPropsJson） | 已有 CRUD，UI 只读选择 |
| Label | `Label`（WorkspaceId、可选 ProjectId、ParentId、Color、SortOrder） | 已有 CRUD，UI 仅选择 |
| Cycle | `Cycle`（StartDate/EndDate、SortOrder）+ `CycleIssue` | 多对多关联，编辑器可多选 |
| Module | `Module`（StartDate/TargetDate、Status、SortOrder）+ `ModuleIssue` + `ModuleLink` | 已有 CRUD，编辑器可多选 |
| Estimate | `Estimate`（Type: Points/Categories/Time）+ `EstimatePoint` | 编辑器可选已有估算点，设置页待做 |
| Issue Relation / Blocking | `IssueRelation`（Duplicate/RelatesTo/BlockedBy/StartBefore/FinishBefore/ImplementedBy）与 `IssueBlocker` | 详情面板可添加、移除，阻塞关系有环路校验 |
| Issue Link | `IssueLink`（Title、Url） | 支持网页链接和本地文件引用（包括 Markdown 页面） |
| Module Link | `ModuleLink`（Title、Url） | 已有用例，未接入 UI |
| Views（Spreadsheet/Kanban/Calendar/Gantt） | 仅临时列表/看板展示与客户端筛选 | 尚无“保存视图”领域模型 |
| Pages | 侧栏占位 | 尚未建模 |
| Stickies | 侧栏占位 | 尚未建模 |
| Your Work | 路由存在，复用工作区工作项 | 单用户下可作为个人待办聚合 |
| Intake / Triage | 领域有 `StateGroup.Triage`、`State.IsTriage` | 无 Intake 工作流/收件箱 |
| Drafts | `Issue.IsDraft` + Drafts 视图 + 发布 | Plane 中对应 Draft Issue |
| Comments / Activity / Notifications | 无 | 范围外 |
| Members / Roles / Teams | 无 | 范围外 |
| Web/API/Worker/Space | 无 | 范围外；仅本地桌面端 |

## 3. 技术策略

- **沿用 Plane 的领域语言与数据关系，不照搬其数据库表**：保持 Tark 的聚合、软删除、
  UUIDv7 与领域方法；不引入 `workspace_member`、`issue_assignee`、`comment` 等协作表。
- **桌面端技术栈固定**：.NET 11、C# 15、Avalonia 12 + TKCode.Arc、EF Core 11 + SQLite、
  Mediator、Mapperly、CommunityToolkit.Mvvm、Irihi.Lingua。
- **分层纪律**：新功能按 Domain → Application 用例 → Infrastructure → UI 顺序落地；
  UI 不直接访问 EF Core。
- **本地数据可迁移**：模型变化通过 EF Core 迁移；后续提供备份/导出（JSON/SQLite 文件）能力。
- **UI 参考 Plane 的信息架构与交互（侧栏、项目概览、工作项列表/看板、编辑器浮层、属性面板），
  视觉使用 Arc 设计令牌与控件**；`artifacts/plane-*.png` 为本地 UI 探索截图（git 忽略）。

## 4. 里程碑路线图

> 顺序按“先补齐核心对象与设置，再扩展视图与个人空间”组织，可按需要调整。

### M0：工程基线
- 恢复测试项目与基础测试（领域不变量、关键用例、仓储/迁移）。
- 修正旧文档与过时 TODO；建立 CI（构建 + 测试）。
- 核对并接入应用设置（数据目录、主题等）。

### M1：工作项体验完善
- 工作项详情页/侧边面板：描述、属性、子工作项树、关联/阻塞、外部链接、估算点。
- 列表行内操作：完成/重开、改状态、归档/删除、快捷编辑。
- 编辑器扩展：多 Cycle/Module 支持、估算选择、校验一致的错误提示。
- 状态流转与快捷键。

### M2：项目设置与工作流
- 项目设置页：基本资料、标识符、时区、归档/删除。
- 状态管理：自定义状态、分组、顺序、颜色、默认状态。
- 标签管理：工作区/项目标签、颜色与层级。
- 工作项类型管理：启用/停用、自定义类型。
- 估算方案与估算点管理。
- 工作区管理：重命名、删除、切换。

### M3：计划（Cycles / Modules）
- Cycle 完整生命周期：创建、编辑、删除、开始/完成、工作项批量加入/移出、进度与燃尽基础统计。
- Module 完整生命周期：创建、编辑、状态流转（Backlog/Planned/InProgress/Paused/Completed/Cancelled）、
  工作项归属、模块链接、进度。
- 计划视图与项目概览中的计划卡片。

### M4：视图与规划
- 视图模型：保存筛选/排序/分组/布局；Spreadsheet、Board 基础，后续 Calendar、Timeline/Gantt。
- 看板拖拽改状态与排序（`SortOrder` 维护）。
- 全局搜索与命令面板（可选）。

### M5：个人空间
- Pages：本地富文本/Markdown 文档，与项目关联（需新增领域实体与迁移）。
- Stickies：本地便签（需新增领域实体）。
- Your Work：跨项目个人工作项聚合（基于当前工作区/截止日期/状态）。
- Drafts 完善。

### M6：数据与打磨
- 本地备份、导出/导入（工作区/项目级）。
- 附件本地存储（若纳入个人使用范围）。
- 性能优化（增量加载、虚拟化）、无障碍与键盘导航、国际化补全。

## 5. 每个功能落地时的检查清单

- [ ] 领域模型是否需要新增/修改？不变量写在哪？
- [ ] Application 用例是否单一职责？DTO 与 Mapper 是否更新？
- [ ] EF Core 配置与迁移是否更新？软删除/查询过滤器是否兼容？
- [ ] UI 是否只通过 `IUseCaseDispatcher` 调用用例？
- [ ] 是否有加载态、错误态、空状态与并发取消保护？
- [ ] 新增文案是否同时写入 `Strings.json` 与 `Strings.zh.json`？
- [ ] 是否保持单用户本地范围，没有引入协作/账号/云端概念？
- [ ] 是否补充了测试或手动验证步骤？
