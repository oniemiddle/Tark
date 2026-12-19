# Tark — Agent 指南

> 面向在本仓库工作的编码 Agent。先读本文件，再按需阅读 `docs/` 下的专题文档。
> 最后核对：2026-12-19（`dev` 分支，`2f0bfa9`）。

## 项目是什么

Tark 是一个使用 .NET 11 + Avalonia 12 构建的**本地桌面**项目管理应用，领域模型与产品形态参考
[makeplane/plane](https://github.com/makeplane/plane)，但只面向**单用户、本地、离线**使用。

- 不是 Plane 的前后端移植：不采用 Django / Next.js / Postgres / Redis，也不提供 Web 服务。
- 明确不做：用户/成员/角色/权限、团队、评论与动态、通知、实时协作、云同步、公开 API、Webhooks、OAuth、第三方集成。
- 保留 Plane 的个人生产力概念：Workspace → Project → Issue（含子工作项、状态、优先级、标签、日期、估算）→ Cycle / Module / View / Page。

## 快速命令

```bash
dotnet restore Tark.slnx
dotnet build Tark.slnx
dotnet run --project src/Tark.Desktop/Tark.Desktop.csproj
```

- 需要支持 `net11.0` 的 .NET SDK。
- 数据库默认在 `%LOCALAPPDATA%\Tark\db.sqlite`，日志在 `%LOCALAPPDATA%\Tark\logs\`。
- `ConnectionStrings__DefaultConnection` 或 `ConnectionStrings:DefaultConnection` 可覆盖数据库位置。
- 目前没有可运行的单元测试：`test/` 下有四个目录，但均无源码且不在 `Tark.slnx` 中。

## 文档地图

| 文档 | 内容 |
|------|------|
| [docs/architecture.md](docs/architecture.md) | 分层架构、领域模型、Application/Infrastructure/UI 机制、扩展方式 |
| [docs/status.md](docs/status.md) | 当前已实现/未实现能力、已知缺口、与旧文档的差异 |
| [docs/plane-port.md](docs/plane-port.md) | Plane 到 Tark 的概念映射、范围边界、移植路线图 |
| [README.md](README.md) | 原始项目说明（部分内容已过时，以本套文档为准） |

## 架构速览

依赖方向：`Tark.Desktop → Tark → Tark.Infrastructure → Tark.Application → Tark.Domain`，
`Tark.SourceGenerators` 作为 Analyzer 被 `Tark` 引用。

| 项目 | 角色 |
|------|------|
| `src/Tark.Domain` | 实体、领域行为、枚举；无外部依赖 |
| `src/Tark.Application` | DTO、Repository/UnitOfWork 抽象、Mapperly 映射、Mediator 用例、领域服务 |
| `src/Tark.Infrastructure` | EF Core 11 + SQLite、`AppDbContext`、迁移、Repository/UnitOfWork/读查询实现 |
| `src/Tark` | Avalonia UI：启动引导、依赖注入、导航壳、页面、视图模型、本地化、日志诊断 |
| `src/Tark.Desktop` | 桌面入口，构建 `AppBuilder` |
| `src/Tark.SourceGenerators` | 为 `IPageFor<TViewModel>` 页面生成 keyed DI 注册（`AddPages()`） |

核心规则：

1. **Domain 不引用其他项目**；业务不变量写在实体方法里（例如日期校验、状态同步完成时间、父级不能是自身）。
2. **每个用例一个文件**：`Tark.Application/UseCases/<Entity>/<Action>.cs`，包含 Request 与 Handler。
3. UI 只通过 `IUseCaseDispatcher.SendAsync(...)` 调用用例；每次调用创建独立 DI scope。
4. 写操作通过 `IUnitOfWork.SaveChangesAsync` 提交；跨步骤写入用 `BeginTransactionAsync` 包裹。
5. 读查询走 `IWorkspaceQueries` / `IProjectQueries` / `IIssueQueries`（无跟踪投影），写操作走 Repository。
6. 软删除与时间戳由 `AppDbContext` 统一维护；查询过滤器自动排除 `DeletedAt != null`。
7. 本地化文本同时维护 `src/Tark/Resources/Strings.json`（英文基准）与 `Strings.zh.json`（简体中文）。
8. 新增页面：ViewModel 继承 `ViewModelBase`，View 实现 `IPageFor<TViewModel>` 并提供 `static PageKey`，在 `MainViewModel` 的侧栏配置中加入条目。

详细机制见 [docs/architecture.md](docs/architecture.md)。

## 当前状态（摘要）

- **可用**：首次启动 Setup 创建工作区；工作区切换与选择持久化；Home / Projects 概览；项目创建；
  工作项列表/看板、搜索与筛选、草稿；统一的工作项编辑器（新建与编辑，含富文本描述、状态、优先级、
  日期、父级、类型、标签、Cycle、Module）；Cycle / Module 列表与创建。
- **仅后端/领域层有条目**：状态、标签、工作项类型、估算与估算点、工作项关联/依赖/链接/阻塞的
  完整增删改查用例已存在，但多数没有对应 UI；Cycle/Module 的编辑与删除也无 UI。
- **尚未实现**：Pages、Stickies、Views（保存视图/日历/甘特）、完整的 Your Work 个性化、工作项详情页
  内的评论/附件（且按产品范围不做）、导入导出与备份。
- **工程缺口**：无自动化测试；`ApplicationSettings.DataDirectory` / `Theme` 尚未接入；
  `docs/TODOs.md` 与 README 中部分路径/状态描述已过时。

完整清单见 [docs/status.md](docs/status.md)。

## 工作约定（给 Agent）

- 保持 **单用户本地** 模型：不要新增 `UserId`、`Member`、`Team`、权限、通知、评论等协作概念。
- 不要在 UI 中直接访问 `AppDbContext` 或 Repository；通过用例与 `IUseCaseDispatcher`。
- 修改领域模型后必须新增 EF Core 迁移（不要手改既有迁移文件）；迁移文件在
  `src/Tark.Infrastructure/Migrations/`。
- DTO 使用 `record`；Mediator 请求使用 `sealed record`；Handler 生命周期为 Scoped，
  Mapperly Mapper 为 Singleton（见 `Tark.Application/DependencyInjection.cs`）。
- 代码风格：file-scoped namespace、4 空格缩进、LF、`sealed` 优先、主构造函数注入、
  CommunityToolkit 的 partial property 写法（`[ObservableProperty] public partial ...`）。
- XAML 使用 `x:DataType` 编译绑定；本地化用 `{Binding Strings.Key^}`，ViewModel 中通过
  `ViewModelBase.Strings` 或 `LocalizedText.Localize` 读取。
- 新增用户可见文本必须同时更新两个语言文件。
- 不要提交 `.mcp.json`、`artifacts/`、`db.sqlite`、日志等本机/生成文件。
- 提交信息使用 Conventional Commits 风格（如 `feat: ...`、`refactor: ...`）。

## 移植工作的下一步方向

按优先级建议：

1. 补齐核心工作项体验：详情页/子工作项树、关联与链接、编辑器拖拽与键盘操作、Cycle/Module 管理。
2. 项目设置：状态、标签、工作项类型、估算方案、归档/删除项目。
3. 视图能力：可保存的筛选/排序/分组视图、看板拖拽、日历/时间线。
4. 个人空间：Pages（本地文档）、Stickies、真正的 Your Work、本地导入导出与备份。
5. 工程基础：引入测试项目，补全状态/用例级测试与 UI 冒烟测试。

详见 [docs/plane-port.md](docs/plane-port.md)。
