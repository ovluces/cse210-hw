public abstract class Activity
{
    private string _date;
    private int _length; //in minutes

    public Activity(string date, int lenght)
    {
        _date = date;
        _length = lenght;
    }

    public int GetLength()
    {
        return _length;
    }

    public string GetDate()
    {
        return _date;
    }

    public string GetSummary()
    {
        //     A summary in the form of:
        //         03 Nov 2022 Running(30 min) - Distance 3.0 miles, Speed 6.0 mph, Pace: 10.0 min per mile
        //         03 Nov 2022 Running(30 min): Distance 4.8 km, Speed: 9.7 kph, Pace: 6.25 min per km 
        return $"{_date} {GetActivityName()} ({_length} min): Distance {GetDistance():F2} km, Speed: {GetSpeed():F2} kph, Pace: {GetPace():F2} min per km";
    }

    public abstract string GetActivityName();
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
}