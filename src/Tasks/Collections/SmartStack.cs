using System.Collections;

namespace Collections;

/// <summary>
/// Стек на базе обычного массива, коллекции .NET внутри не используются.
/// Элементы хранятся от основания (индекс 0) к вершине (индекс Count - 1).
/// </summary>
/// <typeparam name="T">Тип хранимых элементов.</typeparam>
public class SmartStack<T> : IEnumerable<T>
{
    private const int DefaultCapacity = 4;

    private T[] _items;
    private int _size;

    /// <summary>
    /// Создаёт стек с массивом ёмкостью 4 элемента.
    /// </summary>
    public SmartStack()
    {
        _items = new T[DefaultCapacity];
    }

    /// <summary>
    /// Создаёт стек с массивом указанной ёмкости.
    /// </summary>
    /// <param name="capacity">Ёмкость внутреннего массива.</param>
    /// <exception cref="ArgumentOutOfRangeException">Ёмкость отрицательна.</exception>
    public SmartStack(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость не может быть отрицательной.");
        }

        _items = new T[capacity];
    }

    /// <summary>
    /// Создаёт стек на основе коллекции. Последний элемент коллекции оказывается на вершине.
    /// </summary>
    /// <param name="collection">Исходная коллекция.</param>
    /// <exception cref="ArgumentNullException">Коллекция равна null.</exception>
    public SmartStack(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        var buffer = Materialize(collection, out var count);

        _items = new T[count == 0 ? DefaultCapacity : count];
        Array.Copy(buffer, _items, count);
        _size = count;
    }

    /// <summary>
    /// Количество элементов в стеке.
    /// </summary>
    public int Count => _size;

    /// <summary>
    /// Ёмкость стека, то есть длина внутреннего массива.
    /// </summary>
    public int Capacity => _items.Length;

    /// <summary>
    /// Доступ к элементу по глубине: 0 — вершина, Count - 1 — основание.
    /// </summary>
    /// <param name="depth">Глубина элемента.</param>
    /// <returns>Элемент на указанной глубине.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Глубина выходит за границы стека.</exception>
    public T this[int depth]
    {
        get
        {
            ValidateDepth(depth);
            return _items[_size - 1 - depth];
        }
        set
        {
            ValidateDepth(depth);
            _items[_size - 1 - depth] = value;
        }
    }

    /// <summary>
    /// Добавляет элемент на вершину стека. При нехватке места ёмкость удваивается.
    /// </summary>
    /// <param name="item">Добавляемый элемент.</param>
    public void Push(T item)
    {
        EnsureCapacity(_size + 1);
        _items[_size] = item;
        _size++;
    }

    /// <summary>
    /// Добавляет на вершину стека содержимое коллекции.
    /// Последний элемент коллекции становится вершиной.
    /// </summary>
    /// <param name="collection">Добавляемая коллекция.</param>
    /// <exception cref="ArgumentNullException">Коллекция равна null.</exception>
    public void PushRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        var buffer = Materialize(collection, out var count);
        if (count == 0)
        {
            return;
        }

        // Место резервируется сразу под все элементы, чтобы не расширять массив несколько раз.
        EnsureCapacity(_size + count);

        for (var i = 0; i < count; i++)
        {
            _items[_size] = buffer[i];
            _size++;
        }
    }

    /// <summary>
    /// Удаляет и возвращает элемент с вершины стека. Ёмкость массива при этом не уменьшается.
    /// </summary>
    /// <returns>Элемент с вершины.</returns>
    /// <exception cref="InvalidOperationException">Стек пуст.</exception>
    public T Pop()
    {
        if (_size == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        _size--;
        var item = _items[_size];

        // Ёмкость не уменьшается, освобождается только ссылка на элемент.
        _items[_size] = default!;
        return item;
    }

    /// <summary>
    /// Возвращает элемент с вершины стека без его удаления.
    /// </summary>
    /// <returns>Элемент с вершины.</returns>
    /// <exception cref="InvalidOperationException">Стек пуст.</exception>
    public T Peek()
    {
        if (_size == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        return _items[_size - 1];
    }

    /// <summary>
    /// Проверяет наличие элемента в стеке.
    /// </summary>
    /// <param name="item">Искомый элемент.</param>
    /// <returns>Значение true, если элемент найден, иначе false.</returns>
    public bool Contains(T item)
    {
        var comparer = EqualityComparer<T>.Default;

        for (var i = 0; i < _size; i++)
        {
            if (comparer.Equals(_items[i], item))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Возвращает перечислитель, обходящий стек от вершины к основанию.
    /// </summary>
    /// <returns>Перечислитель элементов стека.</returns>
    public IEnumerator<T> GetEnumerator()
    {
        for (var i = _size - 1; i >= 0; i--)
        {
            yield return _items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Гарантирует, что во внутреннем массиве хватит места под указанное количество элементов.
    /// </summary>
    /// <param name="required">Требуемое количество элементов.</param>
    private void EnsureCapacity(int required)
    {
        if (required <= _items.Length)
        {
            return;
        }

        var newCapacity = _items.Length == 0 ? DefaultCapacity : _items.Length * 2;
        while (newCapacity < required)
        {
            newCapacity *= 2;
        }

        Array.Resize(ref _items, newCapacity);
    }

    /// <summary>
    /// Копирует последовательность во временный массив.
    /// Коллекции .NET не используются, поэтому при неизвестном размере массив расширяется вручную.
    /// </summary>
    /// <param name="source">Исходная последовательность.</param>
    /// <param name="count">Количество скопированных элементов.</param>
    /// <returns>Массив с элементами последовательности.</returns>
    private static T[] Materialize(IEnumerable<T> source, out int count)
    {
        if (source is ICollection<T> collection)
        {
            count = collection.Count;
            var exact = new T[count == 0 ? 1 : count];
            collection.CopyTo(exact, 0);
            return exact;
        }

        var buffer = new T[DefaultCapacity];
        var written = 0;

        foreach (var item in source)
        {
            if (written == buffer.Length)
            {
                Array.Resize(ref buffer, buffer.Length * 2);
            }

            buffer[written] = item;
            written++;
        }

        count = written;
        return buffer;
    }

    /// <summary>
    /// Проверяет, что глубина попадает в границы стека.
    /// </summary>
    /// <param name="depth">Проверяемая глубина.</param>
    /// <exception cref="ArgumentOutOfRangeException">Глубина выходит за границы стека.</exception>
    private void ValidateDepth(int depth)
    {
        if (depth < 0 || depth >= _size)
        {
            throw new ArgumentOutOfRangeException(nameof(depth), $"Глубина должна быть от 0 до {_size - 1}.");
        }
    }
}
