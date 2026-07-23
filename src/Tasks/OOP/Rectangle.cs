namespace OopShapes;

public class Rectangle
{
    private double _width;
    private double _height;

    public Rectangle(double x, double y, double width, double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public double X { get; set; }

    public double Y { get; set; }

    // проверка стоит в сеттерах, чтобы прямоугольник нельзя было испортить после создания
    public double Width
    {
        get => _width;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Width), "Ширина не может быть отрицательной.");
            }

            _width = value;
        }
    }

    public double Height
    {
        get => _height;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Height), "Высота не может быть отрицательной.");
            }

            _height = value;
        }
    }

    public double Perimeter => 2 * (Width + Height);

    public double Area => Width * Height;

    public override string ToString()
    {
        return $"Прямоугольник [({X}; {Y}), ширина {Width}, высота {Height}], периметр {Perimeter}, площадь {Area}";
    }
}
