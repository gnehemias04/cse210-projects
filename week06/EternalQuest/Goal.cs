using System;

public class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public virtual void RecordEvent()
    {

        Console.WriteLine($"Congratulations! You have earned {_points} points!");
    }

    public virtual bool IsComplete()
    {
        return true;
    }
    public virtual string GetStringRepresentation()
    {
        return $"{_shortName},{_description},{_points}";
    }

    public virtual string GetDetails()
    {
        return $"{_shortName} ({_description})";
    }

    public virtual int GetPoints()
    {
        return _points;
    }
    public string GetName()
    {
        return _shortName;
    }

}