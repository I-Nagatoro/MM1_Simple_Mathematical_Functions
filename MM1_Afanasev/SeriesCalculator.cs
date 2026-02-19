using System;

/// <summary>
/// Статический класс, предоставляющий методы для работы с числовыми рядами.
/// </summary>
public static class SeriesCalculator
{
    /// <summary>
    /// Вычисляет сумму первых n членов арифметической прогрессии.
    /// </summary>
    /// <param name="a1">Первый член прогрессии.</param>
    /// <param name="d">Разность прогрессии.</param>
    /// <param name="n">Количество членов для суммирования (n ≥ 0).</param>
    /// <returns>Сумма первых n членов прогрессии.</returns>
    /// <exception cref="ArgumentException">Выбрасывается, если n отрицательное.</exception>
    public static double SumOfArithmeticProgression(double a1, double d, int n)
    {
        if (n < 0)
            throw new ArgumentException("Количество членов n не может быть отрицательным.", nameof(n));

        return n * (2 * a1 + (n - 1) * d) / 2.0;
    }

    /// <summary>
    /// Вычисляет сумму первых n членов геометрической прогрессии.
    /// </summary>
    /// <param name="a1">Первый член прогрессии.</param>
    /// <param name="r">Знаменатель прогрессии.</param>
    /// <param name="n">Количество членов для суммирования (n ≥ 0).</param>
    /// <returns>Сумма первых n членов прогрессии.</returns>
    /// <exception cref="ArgumentException">Выбрасывается, если n отрицательное.</exception>
    public static double SumOfGeometricProgression(double a1, double r, int n)
    {
        if (n < 0)
            throw new ArgumentException("Количество членов n не может быть отрицательным.", nameof(n));

        if (r == 1)
            return a1 * n;

        return a1 * (1 - Math.Pow(r, n)) / (1 - r);
    }

    /// <summary>
    /// Вычисляет сумму первых n членов произвольного числового ряда.
    /// </summary>
    /// <param name="termFormula">Делегат, определяющий общий член ряда (индекс начинается с 1).</param>
    /// <param name="n">Количество членов для суммирования (n ≥ 0).</param>
    /// <returns>Сумма первых n членов ряда.</returns>
    /// <exception cref="ArgumentNullException">Выбрасывается, если termFormula равен null.</exception>
    /// <exception cref="ArgumentException">Выбрасывается, если n отрицательное.</exception>
    public static double SumOfSeries(Func<int, double> termFormula, int n)
    {
        if (termFormula == null)
            throw new ArgumentNullException(nameof(termFormula), "Делегат termFormula не может быть null.");
        if (n < 0)
            throw new ArgumentException("Количество членов n не может быть отрицательным.", nameof(n));

        double sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += termFormula(i);
        }
        return sum;
    }
}