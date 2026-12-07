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

  private void CreateNewGoal()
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
        return; // Exit this menu
      default:
        Console.WriteLine("Invalid choice. Please try again.");
        break;
    }
  }

  private void ListGoals()
  {
    Console.Clear();
    Console.WriteLine("·······································································");
    Console.WriteLine(":                         2. List of Goals                            :");
    Console.WriteLine("·······································································\n");

    if (CheckIfGoalsExist())
    {
      return;
    }

    ShowListOfGoals();
    ShowScore();
    EnterToContinue();

  }

  private void SaveGoals()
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
    ShowSpinner(1);
    Console.WriteLine("File saved!");
    EnterToContinue();

    // estructura del archivo:
    // 1. 0 (score)
    // 2. SimpleGoal:Run a marathon|Run a marathon xyz|100|false
    // 3. EternalGoal:Run a marathon|Run a marathon xyz|100
    // 4. ChecklistGoal:Run a marathon|Run a marathon xyz|100|5|1|2
  }

  private void LoadGoals()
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

    // https://learn.microsoft.com/en-us/dotnet/api/system.io.file.exists?view=net-11.0

    if (File.Exists(filePath))
    {
      string[] lines = System.IO.File.ReadAllLines(filePath);
      if (lines.Length == 0)
      {
        Console.WriteLine("\nThe file is empty. No goals to load.");
        EnterToContinue();
        return;
      }

      _goals.Clear(); // Clear the current list of goals before loading new ones
      List<string> listOfLines = new List<string>();

      foreach (string line in lines)
      {
        // Console.WriteLine($"line: {line}");
        listOfLines.Add(line);
      }
      _score = int.Parse(listOfLines[0]);

      for (int i = 1; i < listOfLines.Count; i++)
      {

        // Console.WriteLine($"{listOfLines[i]}");

        string[] parts = listOfLines[i].Split("¨¨");
        // Console.WriteLine($"{parts[0]}/{parts[1]}/{parts[2]}");
        string goalType = parts[0];

        //parts[1] = Rest of data, for example: Run a marathon|Run a marathon xyz|100|false

        string[] dataParts = parts[1].Split("|");
        string shortName = dataParts[0];
        string description = dataParts[1];
        string points = dataParts[2];

        switch (goalType) //https://www.w3schools.com/cs/cs_switch.php
        {
          case "SimpleGoal":
            SimpleGoal simpleGoal = new SimpleGoal(shortName, description, points, bool.Parse(dataParts[3]));
            _goals.Add(simpleGoal);
            break;
          case "EternalGoal":
            EternalGoal eternalGoal = new EternalGoal(shortName, description, points);
            _goals.Add(eternalGoal);
            break;
          case "ChecklistGoal":
            ChecklistGoal checklistGoal = new ChecklistGoal(shortName, description, points, int.Parse(dataParts[3]), int.Parse(dataParts[4]), int.Parse(dataParts[5]));
            _goals.Add(checklistGoal);
            break;
          default:
            Console.WriteLine("Invalid line in the file. Goal type not recognized.");
            break;
        }
      }

      ShowSpinner(1);
      Console.WriteLine("File loaded!");
      EnterToContinue();
    }
    else
    {
      Console.WriteLine("\nThe file do not exists!. No goals to load.");
      EnterToContinue();
    }

  }

  private void RecordEvent()
  {
    Console.Clear();
    Console.WriteLine("·······································································");
    Console.WriteLine(":                          5. Record Event                            :");
    Console.WriteLine("·······································································\n");

    if (CheckIfGoalsExist())
    {
      return;
    }

    ShowListOfGoals();
    Console.Write("Which goal did you accomplish? ");

    int goalIndex = int.Parse(GoalManager.GetIntNumber(1)) - 1;

    if (goalIndex >= 0 && goalIndex < _goals.Count)
    {
      _score += int.Parse(_goals[goalIndex].RecordEvent());

    }
    else
    {
      Console.WriteLine("Invalid goal selection.");
    }
    ShowScore();
    EnterToContinue();
  }

  //functions added...

  private void ShowListOfGoals()
  {
    Console.WriteLine("The goals are:\n");
    int numberOfGoals = 1; ;

    foreach (Goal goal in _goals)
    {
      Console.WriteLine($"{numberOfGoals}. {goal.GetDetailsString()}");
      numberOfGoals++;
    }
    Console.WriteLine(" ");
  }

  private void EnterToContinue()
  {
    Console.CursorVisible = false; //https://learn.microsoft.com/en-us/dotnet/api/system.console.cursorvisible?view=net-11.0
    Console.Write("\nPress enter to return to the main menu...");
    Console.ReadLine();
    Console.CursorVisible = true; //https://learn.microsoft.com/en-us/dotnet/api/system.console.cursorvisible?view=net-11.0
  }


  private void ShowScore()
  {

    Console.WriteLine($"You have {_score.ToString()} points.\n");

  }

  private bool CheckIfGoalsExist()
  {
    if (_goals.Count == 0)
    {
      Console.WriteLine("There are no goals created or loaded yet.\n");
      EnterToContinue();
      return true;
    }
    else
    {
      return false;
    }

  }

  public static void ShowSpinner(int seconds)
  {
    //From week 05/Mindfulness/Activity.cs
    DateTime startTime = DateTime.Now;
    DateTime endTime = startTime.AddSeconds(seconds);

    List<string> spinText = new List<string> { "|", "/", "-", "\\" };
    Console.CursorVisible = false; //https://learn.microsoft.com/en-us/dotnet/api/system.console.cursorvisible?view=net-11.0
    int i = 0;
    do
    {
      // Console.Write($"- {seconds}");
      Console.Write(spinText[i]);
      Thread.Sleep(100);
      Console.Write("\b \b");
      i++;
      if (i >= spinText.Count)
      {
        i = 0;
      }
    } while (DateTime.Now < endTime);
    Console.CursorVisible = true;
  }

  public static string GetIntNumber(int min = 0)
  {
    int number = -1;
    while (!int.TryParse(Console.ReadLine(), out number) || number < min)
    {
      Console.Write("Invalid input. Please enter a positive integer number: "); //https://stackoverflow.com/questions/4804968/how-can-i-validate-console-input-as-integers
    }
    return number.ToString();
  }
}

