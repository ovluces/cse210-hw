public class EternalGoal : Goal
{
  public EternalGoal() : base()
  {
    Console.Write("\nCreating your Eternal Goal...");
    GoalManager.ShowSpinner(1);
  }
  public EternalGoal(string name, string description, string points) : base(name, description, points)
  {

  }

  public override void RecordEvent()
  {
    // if (!_isComplete)
    // {
    //   base.RecordEvent();
    //   _isComplete = true;
    // }
    // else
    // {
    //   Console.WriteLine("This goal has already been completed.");
    // }
  }
  public override bool IsComplete()
  {
    return false;
  }

  public override string GetStringRepresentation()
  {
    // 3. EternalGoal:Run a marathon|Run a marathon xyz| 100
    return $"EternalGoal¨¨{base.GetStringRepresentation()}";
  }
}