public class SimpleGoal : Goal
{
  private bool _isComplete;

  public SimpleGoal() : base()
  {
    _isComplete = false;
    Console.Write("\nCreating your Simple Goal...");
    GoalManager.ShowSpinner(1);
  }
  public SimpleGoal(string name, string description, string points, bool isComplete) : base(name, description, points)
  {
    _isComplete = isComplete;
  }

  public override string RecordEvent()
  {
    if (!_isComplete)
    {
      _isComplete = true;
      return base.RecordEvent();
    }
    else
    {
      Console.WriteLine("This goal has already been completed.");
      return "0";
    }
  }
  public override bool IsComplete()
  {
    return _isComplete;
  }

  public override string GetStringRepresentation()
  {
    // 2. SimpleGoal:Run a marathon|Run a marathon xyz|100|false
    return $"SimpleGoal¨¨{base.GetStringRepresentation()}|{_isComplete}";
  }

  // public override string GetDetailsString()
  // {

  //[ ] Run a marathon (Run a full marathon in under 4 hours)
  // string isComplete = " ";
  // if (_isComplete)
  // {
  // isComplete = "X";
  // }
  // return $"[{isComplete}] {base.GetDetailsString()} points";
  // return $"{base.GetDetailsString()}";
  // }
}