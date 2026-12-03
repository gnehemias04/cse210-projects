using System;

class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts = new List<string>();

    public ListingActivity(string name, string description) : base(name, description)
    {
        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths of yours?");
        _prompts.Add("Who are people that you have helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("Who are some of your personal heroes?");
    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(5);
        GetRandomPrompt();
        Console.WriteLine("You may begin in:");
        ShowCountDown(5);
        GetListFromUser();
        Console.WriteLine($"You listed {_count} items!\n");
        DisplayEndingMessage();
        ShowSpinner(5);

    }
    public void GetRandomPrompt()
    {
        Random randomGenerator = new Random();
        int indexRandom = randomGenerator.Next(0, _prompts.Count);

        string prompt;
        prompt = _prompts[indexRandom];
        Console.WriteLine("List as many responses you can to the following prompt:");
        Console.WriteLine($" --- {prompt} ---");
        return;
    }

    public List<string> GetListFromUser()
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