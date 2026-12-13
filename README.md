# Tark

Tark 是一个使用 .NET 和 Avalonia 构建的项目与任务管理桌面应用。领域模型、Application 用例和 SQLite 持久化基础已建立；桌面端已接入基于 TKCode.Arc 的导航壳与首页，但项目和 Issue 管理界面尚未与用例连接。

## 技术栈

- .NET 11 和 C# 15
- Avalonia 12 + TKCode.Arc（控件、Blocks、主题与图标）
- Entity Framework Core 11 + SQLite
- Mediator Source Generator：按请求类型分发 Query 和 Command
- Mapperly：编译期生成 DTO 与领域实体映射
- CommunityToolkit.Mvvm：视图模型与属性通知
- StaticViewLocator：编译期生成 ViewModel 到 View 的映射
- Roslyn 源生成器：编译期生成页面按 key 的依赖注入注册
- Irihi.Lingua：应用本地化
- NuGet 版本集中管理（`Directory.Packages.props`）

## 项目结构

```text
src/
├── Tark.Domain/          # 实体、领域行为和值对象
├── Tark.Application/     # DTO、Repository 抽象、映射、用例
├── Tark.Infrastructure/  # EF Core、SQLite、Repository 实现和迁移
├── Tark/                 # Avalonia 应用：导航壳、页面、视图模型、本地化、依赖注册
├── Tark.SourceGenerators/ # Roslyn 源生成器：页面 keyed 注册
└── Tark.Desktop/         # 桌面应用入口、Avalonia 启动配置和 appsettings
```

Application 中每个用例单独放在一个文件，Request 和 Handler 使用 Entity 对应的命名空间。例如：

```text
Tark.Application/UseCases/Issues/CompleteIssue.cs
```

共享 UI 通过 `IUseCaseDispatcher` 调用用例，每次发送都创建并释放独立的异步 DI 作用域。

```csharp
await dispatcher.SendAsync(new CompleteIssueCommand(issueId), cancellationToken);
```

Handler 协调 Repository 和工作单元；领域规则由 Domain 实体维护。Mapperly 在编译期生成映射实现。

## 领域模型

Tark 是本地项目管理应用：没有用户、成员、角色，也不包含评论、通知等协作功能。

- `Workspace` 是业务组织的根实体，`Project` 必须属于一个 Workspace。
- `Project` 下包含 `Issue`、`Cycle`、`Module`、`State`、`IssueType`、`Label` 和 `Estimate`。
- `Issue` 是唯一核心工作项，直接属于 Project；子任务使用父子 Issue 表达。
- `Cycle` 承担时间盒/迭代维度；`Milestone` 已移除。
- `Module` 负责任务分组，`CycleIssue` 与 `ModuleIssue` 是多对多关联。
- 工作项依赖使用 `IssueBlocker`，其他关联使用 `IssueRelation`，标签使用 `IssueLabel`。
- 所有实体使用 UUIDv7 主键、`CreatedAt/UpdatedAt` 和 `DeletedAt` 软删除；没有用户审计字段。

## 桌面应用架构

### 启动与依赖注入

`Tark.Desktop/Program.cs` 构建 `AppBuilder`，依次启用平台支持、Inter 字体、Arc 字体和 `UseArcApp()`。`UseArcApp()` 在 `ArcAppSetup` 中配置 Arc 控件、Blocks、主题（跟随系统外观、Neutral 强调色）以及支持的语言。

六个生产项目保持原有引用关系。平台入口位于 `Tark.Desktop`，通用启动、服务装配、导航及页面均在 `Tark` 中。接入其他平台时需提供相应的应用生命周期和窗口交互适配。

- `ApplicationBootstrapper` 从可执行文件目录加载配置，组装 Host，配置日志、Mediator、应用服务、存储和页面注册，并启用构建和作用域验证。
- `ApplicationStartup` 顺序执行数据库初始化、Setup 和主视图模型初始化。Setup 保留 Arc 的 `MultiStepForm`，使用 `ObservableValidator` 和 `INotifyDataErrorInfo` 将字段错误显示在输入框下方。名称去除首尾空白后须符合自动生成的 slug 长度限制（100 个字符）。首次保存时在同一次提交中创建工作区、记录选择并标记初始化完成。
- `DesktopLifetime` 在 Setup 保存成功并关闭后显示 `MainWindow`。取消 Setup 会正常退出。保存失败时保留当前步骤和输入。正常关闭主窗口前会异步等待工作区选择写入完成，系统强制关机时不阻止退出。
- `WorkspaceContext` 持有工作区 DTO 和当前选择。标题栏双向绑定当前工作区，通过用例将选择保存到当前数据库的 `ApplicationSettings.LastWorkspaceId`。若该工作区已删除，启动时按名称和 ID 排序选取第一个。全部删除后重新提示创建。
- Workspace、Project 和 Issue 查询使用无跟踪投影。Issue 列表通过 `GetIssuePageQuery` 分页，筛选条件取交集。状态变更通过 `IssueWorkflowService` 同步完成时间。删除项目或工作区时由 Handler 开启事务，存储层按表批量软删除项目数据。

### 导航

`Shell/MainView` 将侧边栏、面包屑和内容区绑定到 `PageHost`。`NavigationPath` 规范化路径，面包屑复用路径分段。`PageResolver` 和 `SidebarIndex` 分别按完整路径段匹配最长前缀。侧栏集合变化只更新选中项和相对路径。同一路径复用当前页。新页激活成功后，`PageHost` 更新前进和后退记录，取消旧页令牌并调用 `Deactivate`。激活失败时保留当前页和历史。

页面放在 `Features/<功能名>`，实现 `IPageFor<TViewModel>` 并提供静态 `PageKey`。源生成器注册 keyed 服务，`ViewLocator` 映射视图。需要在侧栏显示时，向 `PageHost.SidebarSections` 添加对应条目。

### 本地化

`LanguageManager` 基于 Irihi.Lingua，资源文件位于 `src/Tark/Resources/`：

- `Strings.json`：基准（英文）字符串
- `Strings-zh.json`：简体中文字符串

默认语言为简体中文，支持 en-US、zh-CN 和 zh-TW。视图模型通过 `ViewModelBase.Strings` 访问字符串，XAML 中使用 `{Binding Strings.MainView_Home^}` 绑定。新增字符串时需同步更新对应的语言资源文件（当前为 `Strings.json` 和 `Strings-zh.json`），并由 `<AdditionalFiles Include="Resources\*.json" />` 收集。

## 开发环境

安装支持 `net11.0` 的 .NET SDK。还可以使用支持 .NET 的 IDE 打开 `Tark.slnx`。

从仓库根目录运行：

```bash
dotnet restore Tark.slnx
dotnet build Tark.slnx
dotnet run --project src/Tark.Desktop/Tark.Desktop.csproj
```

默认数据库位于本地应用数据目录，Windows 上为 `%LOCALAPPDATA%\Tark\db.sqlite`。可在 `appsettings.json` 设置 `ConnectionStrings:DefaultConnection` 或使用 `ConnectionStrings__DefaultConnection` 环境变量显式指定连接，直接使用指定库。建议使用绝对路径。

EF Core 配置和迁移位于 `src/Tark.Infrastructure`。新增或应用迁移时，请使用与 `AppDbContextFactory` 配置路径相符的工作目录和连接字符串。

### 日志

入口、Host 和 Avalonia 共享同一个 Serilog 实例。控制台和文件使用内置输出模板，记录级别、来源、消息和异常堆栈。文件还包含时间戳，Avalonia 的绑定和属性错误会附带控件来源。

- 日志文件：`%LOCALAPPDATA%\Tark\logs\tark-YYYYMMDD.log`，按天滚动，单个文件达到 128 MiB 时分卷，默认保留最近 7 个文件。
- `TARK_LOG_DIR`：覆盖日志目录。
- `TARK_LOG_LEVEL`：覆盖全局最低级别（默认 `Information`，可设为 `Debug`）。
- `TARK_LOG_AVALONIA`：覆盖 Avalonia 日志级别（默认 `Warning`；排查绑定时可设为 `Debug`，输出量很大）。
- `TARK_LOG_RETAIN_DAYS`：设置保留的滚动日志文件数量。

致命错误会写入 `Fatal` 级别日志，错误窗口显示摘要和日志目录。Windows 上若无法显示错误窗口，桌面入口提供原生消息框。`Tark.Desktop` 是 WinExe，控制台输出仅在 `dotnet run`/调试器下可见，因此排查用户问题应以日志文件为准。

NuGet 包版本统一在 `Directory.Packages.props` 中管理；新增包时先在该文件添加 `PackageVersion`，再在项目中以不带版本的 `PackageReference` 引用。Avalonia 和 EF Core 的版本分别由 `AvaloniaVersion` 与 `EFCoreVersion` 属性统一控制。

## 当前状态

领域层、Application 用例、Repository 抽象与 EF Core 持久化基础已建立。桌面端已具备 Arc 导航壳、首页、页面 ViewModel 定位和本地化支持；已接入首次工作区创建和工作区选择。项目和 Issue 管理界面尚未接入 Application 用例。
