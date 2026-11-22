using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private TimeSpan _remainingTime;
    private double _workMinutes = 25;
    private double _breakMinutes = 5;
    private bool _isWorkPhase = true;
    private bool _isRunning;
    private int _completedCycles;

    public MainWindow()
    {
        InitializeComponent();

        _remainingTime = TimeSpan.FromMinutes(_workMinutes);
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;

        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingTime > TimeSpan.FromSeconds(1))
        {
            _remainingTime -= TimeSpan.FromSeconds(1);
            UpdateDisplay();
            return;
        }

        if (_isWorkPhase)
        {
            _completedCycles++;
            ReadDurations();
            _isWorkPhase = false;
            _remainingTime = TimeSpan.FromMinutes(_breakMinutes);
        }
        else
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Start";
            ReadDurations();
            _isWorkPhase = true;
            _remainingTime = TimeSpan.FromMinutes(_workMinutes);
        }

        UpdateDisplay();
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Wznów";
        }
        else
        {
            ReadDurations();
            _timer.Start();
            _isRunning = true;
            StartPauseButton.Content = "Pauza";
        }
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        ReadDurations();
        _remainingTime = TimeSpan.FromMinutes(_workMinutes);
        StartPauseButton.Content = "Start";
        UpdateDisplay();
    }

    private void ReadDurations()
    {
        if (double.TryParse(WorkMinutesInput.Text?.Trim(), out double work) && work > 0)
        {
            _workMinutes = work;
        }

        if (double.TryParse(BreakMinutesInput.Text?.Trim(), out double brk) && brk > 0)
        {
            _breakMinutes = brk;
        }
    }

    private void UpdateDisplay()
    {
        PhaseText.Text = _isWorkPhase ? "Praca" : "Przerwa";
        TimerText.Text = _remainingTime.ToString(@"mm\:ss");
        CycleCounterText.Text = $"Skończone cykle: {_completedCycles}";
    }
}
