namespace Testing.Unit.Async;

/// <summary>
/// Asynchronous polling helpers for tests that need to wait for an observable condition.
/// </summary>
public static class AsyncWait
{
    /// <summary>
    /// Repeatedly evaluates a condition until it becomes true or the timeout expires.
    /// </summary>
    /// <param name="condition">Condition to evaluate. Return true when the expected state is reached.</param>
    /// <param name="timeout">Maximum time to wait. Must be non-negative.</param>
    /// <param name="pollingInterval">Delay between evaluations. Must be greater than zero.</param>
    /// <param name="cancellationToken">Token used to cancel the wait.</param>
    /// <exception cref="TimeoutException">The condition did not become true before the timeout.</exception>
    public static async Task UntilAsync(
        Func<CancellationToken, Task<bool>> condition,
        TimeSpan timeout,
        TimeSpan pollingInterval,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(condition);

        ArgumentOutOfRangeException.ThrowIfLessThan(timeout, TimeSpan.Zero);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(pollingInterval, TimeSpan.Zero);

        using var timeoutSource = new CancellationTokenSource();
        timeoutSource.CancelAfter(timeout);
        using var linkedSource = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            timeoutSource.Token);

        var stopwatch = Stopwatch.StartNew();

        try
        {
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (timeoutSource.IsCancellationRequested)
                {
                    throw CreateTimeoutException(timeout);
                }

                if (await condition(linkedSource.Token).ConfigureAwait(false))
                {
                    if (stopwatch.Elapsed > timeout)
                    {
                        throw CreateTimeoutException(timeout);
                    }

                    return;
                }

                var remaining = timeout - stopwatch.Elapsed;

                if (remaining <= TimeSpan.Zero)
                {
                    throw CreateTimeoutException(timeout);
                }

                var delay = remaining < pollingInterval
                    ? remaining
                    : pollingInterval;

                await Task.Delay(delay, linkedSource.Token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when
            (!cancellationToken.IsCancellationRequested && timeoutSource.IsCancellationRequested)
        {
            throw CreateTimeoutException(timeout);
        }
    }

    private static TimeoutException CreateTimeoutException(TimeSpan timeout) =>
        new($"The condition was not satisfied within {timeout}.");
}
