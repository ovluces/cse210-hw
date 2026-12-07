using System;
using System.Diagnostics.Contracts;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("Hello World! This is the ExerciseTracking Project.\n");

        // For each activity, they do not want to store this information, but they would like to be able to get following information(by calculation if it is not stored directly):

        //     The distance
        //     The speed(miles per hour or kilometers per hour)
        //     The pace(minutes per mile or minutes per kilometer)

        //     A summary in the form of:
        //         03 Nov 2022 Running(30 min) - Distance 3.0 miles, Speed 6.0 mph, Pace: 10.0 min per mile
        //         03 Nov 2022 Running(30 min): Distance 4.8 km, Speed: 9.7 kph, Pace: 6.25 min per km

        // You may choose if your program uses miles or kilometers(you do not need to handle both). In either case the length of a lap in the lap pool is 50 meters.

        //         Once you have the classes in place, write a program that creates at least one activity of each type. Put each of these activities in the same list.Then iterate through this list and call the GetSummary method on each item and display the results.

        // In addition, your program must:

        //     Use inheritance to avoid duplicating shared attributes and methods.
        //     Use method overriding for the calculation methods.
        //     Follow the principles of encapsulation, making sure each member variable is private.

        RunningActivity runningActivity = new RunningActivity("03 Nov 2022", 30, 4.8);

        Console.WriteLine("Ej. 03 Nov 2022 Running (30 min): Distance 4.8 km, Speed: 9.7 kph, Pace: 6.25 min per km");
        Console.WriteLine($"--. {runningActivity.GetSummary()}\n");

        RunningActivity runningActivity2 = new RunningActivity("07 Dic 2026", 50, 120);

        Console.WriteLine("Ej. 07 Dic 2026 Running (50 min): Distance 120 km, Speed: 144 kph, Pace: 0.416666667 min per km");
        Console.WriteLine($"--. {runningActivity2.GetSummary()}\n");

        CyclingActivity cyclingActivity = new CyclingActivity("08 Dic 2026", 100, 20);

        Console.WriteLine("Ej. 08 Dic 2026 Cycling (100 min): Distance X km, Speed: 20 kph, Pace: X min per km");
        Console.WriteLine($"--. {cyclingActivity.GetSummary()}\n");


        SwimmingActivity swimmingActivity = new SwimmingActivity("08 Dic 2026", 100, 20);

        Console.WriteLine("Ej. 08 Dic 2026 swimming (100 min): Distance X km, Speed: 20 kph, Pace: X min per km");
        Console.WriteLine($"--. {swimmingActivity.GetSummary()}\n");
        //Falta  formateo, Put each of these activities in the same list. Then iterate through this list and call the GetSummary method on each item and display the results.

    }
}