using System;

class CyclingActivity : Activity
{
    private float _speed;

    public CyclingActivity(int minutes, DateTime date, string activityName, float speed) : base(minutes, date, activityName)
    {
        _speed = speed;
    }

    public override float GetDistance()
    {

        return GetSpeed() * GetMinutes() / 60;
    }
    public override float GetSpeed()
    {
        return _speed;
    }
    public override float GetPace()
    {
        return 60 / GetSpeed();
    }
}