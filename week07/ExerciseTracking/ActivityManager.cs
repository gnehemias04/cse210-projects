using System;

class ActivityManager
{
    private List<Activity> _activities = new List<Activity>();
    public void Start()
    {
        RunningActivity running = new RunningActivity(30, DateTime.Parse("12/1/2026"), "Running", 10);

        CyclingActivity cycling = new CyclingActivity(10, DateTime.Parse("11/4/2026"), "Cycling", 40);

        SwimmingActivity swimming = new SwimmingActivity(15, DateTime.Parse("12/7/2026"), "Swimming", 17);

        _activities.Add(running);
        _activities.Add(cycling);
        _activities.Add(swimming);

        foreach (Activity activity in _activities)
        {
            Console.WriteLine(activity.GetSummary());
        }


    }
}