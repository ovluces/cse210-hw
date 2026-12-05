using System;

class Program
{
    static void Main(string[] args)
    {
        //Showing Creativity and Exceeding Requirements
        // 1. Implemented some functions, this way avoiding code repetition and making the code more organized:
        //    ShowSpinner(), from week 05.
        //    ShowScore(), for showing the current score, used in the main menu and after recording an event.
        //    ShowListOfGoals(), for showing the list of goals, used in the main menu and after recording an event.
        //    GetIntNumber(), for checking if the user input is an integer number.
        //    CheckIfGoalsExist(), for prevent list or save if there are no goals in the list.
        //    EnterToContinue(), for pausing the program until the user presses enter.
        // 2. Implemented some features: 
        //    Check if the goal have already completed, prevent for adding extra points if the goal is already completed.
        //    When asking for name of file to load or save, pressing enter without typing a name will use the default name "goals.txt".

        Console.Clear();
        Console.WriteLine("Hello World! This is the EternalQuest Project.");
        GoalManager goalManager = new GoalManager(new List<Goal>(), 0);
        goalManager.Start();
    }
}