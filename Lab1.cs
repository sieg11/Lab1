using System;

class Program
{
    // расширенный алгоритм Евклида
    // возвращает НОД и коэффициенты x, y такие, что a*x + b*y = НОД
    static (long gcd, long x, long y) ExtendedGcd(long a, long b)
    {
        if (b == 0)
            return (a, 1, 0);

        var (gcd, x1, y1) = ExtendedGcd(b, a % b);
        long x = y1;
        long y = x1 - (a / b) * y1;
        return (gcd, x, y);
    }

    static void Main()
    {
        Console.WriteLine("Корепанов Никита Артемович, группа 090304-РПИб-о25");
        Console.WriteLine(); 

        var input = Console.ReadLine().Split();
        long a = long.Parse(input[0]);
        long b = long.Parse(input[1]);
        long c = long.Parse(input[2]);

        var (gcd, x0, y0) = ExtendedGcd(a, b);

        // проверяем делимость на НОД
        if (c % gcd != 0)
        {
            Console.WriteLine("Impossible");
            return;
        }

        // частное решение
        long k = c / gcd;
        long x = x0 * k;
        long y = y0 * k;

        // Находим наименьшее неотрицательное x
        long step = b / gcd;

        // Приводим x к наименьшему неотрицательному 
        x = ((x % step) + step) % step;

        // Находим соответствующее значение y
        y = (c - a * x) / b;

        Console.WriteLine($"{x} {y}");
    }
}