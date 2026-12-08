public class CyclingActivity : Activity
{
    private double _speed;

    public CyclingActivity(string date, int length, double speed) : base(date, length)
    {
        _speed = speed;
    }

    public override string GetActivityName()
    {
        return "Cycling";
    }
    // public string GetSummary()
    // {
    //     //     A summary in the form of:
    //     //         03 Nov 2022 Running(30 min) - Distance 3.0 miles, Speed 6.0 mph, Pace: 10.0 min per mile
    //     //         03 Nov 2022 Running(30 min): Distance 4.8 km, Speed: 9.7 kph, Pace: 6.25 min per km 
    //     return $"{base.GetDate()} Cycling  ({base.GetLength()} min): Distance {GetDistance():F2} km, Speed: {GetSpeed():F2} kph, Pace: {GetPace():F2} min per km";
    // }

    public override double GetDistance()
    {
        //     Distance(km) = swimming laps *50 / 1000
        //     Distance(miles) = swimming laps *50 / 1000 * 0.62        
        return (GetSpeed() * GetLength() / 60);
    }
    public override double GetSpeed()
    {
        //     Speed(mph or kph) = (distance / minutes) * 60
        //     Speed = 60 / pace
        return _speed;
    }
    public override double GetPace()
    {
        //     Pace(min per mile or min per km)= minutes / distance
        //     Pace = 60 / speed        
        return base.GetLength() / GetDistance();
    }

}