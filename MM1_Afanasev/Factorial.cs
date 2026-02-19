using System;
using System.Numerics;

/// <summary>
/// Статический класс, предоставляющий методы для вычисления факториала.
/// </summary>
public static class Factorial
{
    /// <summary>
    /// Вычисляет факториал неотрицательного целого числа n.
    /// </summary>
    /// <param name="n">Неотрицательное целое число (0 ≤ n ≤ 20).</param>
    /// <returns>Факториал числа n в виде long.</returns>
    /// <exception cref="ArgumentException">Выбрасывается, если n отрицательное.</exception>
    /// <exception cref="OverflowException">Выбрасывается, если n > 20 (превышает максимальное значение для long).</exception>
    public static long MyFactorial(int n)
    {
        if (n < 0)
            throw new ArgumentException("Аргумент n не может быть отрицательным.", nameof(n));
        if (n > 20)
            throw new OverflowException("Значение n превышает 20, что вызовет переполнение типа long.");

        long result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }

    /// <summary>
    /// Вычисляет факториал неотрицательного целого числа n с использованием типа BigInteger.
    /// </summary>
    /// <param name="n">Неотрицательное целое число (n ≥ 0).</param>
    /// <returns>Факториал числа n в виде BigInteger.</returns>
    /// <exception cref="ArgumentException">Выбрасывается, если n отрицательное.</exception>
    public static BigInteger FactorialBig(int n)
    {
        if (n < 0)
            throw new ArgumentException("Аргумент n не может быть отрицательным.", nameof(n));

        BigInteger result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }
}