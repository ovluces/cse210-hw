using System;

class Program
{
    static void Main(string[] args)
    {
        //Showing Creativity and Exceeding Requirements
        // 1. Implemented some functions:
        //    ShowSpinner(), from week 05.
        //    GetIntNumber(), for checking if the user input is an integer number.
        //    CheckIfGoalsExist(), for prevent list or save if there are no goals in the list.
        //    EnterToContinue(), for pausing the program until the user presses enter.
        //    

        Console.Clear();
        Console.WriteLine("Hello World! This is the EternalQuest Project.");
        GoalManager goalManager = new GoalManager(new List<Goal>(), 0);
        goalManager.Start();
    }
}