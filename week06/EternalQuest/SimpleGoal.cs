using System;

public class SimpleGoal : Goal
{
    private bool _isComplete = false;

    public SimpleGoal(string shortName, string description, int points) : base(shortName, description, points)
    { }
    public SimpleGoal(string shortName, string description, int points, string isComplete) : base(shortName, description, points)
    {
        if (isComplete == "True")
        {
            _isComplete = true;
        }
        else if (isComplete == "False")
        {
            _isComplete = false;
        }
    }

    public override void RecordEvent()
    {
        if (IsComplete() == false)
        {
            base.RecordEvent();
            _isComplete = true;
        }
        else
        {
            Console.WriteLine("This goal was already achived");
        }

    }
    public override bool IsComplete()
    {
        return _isComplete;
    }
    public override string GetStringRepresentation()
    {
        string complete;
        if (IsComplete())
        {
            complete = "True";
        }
        else
        {
            complete = "False";
        }
        return $"SimpleGoal:" + base.GetStringRepresentation() + $",{complete}";
    }

}
