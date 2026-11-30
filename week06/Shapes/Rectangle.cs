public class Rectangle : Shape
{
    private double _width = 0;
    private double _length = 0;

    public Rectangle(string color, double width, double lenght) : base(color)
    {
        _length = lenght;
        _width = width;
    }
    public override double GetArea()
    {
        return _length * _width;
    }
}