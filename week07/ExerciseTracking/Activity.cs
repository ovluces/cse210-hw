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

    public abstract string GetSummary();
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();


}