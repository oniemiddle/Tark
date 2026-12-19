# Tark 架构说明

> 适用范围：当前 `dev` 分支（2026-12-19）。描述实际代码结构，而非理想设计。
> 配套文档：[AGENTS.md](../AGENTS.md)、[status.md](status.md)、[plane-port.md](plane-port.md)。

## 1. 总览

Tark 是一个本地优先的单用户项目管理桌面应用。整体采用 Clean Architecture 分层：

```text
Tark.Desktop (入口/WinExe)
   └─ Tark (Avalonia UI、启动、导航、本地化、日志)
        ├─ Tark.SourceGenerators (Analyzer：页面 keyed 注册)
        ├─ Tark.Infrastructure (EF Core + SQLite)
        │    └─ Tark.Application (用例、DTO、抽象、映射)
        │         └─ Tark.Domain (实体、不变量、枚举)
        └─ Tark.Application
```

- 运行时只有一个桌面进程，无服务端、无账号体系。
- 数据保存在本地 SQLite 文件；默认 `%LOCALAPPDATA%\Tark\db.sqlite`。
- 启动流程：`App` → `DesktopLifetime` → 构建 Host → 数据库迁移 → Setup 判定 → `MainViewModel` → `MainWindow`。

## 2. 分层职责

### 2.1 Tark.Domain

- 基础类型：`Entity`（`Guid.CreateVersion7()` 主键、`CreatedAt/UpdatedAt/DeletedAt`）、
  `ApplicationSettings`（单例行：`IsSetupCompleted`、`LastWorkspaceId`、`DataDirectory`、`Theme`）。
- 命名空间按业务分组：
  - `Entities.Workspaces`：`Workspace`
  - `Entities.Projects`：`Project`
  - `Entities.WorkItems`：`Issue`、`IssueLabel`、`IssueBlocker`、`IssueRelation`、`IssueLink`、`IssueSequence`
  - `Entities.Workflow`：`State`、`IssueType`、`Label`、`Estimate`、`EstimatePoint`
  - `Entities.Planning`：`Cycle`、`Module`、`CycleIssue`、`ModuleIssue`、`ModuleLink`
- 枚举：`IssuePriority`、`StateGroup`（Backlog/Unstarted/Started/Completed/Cancelled/Triage）、
  `IssueRelationType`、`EstimateType`、`ModuleStatus`。
- 领域规则集中在实体方法中，例如：
  - 名称/标识规范化与非空校验；
  - `Issue.SetDates`、`Cycle.SetDates`、`Module.SetDates` 的起止顺序校验；
  - `Issue.ChangeState` 依据状态分组维护 `CompletedAt`；
  - `Issue.SetParent` 禁止自身为父级；`IssueRelation`/`IssueBlocker` 禁止自关联。
- 无用户、成员、角色、评论、通知等协作字段。

### 2.2 Tark.Application

- **DTO**：`DTOs/*Dtos.cs`，`record` 类型，供用例与 UI 使用。
- **Repository 抽象**：`Interfaces/Repositories/*.cs`
  - 泛型 `IRepository<TEntity>`（CRUD/查询基础方法）
  - 专用仓储：`IWorkspaceRepository`、`IProjectRepository`、`IStateRepository`、`IIssueRepository`、
    `IIssueTypeRepository`、`ILabelRepository`、`IEstimateRepository`、`IEstimatePointRepository`、
    `ICycleRepository`、`IModuleRepository`、`IApplicationSettingsRepository`。
- **读查询抽象**：`Interfaces/Queries/ReadQueries.cs`
  - `IWorkspaceQueries`、`IProjectQueries`、`IIssueQueries`。
- **工作单元**：`IUnitOfWork` 提供 `SaveChangesAsync` 与显式事务 `BeginTransactionAsync`。
- **用例调度**：`IUseCaseDispatcher.SendAsync<T>(IRequest<T>)` 每次调用创建并释放独立异步 DI scope。
- **用例**：`UseCases/<Entity>/<Action>.cs`，每文件包含 `sealed record` Request 与 Handler。
  - `Issues`：创建/更新/读取/分页/列表/选项、完成/重开、移动状态、归档/取消归档、删除（级联）、
    子工作项、标签、阻塞、关联、链接，以及聚合读 `GetWorkspaceWork`。
  - `Workspaces`、`Projects`、`States`、`IssueTypes`、`Labels`、`Estimates`、`EstimatePoints`、
    `Cycles`、`Modules`、`Setup`。
  - 新近能力：`GetIssueCycles`、`GetIssueModules` 查询工作项所属计划；`UpdateIssueCommand`
    支持 `LabelIds`、`CycleId`、`ModuleId` 并校验父级不能指向自身后代。
- **应用服务**：`Services/Issues/`
  - `IssueWorkflowService`：解析/应用状态并同步 `CompletedAt`；
  - `IssueSequenceAllocator` + `IssueSequenceLock`：按项目分配 `SequenceId` 并写入 `IssueSequence`；
  - `IssueReferenceValidator`：校验父级、类型、估算点属于同一项目。
- **级联删除**：`IssueCascadeDeleter`（解除子项父级、移除关联行、软删除工作项）；
  `IProjectCascadeDeleter`（在 Handler 的事务中批量软删除项目数据）。
- **映射**：`Mappings/*Mapper.cs` 使用 Mapperly 编译期生成，注册为 Singleton。

### 2.3 Tark.Infrastructure

- `Data/AppDbContext.cs`
  - 所有 `DbSet` 与 Fluent 配置（`Data/Configurations/**`）。
  - `SaveChanges` 覆写：新增实体写 `CreatedAt/UpdatedAt`，修改写 `UpdatedAt`，删除转为软删除；
    时间来自注入的 `TimeProvider`。
  - 为所有 `Entity` 派生类型自动添加 `DeletedAt == null` 全局查询过滤器。
- `Data/ApplicationPaths.cs`：默认数据目录 `%LOCALAPPDATA%\Tark`、数据库文件 `db.sqlite`、
  日志目录 `logs`；`Resolve` 优先使用配置的连接字符串。
- `Data/DatabaseInitializer.cs`：默认位置时创建目录，执行 `MigrateAsync`。
- `Data/AppDbContextFactory.cs`：仅 Debug 构建包含，供 `dotnet ef` 设计时使用。
- `Migrations/`：`InitialCreate`、`AddLastWorkspaceId` 及模型快照。
- Repository 实现：泛型 `Repository<TEntity>` 与按模块拆分的专用实现。
- `Queries/ReadQueries.cs`：无跟踪投影读查询。
  - `WorkspaceQueries` / `ProjectQueries`：排序列表与按 Id 查找。
  - `IssueQueries`：`GetWorkspaceWorkAsync` 一次性返回工作区下未归档项目的未归档工作项与状态；
    `Filter` 支持项目、归档、父级、Cycle、Module 条件；分页 `PageAsync` 限制 1..500 条。
- `UnitOfWork`：包装 `AppDbContext` 保存与事务。

### 2.4 Tark（UI 层）

#### 启动与生命周期

- `App.axaml.cs`：`OnFrameworkInitializationCompleted` 为经典桌面生命周期创建 `DesktopLifetime`。
- `Bootstrap/ApplicationBootstrapper.cs`：以 `AppContext.BaseDirectory` 为内容根目录构建 Host，
  开启作用域/构建验证，依次注册日志、Mediator、Application、Infrastructure、UI 依赖。
- `Bootstrap/ApplicationStartup.cs`：创建 scope 并迁移数据库 → `SetupCoordinator`（首次运行显示
  `SetupWindow`，取消则退出）→ `MainViewModel.InitializeAsync`。
- `Bootstrap/DesktopLifetime.cs`：Setup 完成前使用显式关闭模式；创建并显示 `MainWindow`；
  关闭前等待 `WorkspaceContext.PendingSave` 完成（系统关机不阻塞）。
- `Features/Setup/`：单步工作区创建表单（`ObservableValidator` + Arc `MultiStepForm`），
  重复 slug 由用例异常反馈到字段错误。

#### 依赖注入

`src/Tark/DependencyInjection.cs`：

- 调用源生成的 `services.AddPages()`，把每个 `IPageFor<TViewModel>` 页面注册为以 `PageKey` 为 key 的
  transient `ViewModelBase`，并校验 key 非空且唯一。
- 单例：`IUseCaseDispatcher`、`WorkspaceContext`、`WorkspaceBoard`、`PageResolver`、`PageHost`。
- 瞬时：`ISetupPrompt`（`SetupWindowService`）、`SetupCoordinator`、`MainViewModel`、`MainWindow`。

#### 导航壳

- `Navigation/NavigationPath`：将路径按 `/` 规范化为分段。
- `Navigation/PageResolver`：按完整路径从长到短匹配 keyed 页面（最长前缀）。
- `Navigation/PageHost`：导航宿主单例，保存当前页、当前路径、前进/后退历史；
  通过 `Activate(CancellationToken)` / `Deactivate()` 管理页面生命周期；同一路径复用当前页；
  路径变化后更新 `Segments`、`SidebarKey`、`SidebarTrail`、`BreadcrumbItems` 等派生属性。
- `Navigation/SidebarIndex`：监听侧栏集合变化，维护可选中项索引与面包屑路径。
- `Navigation/ViewLocator`：基于 `StaticViewLocator` 与 `IViewFor<T>` 映射 ViewModel → View。
- `Shell/MainViewModel`：初始化侧栏分区（Home、Drafts、Your Work、Stickies、Workspace 分组、动态 Projects 列表）；
  监听工作区切换并重新加载项目；项目创建后加入侧栏并导航到项目概览。
- `Shell/MainView.axaml`：Arc `Sidebar` + 顶部导航条（返回/前进/面包屑/刷新）+ 内容页；
  以浮层方式承载全局的 `WorkEditor` 与 `IssueEditor`（DataContext 均为 `WorkspaceBoard`）。

#### 工作区工作台（Features/Work）

- `WorkspaceBoard` 是跨页面共享的单例状态，负责当前路径对应的视图模式与数据：
  - 路径驱动的展示：`home`、`workspace/projects`、项目下的 `overview/work-items/drafts/cycles/modules/views/pages`、
    `workspace/your-work`、`workspace/drafts`、`workspace/stickies`、`workspace/more` 等。
  - `WorkSurface.axaml`：标题区、统计卡片、搜索、布局切换（列表/看板）、筛选，以及项目列表/
    工作项列表/看板/计划列表/空状态等区域。
  - `WorkspaceBoard.Editor.cs`：`WorkEditor` 弹窗逻辑，用于新建项目、Cycle、Module；
    以及 Issue 的新建/编辑保存流程与校验。
  - `WorkspaceBoard.Composer.cs`：`IssueEditor` 的选项加载（类型、标签、Cycle、Module、父级候选）
    与状态重置、加载竞态保护。
  - `WorkspaceBoard.Planning.cs`：Cycle / Module 列表加载。
  - `WorkRows.cs`：列表行、项目卡片、状态分组与筛选匹配的展示模型。
- `IssueEditor.axaml(.cs)`：统一的工作项编辑器（新建与编辑已有工作项）：
  - 项目/类型选择、标题、Arc 富文本描述（`IssueDescriptionEditor` 封装 `RichTextEditor`）、
    状态、优先级、开始/结束日期、标签多选、父级、Cycle、Module；
  - 支持紧凑/展开两套布局切换、创建更多、保存。
  - `IssueDescription` 在未修改描述时保留原 `DescriptionJson`；一旦编辑则以新的 HTML/纯文本为准并清空旧 JSON。
- `WorkEditor.axaml`：项目/Cycle/Module 的通用表单弹窗。
- `ProjectGrid.axaml`、`WorkItems.axaml`：工作台子视图（项目卡片网格、工作项列表/看板）。

#### Shell 页面

目前只实现了两个页面：

- `Features/Home/HomePage.axaml`：Home 页，绑定 `HomePageViewModel`，内嵌 `WorkSurface`。
- `Shell/WorkspacePage.axaml`：Workspace 前缀页面，绑定 `WorkspacePageViewModel`，内嵌 `WorkSurface`。

页面通过 `IPageFor<TViewModel>` 的静态 `PageKey` 注册；具体 key 由页面类声明。

#### 本地化

- `Localization/LanguageManager`：Irihi.Lingua，资源路径 `./Resources/Strings.json`。
- 资源文件：`Resources/Strings.json`（英文，基准）与 `Resources/Strings.zh.json`（简体中文）。
  （注意：旧 README 写作 `Strings-zh.json`，实际文件是 `Strings.zh.json`。）
- 默认语言 zh-CN，支持 en-US / zh-CN / zh-TW；在 `ArcAppSetup` 中配置。
- ViewModel：`ViewModelBase.Strings` 静态访问；XAML：`{Binding Strings.Key^}`；
  代码内回退文本使用 `LocalizedText.Localize`。

#### 日志与诊断

- `Diagnostics/AppLog`：全局 Serilog，控制台 + 按天滚动文件（`%LOCALAPPDATA%\Tark\logs\tark-YYYYMMDD.log`，
  128 MiB 分卷，默认保留 7 个）。
- 环境变量：`TARK_LOG_DIR`、`TARK_LOG_LEVEL`、`TARK_LOG_AVALONIA`、`TARK_LOG_RETAIN_DAYS`。
- `FatalErrorReporter` + `FatalErrorWindow`：致命错误弹窗，无法显示时 Windows 原生消息框回退。
- `GlobalExceptionHandlers`：订阅进程/UI 线程/未观察任务异常。

### 2.5 Tark.Desktop

- `Program.cs`：初始化日志、构建 Avalonia `AppBuilder`（平台检测、Inter 字体、Arc 字体、
  `UseArcApp()`、R3、Avalonia 日志桥接），启动经典桌面生命周期；启动失败显示致命错误。
- `ArcAppSetup.cs`：Arc 控件/Blocks/富文本编辑器、系统外观、Neutral 强调色、紧凑密度、
  平滑滚动与支持语言。

### 2.6 Tark.SourceGenerators

- `PageRegistrationGenerator` 扫描实现 `Tark.Navigation.IPageFor<TViewModel>` 的非抽象类：
  - 读取静态 `PageKey` 常量并生成 `DependencyInjection.AddPages()`，
    将页面 ViewModel 以 key 注册为 `AddKeyedTransient<ViewModelBase, TViewModel>`；
  - 诊断 `TARKGEN001`～`TARKGEN005`：重复接口、缺少/非法 `PageKey`、重复 key、非法 ViewModel 等。

## 3. 数据模型关系

```text
Workspace 1─* Project
Project 1─* Issue（ParentId 自引用形成子工作项）
Project 1─* State（含 Group、IsDefault、IsTriage、Sequence）
Project 1─* IssueType / Estimate ─* EstimatePoint / Cycle / Module
Workspace 1─* Label（可指定 Project 或全局共享，支持 ParentId 层级）
Issue *─* Label       via IssueLabel
Issue *─* Cycle       via CycleIssue
Issue *─* Module      via ModuleIssue
Issue *─* Issue       via IssueBlocker（阻塞）/ IssueRelation（关联类型）
Issue 1─* IssueLink   外部链接；Issue 1─1 IssueSequence 记录编号
Module  1─* ModuleLink 外部链接
ApplicationSettings（单行，Id = 1）
```

通用约定：

- 所有表使用软删除（`DeletedAt`）与全局查询过滤；显式删除触发状态机转为 Modified。
- 时间戳统一由持久化层写入，实体不手工设置。
- 项目标识符会转为大写，最长 12 位，仅允许字母、数字与 `-`。
- 新建项目自动创建默认状态（Backlog、Todo[默认]、In Progress、Done、Cancelled）与默认类型 Task。

## 4. 扩展指南（给 Agent）

### 新增用例

1. 在 `src/Tark.Application/UseCases/<Entity>/` 新建 `<Action>.cs`。
2. 定义 `public sealed record XxxCommand(...) : IRequest<T>`（或 `IRequest`）与 Handler。
3. 通过 Repository/读查询访问数据，使用 `IUnitOfWork` 保存；需要多步写入时包裹事务。
4. 若涉及新抽象，先在 `Tark.Application/Interfaces` 定义接口，再在 Infrastructure 实现并注册到
   `AddInfrastructureDependencies`。
5. 在 UI 中通过 `IUseCaseDispatcher` 调用。

### 新增页面

1. 在 `src/Tark/Features/<Feature>/` 创建 ViewModel（继承 `ViewModelBase`）与 View，View 实现
   `IPageFor<TViewModel>` 并提供 `public static string PageKey => "..."`。
2. 无需手工注册，源生成器会生成 `AddPages()`。
3. 如需在侧栏显示，在 `MainViewModel` 的侧栏配置中添加条目（key 与 `PageKey` 一致）。
4. 在 XAML 中使用 `x:DataType` 编译绑定。

### 新增领域字段/实体

1. 修改 `Tark.Domain` 实体并保持不变量封装。
2. 在 `Tark.Infrastructure/Data/Configurations/` 增加/更新 Fluent 配置。
3. 新增 EF Core 迁移（`src/Tark.Infrastructure/Migrations/`），不要修改历史迁移。
4. 更新 DTO、Mapper、用例与 UI（按需）。
5. 更新两个语言资源文件中的新增文案。

### 新增 UI 文本

- 在 `Resources/Strings.json` 与 `Resources/Strings.zh.json` 的对应分组中添加同名 key。
- XAML：`{Binding Strings.Work_NewKey^}` 或 `{Binding Strings.NewKey^}`；
  ViewModel：`ViewModelBase.Strings.<Group>_<Key>` 或 `LocalizedText.Localize(...)`。
