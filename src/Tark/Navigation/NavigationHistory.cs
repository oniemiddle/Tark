namespace Tark.Navigation;

internal enum NavigationDirection { New, Back, Forward }

internal sealed class NavigationHistory
{
    private readonly Stack<NavigationPath> _back = new();
    private readonly Stack<NavigationPath> _forward = new();

    public bool CanGoBack => _back.Count != 0;
    public bool CanGoForward => _forward.Count != 0;

    public NavigationPath? Peek(NavigationDirection direction) =>
        StackFor(direction).TryPeek(out var path) ? path : null;

    public void Skip(NavigationDirection direction) => StackFor(direction).Pop();

    // A history target stays on its stack until the new page has activated.
    public void Commit(NavigationPath current, NavigationDirection direction)
    {
        if (direction == NavigationDirection.New)
            _forward.Clear();
        else
            StackFor(direction).Pop();

        if (current != NavigationPath.Empty)
            (direction == NavigationDirection.Back ? _forward : _back).Push(current);
    }

    public void Clear()
    {
        _back.Clear();
        _forward.Clear();
    }

    private Stack<NavigationPath> StackFor(NavigationDirection direction) => direction switch
    {
        NavigationDirection.Back => _back,
        NavigationDirection.Forward => _forward,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };
}
