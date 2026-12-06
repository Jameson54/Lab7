using Lab7.Models;

namespace Lab7.Services;

public sealed class DataGenerationException : Exception
{
    public DataGenerationException(string message) : base(message)
    {
    }

    public DataGenerationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

public static class DataGenerator
{
    public const int MaximumGeneratedPoints = 1000;

    public static IReadOnlyList<Point2D> Generate(
        double from,
        double to,
        double step,
        FunctionExpression function,
        double noiseAmplitude = 0,
        bool useNoise = false,
        Random? random = null)
    {
        ArgumentNullException.ThrowIfNull(function);

        if (!double.IsFinite(from) || !double.IsFinite(to) || !double.IsFinite(step))
            throw new DataGenerationException("Границы диапазона и шаг должны быть конечными числами.");

        if (step <= 0)
            throw new DataGenerationException("Шаг должен быть положительным.");

        if (to <= from)
            throw new DataGenerationException("Правая граница диапазона должна быть больше левой.");

        double estimatedCount = Math.Floor((to - from) / step + 1e-12) + 1;
        if (estimatedCount < 2)
            throw new DataGenerationException("Диапазон и шаг дают менее двух точек.");

        if (estimatedCount > MaximumGeneratedPoints)
            throw new DataGenerationException(
                $"Получается {estimatedCount:0} точек. Уменьшите диапазон или увеличьте шаг " +
                $"(максимум {MaximumGeneratedPoints}).");

        if (useNoise && (!double.IsFinite(noiseAmplitude) || noiseAmplitude < 0))
            throw new DataGenerationException("Амплитуда разброса должна быть неотрицательным числом.");

        random ??= Random.Shared;
        var points = new List<Point2D>((int)estimatedCount);

        for (int index = 0; index < (int)estimatedCount; index++)
        {
            double x = from + index * step;
            if (x > to + Math.Abs(step) * 1e-9)
                break;

            double y;
            try
            {
                y = function.Evaluate(x);
            }
            catch (FunctionEvaluationException ex)
            {
                throw new DataGenerationException(
                    $"Функция не может быть вычислена при x = {x:G8}: {ex.Message}",
                    ex);
            }

            if (useNoise && noiseAmplitude > 0)
                y += (random.NextDouble() * 2.0 - 1.0) * noiseAmplitude;

            points.Add(new Point2D(x, y));
        }

        if (points.Count < 2)
            throw new DataGenerationException("Получилось менее двух точек. Измените диапазон или шаг.");

        return points;
    }
}
