# Tark

Tark 是一个使用 .NET 和 Avalonia 构建的项目与任务管理桌面应用。当前仓库重点搭建领域模型、Application 用例和 SQLite 持久化结构；桌面 UI 仍是 Avalonia 起始页面，完整的项目管理交互尚未接入。

## 技术栈

- .NET 11
- Avalonia 12
- Entity Framework Core 11 + SQLite
- Mediator Source Generator：按请求类型分发 Query 和 Command
- Mapperly：编译期生成 DTO 与领域实体映射

## 项目结构

```text
src/
├── Tark.Domain/          # 实体、领域行为和值对象
├── Tark.Application/     # DTO、Repository 抽象、映射、用例
├── Tark.Infrastructure/  # EF Core、SQLite、Repository 实现和迁移
├── Tark/                 # Avalonia 应用、依赖注册和视图模型
└── Tark.Desktop/         # 桌面应用入口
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

- `Project` 是项目根实体。
- `Milestone` 属于 Project，`Phase` 必须属于 Milestone，`TaskItem` 必须属于 Phase。
- 当创建任务时不提供 Milestone 和 Phase，系统会创建或复用默认 Milestone 与默认 Phase。
- 只管理 Phase 时，省略 Milestone ID，Phase 会关联到该 Project 的默认 Milestone。
- 同时管理 Milestone 和 Phase 时，创建任务需同时提供两者的 ID。
- TaskItem 的前置依赖保存在独立关联表中；Application 用例负责检查同一 Project 和循环依赖。
- SubTask 由 TaskItem 持有，不作为独立聚合管理。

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

## 当前状态

领域层、Application 用例、Repository 抽象与 EF Core 持久化基础已建立。Avalonia 窗口目前仍展示起始页面，尚未提供完整的项目、任务、风险和问题管理界面，也没有把这些用例连接到 UI 操作。
