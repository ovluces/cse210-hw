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

    base.RecordEvent();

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