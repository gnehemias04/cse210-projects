/*
Author: Gabriel Nehemias Rengifo Krunfli
Excedding the requirements:
I created a subclass for Goal called TimeLimitedGoal()
this class can create a goal thar have a deadline and just can be
achived if the deadline was not reached.
*/

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager goal = new GoalManager();
        goal.Start();
    }
}