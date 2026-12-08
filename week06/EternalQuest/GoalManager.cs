using System;
using System.ComponentModel;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public GoalManager() { }

    public void Start()
    {
        string option = "";
        while (option != "6")
        {
            Console.WriteLine($"You have {_score} points.\n");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.WriteLine("Select a choice from the menu: ");
            option = Console.ReadLine();

            if (option == "1")
            {
                CreateGoal();
            }
            else if (option == "2")
            {
                ListGoalDetails();
            }
            else if (option == "3")
            {
                SaveGoals();
            }
            else if (option == "4")
            {
                LoadGoals();
            }
            else if (option == "5")
            {
                RecordEvent();
            }
            else if (option == "6")
            {
                return;
            }

            else
            {
                Console.WriteLine("\nInvalid input.");
                Console.WriteLine("Choose again.");
            }
        }
    }

    public void DisplayPlayerInfo() { }

    public void ListGoalNames() { }

    public void ListGoalDetails()
    {
        int i = 0;
        int points = 0;
        Console.WriteLine("The goals are: ");


        foreach (Goal goal in _goals)
        {

            i++;
            if (goal.IsComplete())
            {
                Console.WriteLine($"{i}. [x] {goal.GetDetails()}");
            }
            else
            {
                Console.WriteLine($"{i}. [ ] {goal.GetDetails()}");
            }

        }

        Console.WriteLine($"You have {points} points. ");

    }
    public void CreateGoal()
    {
        string name;
        string description;
        int points;
        int target;
        int bonus;
        DateTime date;
        string option = "";

        Console.WriteLine("\nThe types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Time limited Goal");
        Console.WriteLine("Which type of goal would you like to create? ");
        option = Console.ReadLine();
        if (option == "1")
        {
            Console.WriteLine("What is the name of you goal? ");
            name = Console.ReadLine();
            Console.WriteLine("What is a short description of it? ");
            description = Console.ReadLine();
            Console.WriteLine("What is the amount of points associated with this goal? ");
            points = int.Parse(Console.ReadLine());
            SimpleGoal simpleGoal = new SimpleGoal(name, description, points);
            _goals.Add(simpleGoal);

        }
        else if (option == "2")
        {
            Console.WriteLine("What is the name of you goal? ");
            name = Console.ReadLine();
            Console.WriteLine("What is a short description of it? ");
            description = Console.ReadLine();
            Console.WriteLine("What is the amount of points associated with this goal? ");
            points = int.Parse(Console.ReadLine());
            EternalGoal eternalGoal = new EternalGoal(name, description, points);
            _goals.Add(eternalGoal);
        }
        else if (option == "3")
        {
            Console.WriteLine("What is the name of you goal? ");
            name = Console.ReadLine();
            Console.WriteLine("What is a short description of it? ");
            description = Console.ReadLine();
            Console.WriteLine("What is the amount of points associated with this goal? ");
            points = int.Parse(Console.ReadLine());
            Console.WriteLine("How many times does this goal need to be acomplished for a bonus? ");
            target = int.Parse(Console.ReadLine());
            Console.WriteLine("What is the bonus for accomplishing? it that many times? ");
            bonus = int.Parse(Console.ReadLine());
            ChecklistGoal checklistGoal = new ChecklistGoal(name, description, points, target, bonus);
            _goals.Add(checklistGoal);
        }
        else if (option == "4")
        {
            Console.WriteLine("What is the name of you goal? ");
            name = Console.ReadLine();
            Console.WriteLine("What is a short description of it? ");
            description = Console.ReadLine();
            Console.WriteLine("What is the amount of points associated with this goal? ");
            points = int.Parse(Console.ReadLine());
            Console.WriteLine("What is the deadline for this goal? ");
            date = DateTime.Parse(Console.ReadLine());
            TimeLimitedGoal timeLimitedGoal = new TimeLimitedGoal(name, description, points, date);
            _goals.Add(timeLimitedGoal);
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }
    }
    public void RecordEvent()
    {
        int i = 0;
        string option;
        Console.WriteLine("The goals are: ");
        foreach (Goal goal in _goals)
        {

            i++;
            Console.WriteLine($"  {i}. {goal.GetName()}");
        }
        Console.WriteLine("Which goal did you accomplish? ");
        option = Console.ReadLine();
        if (int.Parse(option) <= _goals.Count())
        {
            if (_goals[int.Parse(option) - 1].IsComplete() == false)
            {
                _goals[int.Parse(option) - 1].RecordEvent();
                _score = _score + _goals[int.Parse(option) - 1].GetPoints();

            }
            else
            {
                Console.WriteLine("This Goal was already achivied");
            }

        }
        else
        {
            Console.WriteLine("Invalid input. ");
        }

    }
    public void SaveGoals()
    {
        string filename;
        Console.WriteLine("What is the filename fot the goal file? ");
        filename = Console.ReadLine();
        using (StreamWriter outputFile = new StreamWriter(filename))
        {

            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }

        }


    }
    public void LoadGoals()
    {
        string filename;
        Console.WriteLine("What is the filename for the goal file? ");
        filename = Console.ReadLine();

        if (File.Exists(filename))
        {


            _goals.Clear();
            string[] lines = System.IO.File.ReadAllLines(filename);
            _score = int.Parse(lines[0]);


            for (int i = 1; i < lines.Count(); i++)
            {
                string[] parts = lines[i].Split(",");
                string[] goalType = parts[0].Split(":");

                if (goalType[0] == "SimpleGoal")
                {
                    SimpleGoal simpleGoal = new SimpleGoal(goalType[1], parts[1], int.Parse(parts[2]), parts[3]);
                    _goals.Add(simpleGoal);


                }
                else if (goalType[0] == "EternalGoal")
                {
                    EternalGoal eternalGoal = new EternalGoal(goalType[1], parts[1], int.Parse(parts[2]));
                    _goals.Add(eternalGoal);

                }
                else if (goalType[0] == "ChecklistGoal")
                {
                    ChecklistGoal checklistGoal = new ChecklistGoal(goalType[1], parts[1], int.Parse(parts[2]), int.Parse(parts[4]), int.Parse(parts[3]), int.Parse(parts[5]));
                    _goals.Add(checklistGoal);

                }


            }

        }
        else
        {
            Console.WriteLine("The file doesn't exist.");
        }
    }


}