public class RunningActivity : Activity
{
    private int _distance;

    public RunningActivity(string date, int length, int distance) : base(date, length)
    {
        _distance = distance;
    }

    public override string GetSummary()
    {

        return "";
    }

    public override double GetDistance()
    {
        //     Distance(km) = swimming laps *50 / 1000
        //     Distance(miles) = swimming laps *50 / 1000 * 0.62        
        return _distance;
    }
    public override double GetSpeed()
    {
        //     Speed(mph or kph) = (distance / minutes) * 60
        //     Speed = 60 / pace
        return (_distance / base.GetLength()) * 60;
    }
    public override double GetPace()
    {
        //     Pace(min per mile or min per km)= minutes / distance
        //     Pace = 60 / speed        
        return base.GetLength() / _distance;
    }

}