using System.Collections;

namespace Collections;

// Стек на обычном массиве, коллекции .NET внутри не используются.
// Элементы лежат от основания (индекс 0) к вершине (индекс Count - 1).
public class SmartStack<T> : IEnumerable<T>
{
    private const int DefaultCapacity = 4;

    private T[] _items;
    private int _size;

    public SmartStack()
    {
        _items = new T[DefaultCapacity];
    }

    public SmartStack(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Ёмкость не может быть отрицательной.");
        }

        _items = new T[capacity];
    }

    // последний элемент коллекции оказывается на вершине
    public SmartStack(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        var buffer = Materialize(collection, out var count);

        _items = new T[count == 0 ? DefaultCapacity : count];
        Array.Copy(buffer, _items, count);
        _size = count;
    }

    public int Count => _size;

    public int Capacity => _items.Length;

    // 0 — вершина, Count - 1 — основание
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

    public void Push(T item)
    {
        EnsureCapacity(_size + 1);
        _items[_size] = item;
        _size++;
    }

    public void PushRange(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        var buffer = Materialize(collection, out var count);
        if (count == 0)
        {
            return;
        }

        // сразу резервируем место под все элементы, чтобы не расширять массив несколько раз
        EnsureCapacity(_size + count);

        for (var i = 0; i < count; i++)
        {
            _items[_size] = buffer[i];
            _size++;
        }
    }

    public T Pop()
    {
        if (_size == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        _size--;
        var item = _items[_size];

        // ёмкость не уменьшаем, просто затираем ссылку
        _items[_size] = default!;
        return item;
    }

    public T Peek()
    {
        if (_size == 0)
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        return _items[_size - 1];
    }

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

    // обход от вершины к основанию
    public IEnumerator<T> GetEnumerator()
    {
        for (var i = _size - 1; i >= 0; i--)
        {
            yield return _items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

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

    // копируем последовательность в массив; List использовать нельзя, поэтому расширяем вручную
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

    private void ValidateDepth(int depth)
    {
        if (depth < 0 || depth >= _size)
        {
            throw new ArgumentOutOfRangeException(nameof(depth), $"Глубина должна быть от 0 до {_size - 1}.");
        }
    }
}
