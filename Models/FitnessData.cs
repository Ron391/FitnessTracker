namespace FitnessTracker.Models;

/// <summary>
/// Daily fitness summary data
/// </summary>
public class DailyStats
{
    public DateTime Date { get; set; } = DateTime.Today;

    // Step tracking
    public int Steps { get; set; }
    public int StepsGoal { get; set; } = 10000;
    public double StepsProgress => Math.Min((double)Steps / StepsGoal, 1.0);

    // Calorie tracking
    public int CaloriesBurned { get; set; }
    public int CaloriesGoal { get; set; } = 600;
    public double CaloriesProgress => Math.Min((double)CaloriesBurned / CaloriesGoal, 1.0);

    // Active minutes
    public int ActiveMinutes { get; set; }
    public int ActiveMinutesGoal { get; set; } = 60;
    public double ActiveMinutesProgress => Math.Min((double)ActiveMinutes / ActiveMinutesGoal, 1.0);

    // Heart rate
    public int HeartRateCurrent { get; set; }
    public int HeartRateResting { get; set; }
    public int HeartRateMax { get; set; }

    // Sleep
    public double SleepHours { get; set; }
    public double SleepGoal { get; set; } = 8.0;

    // Distance
    public double DistanceKm { get; set; }
}

/// <summary>
/// Weekly step data for chart display
/// </summary>
public class WeeklyBarData
{
    public string DayLabel { get; set; } = string.Empty;
    public int Steps { get; set; }
    public bool IsToday { get; set; }
    public double NormalizedHeight { get; set; }
}

/// <summary>
/// Workout session record
/// </summary>
public class WorkoutSession
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = "🏃";
    public TimeSpan Duration { get; set; }
    public int CaloriesBurned { get; set; }
    public DateTime StartTime { get; set; }
    public WorkoutType Type { get; set; }
    public string DurationFormatted => $"{(int)Duration.TotalMinutes}m";
}

public enum WorkoutType
{
    Running,
    Cycling,
    Strength,
    Yoga,
    Swimming,
    HIIT
}
