using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted = 0;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string shortName, string description, int points, int target, int bonus) : base(shortName, description, points)
    {
        _target = target;
        _bonus = bonus;
    }
    public ChecklistGoal(string shortName, string description, int points, int target, int bonus, int amountCompleted) : base(shortName, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int GetPoints()
    {
        if (_amountCompleted < _target)
        {
            return base.GetPoints();
        }
        else if (_amountCompleted == _target)
        {
            return base.GetPoints() + _bonus;
        }
        else
        {
            return 0;
        }
    }
    public override void RecordEvent()
    {
        if (_amountCompleted < _target - 1)
        {
            base.RecordEvent();
            _amountCompleted = _amountCompleted + 1;
        }
        else if (_amountCompleted == _target - 1)
        {
            base.RecordEvent();
            _amountCompleted = _amountCompleted + 1;


        }
        else
        {
            Console.WriteLine("This goal was already achivied");
        }



    }
    public override bool IsComplete()
    {
        if (_amountCompleted == _target)
        {
            return true;
        }
        else
        {
            return false;
        }

    }
    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:" + base.GetStringRepresentation() + $",{_bonus},{_target},{_amountCompleted}";
    }

    public override string GetDetails()
    {
        return base.GetDetails() + $" -- Currently completed {_amountCompleted}/{_target}";
    }

}
