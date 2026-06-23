using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitnessTracker.Models;
using System.Collections.ObjectModel;

namespace FitnessTracker.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    // ─── Today's Stats ───────────────────────────────────────────────
    [ObservableProperty] private int steps = 7842;
    [ObservableProperty] private int stepsGoal = 10000;
    [ObservableProperty] private int caloriesBurned = 423;
    [ObservableProperty] private int caloriesGoal = 600;
    [ObservableProperty] private int activeMinutes = 38;
    [ObservableProperty] private int activeMinutesGoal = 60;

    // ─── Progress (0.0 – 1.0) ────────────────────────────────────────
    [ObservableProperty] private double stepsProgress = 0.784;
    [ObservableProperty] private double caloriesProgress = 0.705;
    [ObservableProperty] private double activeProgress = 0.633;

    // ─── Heart Rate ──────────────────────────────────────────────────
    [ObservableProperty] private int heartRateCurrent = 72;
    [ObservableProperty] private int heartRateResting = 58;
    [ObservableProperty] private int heartRateMax = 185;

    // ─── Sleep ───────────────────────────────────────────────────────
    [ObservableProperty] private double sleepHours = 7.2;
    [ObservableProperty] private string sleepQuality = "Good";

    // ─── Distance ────────────────────────────────────────────────────
    [ObservableProperty] private double distanceKm = 5.8;

    // ─── Greeting ────────────────────────────────────────────────────
    [ObservableProperty] private string greeting = "Good Morning";
    [ObservableProperty] private string userName = "Alex";

    // ─── Weekly Chart Data ───────────────────────────────────────────
    public ObservableCollection<WeeklyBarData> WeeklyData { get; } = new();

    // ─── Recent Workouts ─────────────────────────────────────────────
    public ObservableCollection<WorkoutSession> RecentWorkouts { get; } = new();

    // ─── Arc Geometry Angles (degrees) ───────────────────────────────
    // These drive the Path arc rendering in the UI
    [ObservableProperty] private double stepsArcAngle = 282.0;     // 78.4% of 360
    [ObservableProperty] private double caloriesArcAngle = 253.8;  // 70.5% of 360
    [ObservableProperty] private double activeArcAngle = 227.9;    // 63.3% of 360

    public DashboardViewModel()
    {
        SetGreeting();
        LoadWeeklyData();
        LoadRecentWorkouts();
    }

    private void SetGreeting()
    {
        var hour = DateTime.Now.Hour;
        Greeting = hour switch
        {
            < 12 => "Good Morning",
            < 17 => "Good Afternoon",
            _ => "Good Evening"
        };
    }

    private void LoadWeeklyData()
    {
        var raw = new[] { 6200, 9100, 7400, 10200, 8300, 7842, 0 };
        var days = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        var maxVal = raw.Max() == 0 ? 10000 : raw.Max();
        var todayIndex = ((int)DateTime.Today.DayOfWeek + 6) % 7; // Mon=0

        for (int i = 0; i < 7; i++)
        {
            WeeklyData.Add(new WeeklyBarData
            {
                DayLabel = days[i],
                Steps = raw[i],
                IsToday = i == todayIndex,
                NormalizedHeight = raw[i] == 0 ? 0.05 : (double)raw[i] / maxVal
            });
        }
    }

    private void LoadRecentWorkouts()
    {
        RecentWorkouts.Add(new WorkoutSession
        {
            Name = "Morning Run",
            Icon = "🏃",
            Duration = TimeSpan.FromMinutes(32),
            CaloriesBurned = 285,
            StartTime = DateTime.Today.AddHours(7),
            Type = WorkoutType.Running
        });
        RecentWorkouts.Add(new WorkoutSession
        {
            Name = "Strength Training",
            Icon = "💪",
            Duration = TimeSpan.FromMinutes(45),
            CaloriesBurned = 198,
            StartTime = DateTime.Today.AddDays(-1).AddHours(18),
            Type = WorkoutType.Strength
        });
        RecentWorkouts.Add(new WorkoutSession
        {
            Name = "Evening Yoga",
            Icon = "🧘",
            Duration = TimeSpan.FromMinutes(25),
            CaloriesBurned = 87,
            StartTime = DateTime.Today.AddDays(-1).AddHours(20),
            Type = WorkoutType.Yoga
        });
    }

    [RelayCommand]
    private void RefreshStats()
    {
        // In production: fetch from HealthKit / Google Fit
        OnPropertyChanged(nameof(Steps));
    }
}
