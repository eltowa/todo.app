using System.Diagnostics;

namespace Testing.Functional.Helpers;

/// <summary>Polling utilities for eventually consistent functional workflows.</summary>
public static class RetryHelper
{
    /// <summary>
    /// Repeatedly evaluates a condition until it becomes true or the timeout expires.
    /// Exceptions from <paramref name="condition"/> are not swallowed.
    /// </summary>
    public static async Task WaitUntilAsync(
        Func<CancellationToken, Task<bool>> condition,
        TimeSpan timeout,
        TimeSpan? pollInterval = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(condition);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero);

        var interval = pollInterval ?? TimeSpan.FromMilliseconds(100);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(interval, TimeSpan.Zero);

        using var timeoutCts = new CancellationTokenSource(timeout);
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            timeoutCts.Token);

        var stopwatch = Stopwatch.StartNew();

        try
        {
            while (true)
            {
                linkedCts.Token.ThrowIfCancellationRequested();

                if (await condition(linkedCts.Token).ConfigureAwait(false))
                {
                    return;
                }

                var remaining = timeout - stopwatch.Elapsed;
                if (remaining <= TimeSpan.Zero)
                {
                    throw new TimeoutException(
                        $"The condition was not satisfied within {timeout}.");
                }

                await Task.Delay(
                    remaining < interval ? remaining : interval,
                    linkedCts.Token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (
            timeoutCts.IsCancellationRequested &&
            !cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(
                $"The condition was not satisfied within {timeout}.");
        }
    }
}
