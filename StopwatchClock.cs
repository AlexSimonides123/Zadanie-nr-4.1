namespace StopwatchApp;

public sealed class StopwatchClock
{
    private DateTime? _startedAt;
    private TimeSpan _accumulated = TimeSpan.Zero;

    public bool IsRunning => _startedAt is not null;

    public TimeSpan Elapsed
    {
        get
        {
            if (_startedAt is DateTime startedAt)
            {
                return _accumulated + (DateTime.UtcNow - startedAt);
            }

            return _accumulated;
        }
    }

    public void Start()
    {
        if (IsRunning)
        {
            return;
        }

        _startedAt = DateTime.UtcNow;
    }

    public void Stop()
    {
        if (_startedAt is DateTime startedAt)
        {
            _accumulated += DateTime.UtcNow - startedAt;
            _startedAt = null;
        }
    }

    public static string Format(TimeSpan elapsed)
    {
        var totalCs = (int)(elapsed.TotalMilliseconds / 10);
        if (totalCs < 0)
        {
            totalCs = 0;
        }

        var hours = totalCs / 360_000;
        var minutes = totalCs / 6_000 % 60;
        var seconds = totalCs / 100 % 60;
        var centiseconds = totalCs % 100;

        if (hours > 0)
        {
            return $"{hours:00}:{minutes:00}:{seconds:00}.{centiseconds:00}";
        }

        return $"{minutes:00}:{seconds:00}.{centiseconds:00}";
    }
}
