public class Goal
{
  private string _shortName;
  private string _description;
  private string _points;


  public Goal()
  {
    Console.Write("Whats is the name of your goal? ");
    _shortName = Console.ReadLine();
    Console.Write("What is a short description of it? ");
    _description = Console.ReadLine();
    Console.Write("What is the amount of points associated with this goal (integer)? ");
    // _points = Console.ReadLine();
    _points = GetIntNumber();
  }

  public Goal(string name, string description, string points)
  {
    _shortName = name;
    _description = description;
    _points = points;
  }

  // public string GetName()
  // {
  //   return _shortName;
  // }

  // public string GetDescription()
  // {
  //   return _description;
  // }

  // public string GetPoints()
  // {
  //   return _points;
  // }

  public virtual void RecordEvent()
  {
    Console.WriteLine($"Congratulations! You have earned {_points} points!");
  }

  public virtual bool IsComplete()
  {
    return false;
  }

  public virtual string GetDetailsString()
  {
    //[ ] Run a marathon (Run a full marathon in under 4 hours)
    return $"[ ] {_shortName} ({_description}) | {_points} points";
  }

  public virtual string GetStringRepresentation()
  {
    return $"{_shortName}|{_description}|{_points}"; ;
  }

  public string GetIntNumber()
  {
    int number = -1;
    while (!int.TryParse(Console.ReadLine(), out number) || number < 0)
    {
      Console.Write("Invalid input. Please enter a positive integer number: "); //https://stackoverflow.com/questions/4804968/how-can-i-validate-console-input-as-integers
    }
    return number.ToString();
  }

  public void ShowSpinner(int seconds)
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

}