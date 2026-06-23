using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessTracker.Models;
using System.Collections.ObjectModel;

namespace FitnessTracker.ViewModels;

public partial class WorkoutViewModel : ObservableObject
{
    [ObservableProperty] private bool isTracking = false;
    [ObservableProperty] private string trackingButtonText = "Start Workout";
    [ObservableProperty] private string elapsedTime = "00:00";
    [ObservableProperty] private int currentCalories = 0;
    [ObservableProperty] private int currentSteps = 0;
    [ObservableProperty] private string selectedWorkoutType = "Running";

    public ObservableCollection<string> WorkoutTypes { get; } = new()
    {
        "🏃 Running", "🚴 Cycling", "💪 Strength", "🧘 Yoga", "🏊 Swimming", "⚡ HIIT"
    };

    public ObservableCollection<WorkoutSession> WorkoutHistory { get; } = new();

    private DateTime _workoutStart;
    private System.Timers.Timer? _timer;

    public WorkoutViewModel()
    {
        LoadWorkoutHistory();
    }

    [RelayCommand]
    private void ToggleTracking()
    {
        if (!IsTracking)
        {
            StartTracking();
        }
        else
        {
            StopTracking();
        }
    }

    private void StartTracking()
    {
        IsTracking = true;
        TrackingButtonText = "Stop Workout";
        _workoutStart = DateTime.Now;
        CurrentCalories = 0;
        CurrentSteps = 0;

        _timer = new System.Timers.Timer(1000);
        _timer.Elapsed += (_, _) => UpdateTracking();
        _timer.Start();
    }

    private void StopTracking()
    {
        _timer?.Stop();
        _timer?.Dispose();
        IsTracking = false;
        TrackingButtonText = "Start Workout";

        // Save session
        WorkoutHistory.Insert(0, new WorkoutSession
        {
            Name = SelectedWorkoutType.Split(' ').Last(),
            Icon = SelectedWorkoutType.Split(' ').First(),
            Duration = DateTime.Now - _workoutStart,
            CaloriesBurned = CurrentCalories,
            StartTime = _workoutStart,
        });
    }

    private void UpdateTracking()
    {
        var elapsed = DateTime.Now - _workoutStart;
        MainThread.BeginInvokeOnMainThread(() =>
        {
            ElapsedTime = $"{(int)elapsed.TotalMinutes:D2}:{elapsed.Seconds:D2}";
            CurrentCalories = (int)(elapsed.TotalMinutes * 8.5);
            CurrentSteps = (int)(elapsed.TotalMinutes * 130);
        });
    }

    private void LoadWorkoutHistory()
    {
        WorkoutHistory.Add(new WorkoutSession
        {
            Name = "Morning Run", Icon = "🏃",
            Duration = TimeSpan.FromMinutes(32), CaloriesBurned = 285,
            StartTime = DateTime.Today.AddHours(7)
        });
        WorkoutHistory.Add(new WorkoutSession
        {
            Name = "Strength", Icon = "💪",
            Duration = TimeSpan.FromMinutes(45), CaloriesBurned = 198,
            StartTime = DateTime.Today.AddDays(-1).AddHours(18)
        });
    }
}
