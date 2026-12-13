namespace Tark.Navigation;

internal sealed class NavigationHistory
{
    public Stack<string> Back { get; } = new();
    public Stack<string> Forward { get; } = new();

    public void Record(string current)
    {
        if (current.Length != 0)
            Back.Push(current);
        Forward.Clear();
    }

    public void Clear()
    {
        Back.Clear();
        Forward.Clear();
    }
}
