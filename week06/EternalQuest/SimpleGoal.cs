public class SimpleGoal : Goal
{
  private bool _isComplete;

  public SimpleGoal() : base()
  {
    _isComplete = false;
    Console.Write("\nCreating your Simple Goal...");
    base.ShowSpinner(1);
  }
  public SimpleGoal(string name, string description, string points) : base(name, description, points)
  {
    _isComplete = false;
  }

  public override void RecordEvent()
  {
    if (!_isComplete)
    {
      base.RecordEvent();
      _isComplete = true;
    }
    else
    {
      Console.WriteLine("This goal has already been completed.");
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
}