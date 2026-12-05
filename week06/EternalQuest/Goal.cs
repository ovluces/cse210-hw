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
    _points = GoalManager.GetIntNumber();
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

  public virtual string GetPoints()
  {
    return _points;
  }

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
    string isComplete = " ";
    if (IsComplete())
    {
      isComplete = "X";
    }
    return $"[{isComplete}] {_shortName} ({_description}) | {_points} points";
    //[ ] Run a marathon (Run a full marathon in under 4 hours)
    // return $"[ ] {_shortName} ({_description}) | {_points} points";
    // return $"{_shortName} ({_description}) | {_points} points";
  }

  public virtual string GetStringRepresentation()
  {
    return $"{_shortName}|{_description}|{_points}"; ;
  }





}