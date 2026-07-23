namespace OopShapes;

/// <summary>
/// Прямоугольник, заданный координатами левого верхнего угла, шириной и высотой.
/// Объект всегда находится в корректном состоянии: отрицательные размеры недопустимы.
/// </summary>
public class Rectangle
{
    private double _width;
    private double _height;

    /// <summary>
    /// Создаёт прямоугольник.
    /// </summary>
    /// <param name="x">Координата X левого верхнего угла.</param>
    /// <param name="y">Координата Y левого верхнего угла.</param>
    /// <param name="width">Ширина, не может быть отрицательной.</param>
    /// <param name="height">Высота, не может быть отрицательной.</param>
    public Rectangle(double x, double y, double width, double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Координата X левого верхнего угла.
    /// </summary>
    public double X { get; set; }

    /// <summary>
    /// Координата Y левого верхнего угла.
    /// </summary>
    public double Y { get; set; }

    /// <summary>
    /// Ширина прямоугольника. Проверка вынесена в сеттер, чтобы объект нельзя было испортить.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Присвоено отрицательное значение.</exception>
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

    /// <summary>
    /// Высота прямоугольника.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Присвоено отрицательное значение.</exception>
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

    /// <summary>
    /// Периметр прямоугольника.
    /// </summary>
    public double Perimeter => 2 * (Width + Height);

    /// <summary>
    /// Площадь прямоугольника.
    /// </summary>
    public double Area => Width * Height;

    /// <summary>
    /// Возвращает текстовое представление прямоугольника.
    /// </summary>
    /// <returns>Строка с координатами, размерами, периметром и площадью.</returns>
    public override string ToString()
    {
        return $"Прямоугольник [({X}; {Y}), ширина {Width}, высота {Height}], периметр {Perimeter}, площадь {Area}";
    }
}
