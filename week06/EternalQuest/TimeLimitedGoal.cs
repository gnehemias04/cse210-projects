using System;

public class TimeLimitedGoal : Goal
{
    private bool _isComplete = false;
    private DateTime _deadline;
    private DateTime _date = DateTime.Today;


    public TimeLimitedGoal(string shortName, string description, int points, DateTime deadline) : base(shortName, description, points)
    {
        _deadline = deadline;
    }
    public TimeLimitedGoal(string shortName, string description, int points, DateTime deadline, string isComplete) : base(shortName, description, points)
    {
        if (isComplete == "True")
        {
            _isComplete = true;
        }
        else if (isComplete == "False")
        {
            _isComplete = false;
        }
        _deadline = deadline;
    }

    public override void RecordEvent()
    {
        if (_date > _deadline)
        {
            Console.WriteLine("The deadline has been reached.");
        }
        else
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
        return $"TimeLimitedGoal:" + base.GetStringRepresentation() + $",{complete},{_deadline}";
    }

    public override string GetDetails()
    {
        return base.GetDetails() + $" -- {_deadline}";
    }

}
