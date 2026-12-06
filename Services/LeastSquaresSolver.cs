using Lab7.Models;

namespace Lab7.Services;

public sealed class LeastSquaresException : Exception
{
    public LeastSquaresException(string message) : base(message)
    {
    }

    public LeastSquaresException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

public static class LeastSquaresSolver
{
    public static ApproximationResult Fit(IReadOnlyList<Point2D> points, int degree)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (degree < 1)
            throw new ArgumentOutOfRangeException(nameof(degree), "Степень многочлена должна быть не меньше 1.");

        if (points.Count < degree + 1)
        {
            throw new LeastSquaresException(
                $"Для многочлена степени n = {degree} требуется не менее {degree + 1} точек, " +
                $"а введено {points.Count}.");
        }

        ValidatePoints(points);

        int size = degree + 1;
        var matrix = new double[size, size];
        var right = new double[size];

        foreach (Point2D point in points)
        {
            double power = 1.0;
            var powers = new double[2 * degree + 1];
            for (int k = 0; k < powers.Length; k++)
            {
                powers[k] = power;
                if (!double.IsFinite(power))
                    throw new LeastSquaresException("Степени x слишком велики — уменьшите диапазон исходных данных.");
                power *= point.X;
            }

            for (int row = 0; row < size; row++)
            {
                right[row] += point.Y * powers[row];
                for (int col = 0; col < size; col++)
                    matrix[row, col] += powers[row + col];
            }
        }

        double[] coefficients = SolveGaussian(matrix, right);

        double sse = 0;
        double meanY = points.Average(p => p.Y);
        double sst = 0;

        foreach (Point2D point in points)
        {
            double predicted = Evaluate(coefficients, point.X);
            if (!double.IsFinite(predicted))
                throw new LeastSquaresException("Получены численно неустойчивые коэффициенты. Проверьте исходные данные.");

            double residual = point.Y - predicted;
            sse += residual * residual;

            double centered = point.Y - meanY;
            sst += centered * centered;
        }

        if (!double.IsFinite(sse))
            throw new LeastSquaresException("Сумма квадратов отклонений оказалась недопустимо большой.");

        double? rSquared;
        if (sst > 1e-24)
            rSquared = 1.0 - sse / sst;
        else
            rSquared = sse <= 1e-24 ? 1.0 : null;

        return new ApproximationResult(degree, coefficients, sse, rSquared, points.Count);
    }

    public static double Evaluate(IReadOnlyList<double> coefficients, double x)
    {
        double value = 0;
        for (int i = coefficients.Count - 1; i >= 0; i--)
            value = value * x + coefficients[i];

        return value;
    }

    private static void ValidatePoints(IReadOnlyList<Point2D> points)
    {
        for (int i = 0; i < points.Count; i++)
        {
            Point2D point = points[i];
            if (!double.IsFinite(point.X) || !double.IsFinite(point.Y))
                throw new LeastSquaresException($"Точка №{i + 1} содержит нечисловое или бесконечное значение.");
        }
    }

    private static double[] SolveGaussian(double[,] sourceMatrix, double[] sourceRight)
    {
        int n = sourceRight.Length;
        var matrix = (double[,])sourceMatrix.Clone();
        var right = (double[])sourceRight.Clone();

        double maxElement = 0;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                maxElement = Math.Max(maxElement, Math.Abs(matrix[i, j]));

        if (!double.IsFinite(maxElement) || maxElement <= 0)
            throw new LeastSquaresException("Система нормальных уравнений вырождена. Проверьте данные.");

        double tolerance = Math.Max(1.0, maxElement) * 1e-13;

        for (int column = 0; column < n; column++)
        {
            int pivotRow = column;
            double pivotValue = Math.Abs(matrix[column, column]);

            for (int row = column + 1; row < n; row++)
            {
                double candidate = Math.Abs(matrix[row, column]);
                if (candidate > pivotValue)
                {
                    pivotValue = candidate;
                    pivotRow = row;
                }
            }

            if (pivotValue <= tolerance)
            {
                throw new LeastSquaresException(
                    "Система нормальных уравнений вырождена. " +
                    "Для квадратичной модели нужны точки с различными x.");
            }

            if (pivotRow != column)
            {
                SwapRows(matrix, pivotRow, column);
                (right[pivotRow], right[column]) = (right[column], right[pivotRow]);
            }

            double diagonal = matrix[column, column];
            for (int row = column + 1; row < n; row++)
            {
                double factor = matrix[row, column] / diagonal;
                if (factor == 0)
                    continue;

                matrix[row, column] = 0;
                for (int col = column + 1; col < n; col++)
                    matrix[row, col] -= factor * matrix[column, col];

                right[row] -= factor * right[column];
            }
        }

        var solution = new double[n];
        for (int row = n - 1; row >= 0; row--)
        {
            double sum = right[row];
            for (int col = row + 1; col < n; col++)
                sum -= matrix[row, col] * solution[col];

            solution[row] = sum / matrix[row, row];
            if (!double.IsFinite(solution[row]))
                throw new LeastSquaresException("При решении системы получено нечисловое значение.");
        }

        return solution;
    }

    private static void SwapRows(double[,] matrix, int first, int second)
    {
        if (first == second)
            return;

        int columns = matrix.GetLength(1);
        for (int col = 0; col < columns; col++)
            (matrix[first, col], matrix[second, col]) = (matrix[second, col], matrix[first, col]);
    }
}
