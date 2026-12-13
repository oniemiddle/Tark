using Tark.ViewModels;

namespace Tark.Navigation;

internal sealed class PageResolver(ViewModelFactory factory)
{
    public bool TryResolve(
        string path,
        out string pageKey,
        out ViewModelBase page)
    {
        var candidate = path;

        while (candidate.Length > 0)
        {
            if (factory.TryCreate(candidate, out var viewModel))
            {
                pageKey = candidate;
                page = viewModel;

                return true;
            }

            var separatorIndex = candidate.LastIndexOf('/');

            candidate = separatorIndex < 0
                ? string.Empty
                : candidate[..separatorIndex];
        }

        pageKey = string.Empty;
        page = null!;

        return false;
    }
}
