using System;

class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description) : base(name, description)
    {

    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(5);
        List<string> breath = new List<string>();
        breath.Add("Breath in...");
        breath.Add("Breath out...");

        DateTime startTime = DateTime.Now;
        DateTime endTime = startTime.AddSeconds(GetDuration());

        int i = 0;

        while (DateTime.Now < endTime)
        {
            String s = breath[i];
            if (breath[i] == "Breath in...")
            {
                Console.Write(s);
                ShowCountDown(3);
            }
            else
            {
                Console.Write(s);
                ShowCountDown(5);
            }

            i++;
            if (i >= breath.Count)
            {
                Console.WriteLine("");
                i = 0;
            }

        }

        DisplayEndingMessage();

    }
}