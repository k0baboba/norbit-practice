using System.Text;
using Collections;

Console.OutputEncoding = Encoding.UTF8;

var stack = new SmartStack<int>();
Console.WriteLine($"Новый стек: Count = {stack.Count}, Capacity = {stack.Capacity}");

for (var i = 1; i <= 5; i++)
{
    stack.Push(i);
}

Console.WriteLine($"После пяти Push: Count = {stack.Count}, Capacity = {stack.Capacity}");
Console.WriteLine($"Peek: {stack.Peek()}");
Console.WriteLine($"Pop: {stack.Pop()}");
Console.WriteLine($"После Pop: Count = {stack.Count}, Capacity = {stack.Capacity}");

Console.Write("Обход сверху вниз: ");
foreach (var item in stack)
{
    Console.Write(item + " ");
}

Console.WriteLine();
Console.WriteLine($"Contains(3): {stack.Contains(3)}");
Console.WriteLine($"Contains(99): {stack.Contains(99)}");

var words = new SmartStack<string>(new[] { "первый", "второй", "третий" });
Console.WriteLine($"Стек из коллекции, на вершине: {words.Peek()}");

words.PushRange(new[] { "четвёртый", "пятый" });
Console.Write("После PushRange: ");
foreach (var word in words)
{
    Console.Write(word + " ");
}

Console.WriteLine();
for (var depth = 0; depth < words.Count; depth++)
{
    Console.WriteLine($"[{depth}] = {words[depth]}");
}

try
{
    new SmartStack<int>().Pop();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Pop на пустом стеке: {ex.Message}");
}

try
{
    _ = words[100];
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Обращение по индексу 100: ArgumentOutOfRangeException");
}
