using System;

class GratitudeActivity : Activity
{
    private int _count;
    private string _question;
    private List<string> _gratitudeQuestions = new List<string>();

    public GratitudeActivity(string name, string description) : base(name, description)
    {
        _gratitudeQuestions.Add("1. What are three things you are grateful for today?");
        _gratitudeQuestions.Add("2. Who has made a positive difference in your life ?");
        _gratitudeQuestions.Add("3. What is something beautiful you experienced recently ?");
        _gratitudeQuestions.Add("4. What is one opportunity you are grateful to have ?");
        _gratitudeQuestions.Add("5. What is something about yourself that you appreciate ?");
        _gratitudeQuestions.Add("6. What is a challenge you faced that taught you something valuable ?");

    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(5);
        ShowQuestions();
        GetChoosenQuestion();
        Console.WriteLine($"\n{_question}\n");
        Console.WriteLine("You may begin in:");
        ShowCountDown(5);
        GetResponsesFromUser();
        Console.WriteLine($"You listed {_count} responses!\n");
        DisplayEndingMessage();
        ShowSpinner(5);

    }

    public void ShowQuestions()
    {
        foreach (string question in _gratitudeQuestions)
        {
            Console.WriteLine(question);
        }
        return;
    }

    public string GetChoosenQuestion()
    {
        int option;

        Console.WriteLine("Choose one question (1-6): ");
        option = int.Parse(Console.ReadLine());
        if (option != 1 && option != 2 && option != 3 && option != 4 && option != 5 && option != 6)
        {
            while (option != 1 && option != 2 && option != 3 && option != 4 && option != 5 && option != 6)
            {
                Console.WriteLine("Invalid option");
                Console.WriteLine("Choice again: ");
                option = int.Parse(Console.ReadLine());
            }

        }
        _question = _gratitudeQuestions[option - 1];
        return _question;
    }

    public List<string> GetResponsesFromUser()
    {
        List<string> responses = new List<string>();
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            responses.Add(Console.ReadLine());
        }
        _count = responses.Count;
        return responses;
    }
}