using System;

class RunningActivity : Activity
{
    private float _distance;

    public RunningActivity(int minutes, DateTime date, string activityName, float distance) : base(minutes, date, activityName)
    {
        _distance = distance;
    }

    public override float GetDistance()
    {
        return _distance;
    }
    public override float GetSpeed()
    {
        return ((GetDistance() / GetMinutes()) * 60);
    }
    public override float GetPace()
    {
        return GetMinutes() / GetDistance();
    }
}