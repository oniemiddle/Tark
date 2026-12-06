namespace Tark.Application.UseCases.Issues;

/// <summary>
/// Serializes issue sequence allocation and persistence. The desktop app is
/// the only writer over its SQLite database, so a process-local gate makes
/// the read-then-insert sequence allocation race-free. The unique indexes on
/// <c>Issues</c> and <c>IssueSequences</c> remain the database-level backstop.
/// </summary>
public sealed class IssueSequenceLock
{
    private readonly SemaphoreSlim gate = new(1, 1);

    public async Task<IDisposable> AcquireAsync(
        CancellationToken cancellationToken)
    {
        await gate.WaitAsync(cancellationToken);
        return new Releaser(gate);
    }

    private sealed class Releaser(SemaphoreSlim gate) : IDisposable
    {
        private int released;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref released, 1) == 0)
                gate.Release();
        }
    }
}
