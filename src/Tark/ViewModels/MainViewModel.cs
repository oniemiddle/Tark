using System.Collections.ObjectModel;

using Tark.Application.Interfaces.Repositories;
using Tark.Domain.Entities.Workspaces;
using Tark.Navigation;

namespace Tark.ViewModels;

public class MainViewModel(PageHost pageHost, IWorkspaceRepository workspace) : ViewModelBase
{
    public PageHost PageHost { get; } = pageHost;

    // TODO: 属性 getter 中同步阻塞查询数据库，且 Setup 完成或新建工作区后不会刷新；
    // 应改为异步加载并提供 Refresh 方法，同时处理 singletons 解析 scoped 仓储的生命周期问题。
    public ObservableCollection<Workspace> Workspaces =>
        [.. workspace.GetAllAsync().GetAwaiter().GetResult()];
}
