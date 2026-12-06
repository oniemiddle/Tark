# Tark

Tark 是一个使用 .NET 和 Avalonia 构建的项目与任务管理桌面应用。领域模型、Application 用例和 SQLite 持久化基础已建立；桌面端已接入基于 TKCode.Arc 的导航壳与首页，但项目、任务、风险和问题管理界面尚未与用例连接。

## 技术栈

- .NET 11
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
Tark.Application/UseCases/Tasks/CompleteTask.cs
```

用例调用方通过 Mediator 发送请求：

```csharp
await sender.Send(new CompleteTaskCommand(taskId), cancellationToken);
```

Handler 协调 Repository 和工作单元；领域规则由 Domain 实体维护。Mapperly 在编译期生成映射实现。

## 领域模型

Tark 是本地项目管理应用：没有用户、成员、角色，也不包含评论、通知等协作功能。

- `Workspace` 是业务组织的根实体，`Project` 必须属于一个 Workspace。
- `Project` 下包含 `Issue`、`Cycle`、`Module`、`State`、`IssueType`、`Label`、`Estimate` 和 Tark 特有的 `Risk`。
- `Issue` 是唯一核心工作项，直接属于 Project；子任务使用父子 Issue 表达。
- `Cycle` 承担时间盒/迭代维度；`Milestone` 已移除。
- `Module` 负责任务分组，`CycleIssue` 与 `ModuleIssue` 是多对多关联。
- 工作项依赖使用 `IssueBlocker`，其他关联使用 `IssueRelation`，标签使用 `IssueLabel`。
- 所有实体使用 UUIDv7 主键、`CreatedAt/UpdatedAt` 和 `DeletedAt` 软删除；没有用户审计字段。

## 桌面应用架构

### 启动与依赖注入

`Tark.Desktop/Program.cs` 构建 `AppBuilder`，依次启用平台支持、Inter 字体、Arc 字体和 `UseArcApp()`。`UseArcApp()` 在 `ArcAppSetup` 中配置 Arc 控件、Blocks、主题（跟随系统外观、Neutral 强调色）以及支持的语言。

`App.OnFrameworkInitializationCompleted` 使用 `Host.CreateApplicationBuilder` 创建 DI 容器并注册：

- `AddMediator()`：Mediator 及生成的 Handler
- `AddApplicationDependencies()`：Mapperly 生成的映射器
- `AddInfrastructureDependencies(configuration)`：`AppDbContext`、Repository 和 `IUnitOfWork`
- `AddTarkDendencies()`：`PageHost`、`ViewModelFactory` 以及源生成器注册的页面视图模型

`MainWindow` 的 `DataContext` 为 `MainViewModel`，后者持有单例 `PageHost`。`PageHost` 管理当前导航路径、页面解析和前进后退历史。

### 导航

- `MainWindow` 是 `ArcWindow`，承载 `MainView`。
- `MainView` 使用 `arc:Sidebar`，`SelectedKey` 双向绑定到 `PageHost.SidebarKey`；内容区域是绑定到 `PageHost.CurrentPage` 的 `ContentControl`。
- `SidebarKey` 是 `CurrentPath` 在侧边栏中最接近的可选祖先项。侧边栏只展示有限层级，深层路由（如 `projects/atlas/123`）会选中 `projects/atlas`，不会把完整路径写入 `SelectedKey`。
- 侧边栏的可选 key 在 `MainView` 加载时从 `Sidebar` 的项树收集（排除父项和 action 项），再交给 `PageHost` 维护选中状态。
- `arc:Breadcrumb` 的 `ItemsSource` 绑定到 `MainViewModel.BreadcrumbItems`（由 `PageHost` 维护），每次导航后按当前路径的段更新，例如 `projects/atlas/123` → `["projects", "atlas", "123"]`。
- 页面 key 是字符串，可以表达组合式路径（如 `projects/atlas`）。`PageHost` 会用已注册 key 的最长前缀解析路径，因此 `projects/atlas` 可以由注册为 `projects` 的页面承载。
- `PageHost` 提供 `NavigateTo(path)`、`GoBack()`、`GoForward()`、`ClearHistory()` 以及对应的 `GoBackCommand`/`GoForwardCommand`。
- `ViewModelFactory` 通过 keyed DI 解析页面视图模型；`ViewLocator` 使用 `[StaticViewLocator]` 将视图模型映射到 View。
- `PageRegistrationGenerator` 自动发现实现 `IPageFor<TViewModel>` 的页面，并生成 keyed 注册，无需手工维护 `AddPages`。

新增页面时，需要：

1. 创建 `XxxPageViewModel : ViewModelBase`；
2. 创建实现 `IPageFor<XxxPageViewModel>` 的 View，并提供 `static string PageKey`；
3. 在 `MainView.axaml` 的 `arc:Sidebar` 中添加对应 `arc:SidebarItem`，其 `Key` 与 `PageKey` 一致。

页面视图模型会在编译期被源生成器自动注册。

### 本地化

`LanguageManager` 基于 Irihi.Lingua，资源文件位于 `src/Tark/Localization/`：

- `Strings.json`：基准（英文）字符串
- `Strings-zh.json`：简体中文字符串

默认语言为简体中文，支持 en-US、zh-CN 和 zh-TW。视图模型通过 `ViewModelBase.Strings` 访问字符串，XAML 中使用 `{Binding Strings.MainView_Home^}` 绑定。新增字符串时需同步更新对应的语言资源文件（当前为 `Strings.json` 和 `Strings-zh.json`），并由 `<AdditionalFiles Include="Localization\*.json" />` 收集。

## 开发环境

安装支持 `net11.0` 的 .NET SDK。还可以使用支持 .NET 的 IDE 打开 `Tark.slnx`。

从仓库根目录运行：

```bash
dotnet restore Tark.slnx
dotnet build Tark.slnx
dotnet run --project src/Tark.Desktop/Tark.Desktop.csproj
```

SQLite 连接字符串位于 `src/Tark.Desktop/appsettings.json` 的 `ConnectionStrings:DefaultConnection`，默认数据库文件名为 `db.sqlite`。可以通过环境变量 `ConnectionStrings__DefaultConnection` 覆盖连接字符串。

EF Core 配置和迁移位于 `src/Tark.Infrastructure`。新增或应用迁移时，请使用与 `AppDbContextFactory` 配置路径相符的工作目录和连接字符串。

NuGet 包版本统一在 `Directory.Packages.props` 中管理；新增包时先在该文件添加 `PackageVersion`，再在项目中以不带版本的 `PackageReference` 引用。Avalonia 和 EF Core 的版本分别由 `AvaloniaVersion` 与 `EFCoreVersion` 属性统一控制。

## 当前状态

领域层、Application 用例、Repository 抽象与 EF Core 持久化基础已建立。桌面端已具备 Arc 导航壳、首页、页面 ViewModel 定位和本地化支持；侧边栏中的收件箱与项目条目目前是占位内容。项目、任务、风险和问题管理界面尚未接入 Application 用例。
