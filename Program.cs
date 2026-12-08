namespace StopwatchApp;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Contains("--verify"))
        {
            Environment.ExitCode = VerifyClock() ? 0 : 1;
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    static bool VerifyClock()
    {
        var clock = new StopwatchClock();
        clock.Start();
        Thread.Sleep(250);
        var running = clock.Elapsed;
        if (running < TimeSpan.FromMilliseconds(150))
        {
            Console.Error.WriteLine($"Expected time to advance while running, got {running}.");
            return false;
        }

        clock.Stop();
        var stopped = clock.Elapsed;
        Thread.Sleep(200);
        var afterStop = clock.Elapsed;
        if (afterStop - stopped > TimeSpan.FromMilliseconds(30))
        {
            Console.Error.WriteLine($"Expected time to freeze after stop, {stopped} -> {afterStop}.");
            return false;
        }

        Console.WriteLine($"OK start={StopwatchClock.Format(running)} stop={StopwatchClock.Format(stopped)}");
        return true;
    }
}
