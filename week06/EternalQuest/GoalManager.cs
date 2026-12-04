public class GoalManager
{
  private List<Goal> _goals = new List<Goal>();
  private int _score = 0;

  public GoalManager(List<Goal> goals, int score)
  {
    _goals = goals;
    _score = score;
  }

  public void Start()
  {
    string respuesta = "";
    do
    {
      Console.Clear();
      Console.WriteLine("·······································································");
      Console.WriteLine(":                         EternalQuest Game                           :");
      Console.WriteLine("·······································································\n");
      ShowScore();
      Console.WriteLine("Menu Options:");
      Console.WriteLine("1. Create New Goal");
      Console.WriteLine("2. List Goals");
      Console.WriteLine("3. Save Goals");
      Console.WriteLine("4. Load Goals");
      Console.WriteLine("5. Record Event");
      Console.WriteLine("6. Exit\n");
      Console.Write("Select a choice from the menu (1-6): ");

      respuesta = Console.ReadLine();
      switch (respuesta) //https://www.w3schools.com/cs/cs_switch.php
      {
        case "1":
          CreateNewGoal();
          break;
        case "2":
          ListGoals();
          break;
        case "3":
          SaveGoals();
          break;
        case "4":
          LoadGoals();
          break;
        case "5":
          RecordEvent();
          break;
        case "6":
          return; // Exit the program
        default:
          Console.WriteLine("Invalid choice. Please try again.");
          break;
      }
    } while (respuesta != "6");

  }

  public void CreateNewGoal()
  {
    string respuesta = "";

    do
    {
      Console.Clear();
      Console.WriteLine("·······································································");
      Console.WriteLine(":                         1. Create New Goal                           :");
      Console.WriteLine("·······································································\n");
      Console.WriteLine("The types of Goals are:\n");
      Console.WriteLine("1. Simple Goal.");
      Console.WriteLine("   A goal that can be completed once.\n");
      Console.WriteLine("2. Eternal Goal.");
      Console.WriteLine("   A goal that can be completed several times.\n");
      Console.WriteLine("3. Checklist Goal.");
      Console.WriteLine("   A goal that has multiple steps to complete, when all steps are completed, get extra bonus points.\n");
      Console.WriteLine("4. Return without creating a goal...\n");
      Console.Write("Which type of goal would you like to create? (1-4): ");

      respuesta = Console.ReadLine();
    } while (respuesta != "1" && respuesta != "2" && respuesta != "3" && respuesta != "4");
    switch (respuesta) //https://www.w3schools.com/cs/cs_switch.php
    {
      case "1":
        SimpleGoal simpleGoal = new SimpleGoal();
        _goals.Add(simpleGoal);
        break;
      case "2":
        EternalGoal eternalGoal = new EternalGoal();
        _goals.Add(eternalGoal);
        break;
      case "3":
        ChecklistGoal checklistGoal = new ChecklistGoal();
        _goals.Add(checklistGoal);
        break;
      case "4":
        return; // Exit the program
      default:
        Console.WriteLine("Invalid choice. Please try again.");
        break;
    }
  }

  public void ListGoals()
  {
    Console.Clear();
    Console.WriteLine("·······································································");
    Console.WriteLine(":                         2. List of Goals                            :");
    Console.WriteLine("·······································································\n");

    if (CheckIfGoalsExist())
    {
      return;
    }

    Console.WriteLine("The goals are:\n");
    int numberOfGoals = 1; ;

    foreach (Goal goal in _goals)
    {
      Console.WriteLine($"{numberOfGoals}. {goal.GetDetailsString()}");
      numberOfGoals++;
    }
    Console.WriteLine(" ");
    ShowScore();
    EnterToContinue();

  }

  public void SaveGoals()
  {
    Console.Clear();
    Console.WriteLine("·······································································");
    Console.WriteLine(":                          3. Save Goals                              :");
    Console.WriteLine("·······································································\n");

    if (CheckIfGoalsExist())
    {
      return;
    }

    Console.Write("What is the filename for the goal file? [goals.txt] ");
    string fileName = Console.ReadLine();
    if (fileName == "")
    {
      Console.Write("Saving to default file: goals.txt...");
      fileName = "goals.txt";
    }
    else
    {
      Console.Write($"Saving to file: {fileName}...");
    }

    _goals[0].ShowSpinner(1);

    fileName = "../../../" + fileName;

    string folder = AppDomain.CurrentDomain.BaseDirectory;
    string filePath = Path.Combine(folder, fileName);
    using (StreamWriter outputFile = new StreamWriter(filePath))
    {
      outputFile.WriteLine(_score);
      foreach (Goal goal in _goals)
      {
        outputFile.WriteLine(goal.GetStringRepresentation());
      }
    }
    // Console.WriteLine("File saved!");
    // Console.WriteLine(" ");

    // estructura del archivo:
    // 1. 0 (score)
    // 2. SimpleGoal:Run a marathon|Run a marathon xyz|100|false
    // 3. EternalGoal:Run a marathon|Run a marathon xyz|100
    // 4. ChecklistGoal:Run a marathon|Run a marathon xyz|100|5|1|2
  }

  public void LoadGoals()
  {
    Console.Clear();
    Console.WriteLine("·······································································");
    Console.WriteLine(":                          4. Load Goals                              :");
    Console.WriteLine("·······································································\n");
    Console.Write("What is the filename for the goal file? [goals.txt] ");
    string fileName = Console.ReadLine();
    if (fileName == "")
    {
      Console.Write("Loading from default file: goals.txt...");
      fileName = "goals.txt";
    }
    else
    {
      Console.Write($"Loading from file: {fileName}...");
    }

    fileName = "../../../" + fileName;
    string folder = AppDomain.CurrentDomain.BaseDirectory;
    string filePath = Path.Combine(folder, fileName);

    List<string> listOfLines = new List<string>();
    string[] lines = System.IO.File.ReadAllLines(filePath);
    foreach (string line in lines)
    {
      // Console.WriteLine($"line: {line}");
      listOfLines.Add(line);
    }
    _score = int.Parse(listOfLines[0]);

    for (int i = 1; i < listOfLines.Count; i++)
    {

      Console.WriteLine($"{listOfLines[i]}");

    }

    EnterToContinue();



  }

  public void RecordEvent()
  {
    Console.WriteLine("The goals are:");
    //lista de goals:
    foreach (Goal goal in _goals)
    {
      Console.WriteLine(goal.GetDetailsString());
    }
    Console.Write("Which goal did you accomplish? ");
    // int goalIndex = int.Parse(Console.ReadLine()) - 1;

    // if (goalIndex >= 0 && goalIndex < _goals.Count)
    // {

    // ----------- Console.WriteLine($"Congratulations! You have earned {points} points!");
    // ----------- Console.WriteLine($"You have now {score} points!");

    //   Goal selectedGoal = _goals[goalIndex];
    //   selectedGoal.RecordEvent();
    //   _score += int.Parse(selectedGoal.GetStringRepresentation().Split('|')[2]);
    // }
    // else
    // {
    //   Console.WriteLine("Invalid goal selection.");
    // }
    EnterToContinue();
  }

  public void EnterToContinue()
  {
    //cosa para ocultar el cursor Console.CursorVisible = false; //https://learn.microsoft.com/en-us/dotnet/api/system.console.cursorvisible?view=net-11.0
    Console.Write("\nPress enter to return to the main menu...");
    Console.ReadLine();
  }


  public void ShowScore()
  {

    Console.WriteLine($"You have {_score} points.\n");

  }

  public bool CheckIfGoalsExist()
  {
    if (_goals.Count == 0)
    {
      Console.WriteLine("There are no goals created yet.\n");
      EnterToContinue();
      return true;
    }
    else
    {
      return false;
    }

  }
}

