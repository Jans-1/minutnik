using System;
using System.Collections.Generic;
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
    private bool _hasStarted;
    private int _completedCycles;
    private readonly List<string> _history = new();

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
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_completedCycles}");
            HistoryList.ItemsSource = _history.ToArray();
            ReadDurations();
            _isWorkPhase = false;
            _remainingTime = TimeSpan.FromMinutes(_breakMinutes);
        }
        else
        {
            _timer.Stop();
            _isRunning = false;
            _hasStarted = false;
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
            if (!_hasStarted)
            {
                ReadDurations();
                _remainingTime = TimeSpan.FromMinutes(_isWorkPhase ? _workMinutes : _breakMinutes);
                _hasStarted = true;
            }

            _timer.Start();
            _isRunning = true;
            StartPauseButton.Content = "Pauza";
            UpdateDisplay();
        }
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _hasStarted = false;
        _isWorkPhase = true;
        ReadDurations();
        _remainingTime = TimeSpan.FromMinutes(_workMinutes);
        StartPauseButton.Content = "Start";
        UpdateDisplay();
    }

    private void OnDurationTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (WorkMinutesInput is null || BreakMinutesInput is null || TimerText is null || ValidationText is null)
        {
            return;
        }

        ReadDurations();

        if (!_isRunning && !_hasStarted)
        {
            _remainingTime = TimeSpan.FromMinutes(_isWorkPhase ? _workMinutes : _breakMinutes);
            UpdateDisplay();
        }
    }

    private void ReadDurations()
    {
        bool workValid = double.TryParse(WorkMinutesInput.Text?.Trim(), out double work) && work > 0;
        bool breakValid = double.TryParse(BreakMinutesInput.Text?.Trim(), out double brk) && brk > 0;

        if (workValid)
        {
            _workMinutes = work;
        }

        if (breakValid)
        {
            _breakMinutes = brk;
        }

        ValidationText.Text = workValid && breakValid
            ? string.Empty
            : "Wpisz poprawną liczbę dodatnią.";
    }

    private void UpdateDisplay()
    {
        int totalMinutes = (int)_remainingTime.TotalMinutes;
        PhaseText.Text = _isWorkPhase ? "Praca" : "Przerwa";
        TimerText.Text = $"{totalMinutes:00}:{_remainingTime.Seconds:00}";
        CycleCounterText.Text = $"Skończone cykle: {_completedCycles}";
    }
}
