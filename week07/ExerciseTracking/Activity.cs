using System;

public abstract class Activity
{
    private int _minutes;
    private string _activityName;
    private DateTime _date;

    public Activity(int minutes, DateTime date, string activityName)
    {
        _minutes = minutes;
        _activityName = activityName;
        _date = date;
    }
    public abstract float GetDistance();
    public abstract float GetSpeed();
    public abstract float GetPace();
    public int GetMinutes()
    {
        return _minutes;
    }
    public string GetSummary()
    {
        return $"{_date} {_activityName} ({_minutes} min) - Distance {GetDistance():F2} miles, Speed {GetSpeed():F2} mph, Pace {GetPace():F2} min per mile.";
    }



}