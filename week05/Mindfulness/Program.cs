/*
Author: Gabriel Nehemias Rengifo Krunfli
Excedding the requirements:
Exceeding the requirements:
I created a new activity for the program. The Gratitude Activity helps users develop a sense of 
gratitude by answering a question of their choice.
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        int option = 0;
        while (option <= 4)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflection activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Start gratitud activity");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");
            option = int.Parse(Console.ReadLine());

            if (option != 1 && option != 2 && option != 3 && option != 4 && option != 5)
            {
                while (option != 1 && option != 2 && option != 3 && option != 4 && option != 5)
                {
                    Console.WriteLine("Invalid option");
                    Console.WriteLine("Choice again: ");
                    option = int.Parse(Console.ReadLine());
                }

            }

            if (option == 1)
            {
                BreathingActivity a1 = new BreathingActivity("Breating", "This activity will help you relax by walking your through breathing in and out slowly. Clear your mind and focus on your breathing.");
                a1.Run();
            }
            else if (option == 2)
            {
                ReflectingActivity a2 = new ReflectingActivity("Reflecting", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other asoects of your life.");
                a2.Run();
            }

            else if (option == 3)
            {

                ListingActivity a3 = new ListingActivity("Listing", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.");
                a3.Run();
            }
            else if (option == 4)
            {

                GratitudeActivity a4 = new GratitudeActivity("Gratitud", "This activity will help you develop a sense of gratitude by reflecting on the people, experiences, and blessings that bring positivity and meaning to your life.");
                a4.Run();
            }
            else if (option == 5)
            {

                return;
            }


        }


    }
}