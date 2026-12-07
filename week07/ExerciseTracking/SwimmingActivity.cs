public class SwimmingActivity : Activity
{
    private int _numberOfLaps;

    public SwimmingActivity(string date, int length, int numberOfLaps) : base(date, length)
    {
        _numberOfLaps = numberOfLaps;
    }

    public override string GetSummary()
    {
        return "";
    }

    public override double GetDistance()
    {
        //     Distance(km) = swimming laps *50 / 1000
        //     Distance(miles) = swimming laps *50 / 1000 * 0.62        
        return 0;
    }
    public override double GetSpeed()
    {
        //     Speed(mph or kph) = (distance / minutes) * 60
        //     Speed = 60 / pace        
        return 0;
    }
    public override double GetPace()
    {
        //     Pace(min per mile or min per km)= minutes / distance
        //     Pace = 60 / speed        
        return 0;
    }

}