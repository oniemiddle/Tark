namespace Tark.Localization;

internal static class LocalizedText
{
    internal static string Localize(
        IObservable<string?> resource,
        string fallback)
    {
        try
        {
            string? value = null;

            using var subscription = resource.Subscribe(
                new ActionObserver(current => value = current));

            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
        catch
        {
            return fallback;
        }
    }

    private sealed class ActionObserver(
        Action<string?> onNext) : IObserver<string?>
    {
        public void OnCompleted()
        {
        }

        public void OnError(Exception error)
        {
        }

        public void OnNext(string? value) => onNext(value);
    }
}
