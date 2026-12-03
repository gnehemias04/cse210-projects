using System;

class ReflectingActivity : Activity
{
    private List<string> _prompts = new List<string>();
    private List<string> _questions = new List<string>();

    public ReflectingActivity(string name, string description) : base(name, description)
    {
        //adding prompts
        _prompts.Add("Think of a time when you stood up for someone else.");
        _prompts.Add("Think of a time when you did something really difficult.");
        _prompts.Add("Think of a time when you helped someone in need. ");
        _prompts.Add("Think of a time when you did something truly selfless.");

        //adding questions
        _questions.Add("Why was this experience meaningful to you?");
        _questions.Add("How did you get started?");
        _questions.Add("How did you feel when it was complete?");
        _questions.Add("What made this time different than other times when you were not as successful?");
        _questions.Add("What is your favorite thing about this experience?");
        _questions.Add("What could you learn from this experience that applies to other situations?");
        _questions.Add("What did you learn about yourself through this experience?");
        _questions.Add("How can you keep this experience in mind in the future?");

    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(5);
        DisplayPrompt();
        DisplayQuestions();
        DisplayEndingMessage();
        ShowSpinner(5);
    }
    public string GetRandomPrompt()
    {
        Random randomGenerator = new Random();
        int indexRandom = randomGenerator.Next(0, _prompts.Count);

        string prompt;
        prompt = _prompts[indexRandom];
        return prompt;
    }
    public string GetRandomQuestion()
    {

        Random randomGenerator = new Random();
        int indexRandom = randomGenerator.Next(0, _questions.Count);

        string question;
        question = _questions[indexRandom];
        return question;
    }
    public void DisplayPrompt()
    {
        Console.WriteLine("\nConsider the following prompt:\n");
        Console.WriteLine(GetRandomPrompt());
        Console.WriteLine("\nWhen you have somthing in mind, press enter to continue");
        Console.ReadLine();
        Console.WriteLine("Now ponder on each of the following questions as they related to this experinece.");
        Console.Write("You may begin in: ");
        ShowCountDown(5);

    }
    public void DisplayQuestions()
    {
        Console.Clear();
        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(GetDuration());


        while (DateTime.Now < endTime)
        {
            Console.WriteLine(GetRandomQuestion());
            ShowSpinner(10);
            Console.WriteLine("");
        }

    }



}