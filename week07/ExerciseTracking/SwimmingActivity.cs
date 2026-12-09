using System;

class SwimmingActivity : Activity
{
    private int _swimmingLaps;

    public SwimmingActivity(int minutes, DateTime date, string activityName, int swimmingLaps) : base(minutes, date, activityName)
    {
        _swimmingLaps = swimmingLaps;
    }

    public override float GetDistance()
    {
        return _swimmingLaps * 50f / 1000f * 0.62f;
    }
    public override float GetSpeed()
    {
        return (GetDistance() / GetMinutes() * 60);
    }
    public override float GetPace()
    {
        return 60 / GetSpeed();
    }
}