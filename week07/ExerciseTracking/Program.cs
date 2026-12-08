using System;
using System.Diagnostics.Contracts;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("···························································································");
        Console.WriteLine(":                                 ExerciseTracking Project                                :");
        Console.WriteLine("···························································································\n");

        List<Activity> activities = new List<Activity>();
        RunningActivity runningActivity = new RunningActivity("03 Nov 2022", 15, 3.8);
        CyclingActivity cyclingActivity = new CyclingActivity("08 Dic 2026", 30, 10);
        SwimmingActivity swimmingActivity = new SwimmingActivity("08 Dic 2026", 30, 40);
        RunningActivity runningActivity2 = new RunningActivity("08 Dic 2026", 25, 5.21);

        activities.Add(runningActivity);
        activities.Add(cyclingActivity);
        activities.Add(swimmingActivity);
        activities.Add(runningActivity2);

        foreach (Activity activity in activities)
        {
            Console.WriteLine($"-- {activity.GetSummary()}");
        }
        Console.WriteLine("\n···························································································\n");

    }
}