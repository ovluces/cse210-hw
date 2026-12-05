public class ChecklistGoal : Goal
{
  private int _amountCompleted = 0;
  private int _target = 0;
  private int _bonus = 0;

  public ChecklistGoal() : base()
  {
    Console.Write("How many times does this goal need to be accomplished for bonus points? (>0) ");
    // _target = int.Parse(Console.ReadLine());
    _target = int.Parse(GoalManager.GetIntNumber(1)); //the target can not be 0, so I set the minimum to 1
    Console.Write("What is the bonus for accomplished it that many times? ");
    // _bonus = int.Parse(Console.ReadLine());
    _bonus = int.Parse(GoalManager.GetIntNumber());
    Console.Write("\nCreating your Checklist Goal...");
    GoalManager.ShowSpinner(1);
  }
  public ChecklistGoal(string name, string description, string points, int target, int bonus) : base(name, description, points)
  {
    _target = target;
    _bonus = bonus;
  }

  public int GetBonus()
  {
    return _bonus;
  }

  public override void RecordEvent()
  {
    if (IsComplete())
    {
      Console.WriteLine("This goal has already been completed.");
    }
    else
    {
      base.RecordEvent();
      _amountCompleted++;
    }
  }
  public override bool IsComplete()
  {
    if ((_target != 0) && (_target == _amountCompleted))
    {
      return true;
    }
    else
    {
      return false;
    }
  }

  public override string GetStringRepresentation()
  {
    // 4.ChecklistGoal:Run a marathon | Run a marathon xyz | 100 | 5 | 1 | 2
    return $"ChecklistGoal¨¨{base.GetStringRepresentation()}|{_target}|{_bonus}|{_amountCompleted}";
  }

  public override string GetDetailsString()
  {
    // string isComplete = " ";
    // if (IsComplete())
    // {
    //   isComplete = "X";
    // }
    // return $"[{isComplete}] {base.GetDetailsString()} each time, Bonus: {_bonus} -- Currently completed: {_amountCompleted}/{_target} | ";
    return $"{base.GetDetailsString()} each time, Bonus: {_bonus} -- Currently completed: {_amountCompleted}/{_target} | ";
  }

  public override string GetPoints()
  {
    int points = int.Parse(base.GetPoints());
    if (IsComplete())
    {
      points += _bonus;
      Console.Write($"\nCongratulations! You have earned a bonus of {_bonus} points!\n");
    }
    return points.ToString();
  }
}