namespace StopwatchApp;

public sealed class MainForm : Form
{
    private readonly StopwatchClock _clock = new();
    private readonly Label _timeLabel;
    private readonly Button _startButton;
    private readonly Button _stopButton;
    private readonly System.Windows.Forms.Timer _uiTimer;

    public MainForm()
    {
        Text = "Stopwatch";
        ClientSize = new Size(360, 220);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(30, 30, 46);

        _timeLabel = new Label
        {
            Text = StopwatchClock.Format(TimeSpan.Zero),
            Font = new Font("Segoe UI", 32, FontStyle.Bold),
            ForeColor = Color.FromArgb(205, 214, 244),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 110,
        };

        _startButton = new Button
        {
            Text = "Start",
            Width = 120,
            Height = 40,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            BackColor = Color.FromArgb(166, 227, 161),
            ForeColor = Color.FromArgb(30, 30, 46),
            FlatStyle = FlatStyle.Flat,
            Location = new Point(50, 140),
        };
        _startButton.FlatAppearance.BorderSize = 0;
        _startButton.Click += (_, _) => Start();

        _stopButton = new Button
        {
            Text = "Stop",
            Width = 120,
            Height = 40,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            BackColor = Color.FromArgb(243, 139, 168),
            ForeColor = Color.FromArgb(30, 30, 46),
            FlatStyle = FlatStyle.Flat,
            Location = new Point(190, 140),
            Enabled = false,
        };
        _stopButton.FlatAppearance.BorderSize = 0;
        _stopButton.Click += (_, _) => Stop();

        _uiTimer = new System.Windows.Forms.Timer { Interval = 50 };
        _uiTimer.Tick += (_, _) => RefreshTime();
        _uiTimer.Start();

        Controls.Add(_startButton);
        Controls.Add(_stopButton);
        Controls.Add(_timeLabel);
    }

    private void Start()
    {
        _clock.Start();
        _startButton.Enabled = false;
        _stopButton.Enabled = true;
    }

    private void Stop()
    {
        _clock.Stop();
        _startButton.Enabled = true;
        _stopButton.Enabled = false;
        RefreshTime();
    }

    private void RefreshTime()
    {
        _timeLabel.Text = StopwatchClock.Format(_clock.Elapsed);
    }
}
