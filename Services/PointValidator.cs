using Lab7.Models;

namespace Lab7.Services;

public sealed record PointValidationIssue(int PointIndex, string Message);

public static class PointValidator
{
    public const int MinimumPoints = 2;
    public const int MaximumPoints = 5000;

    public static IReadOnlyList<PointValidationIssue> Validate(IReadOnlyList<Point2D> points)
    {
        ArgumentNullException.ThrowIfNull(points);

        var issues = new List<PointValidationIssue>();

        if (points.Count < MinimumPoints)
        {
            issues.Add(new PointValidationIssue(
                -1,
                $"Для построения прямой нужно не менее {MinimumPoints} точек. Сейчас введено {points.Count}."));
        }

        if (points.Count > MaximumPoints)
        {
            issues.Add(new PointValidationIssue(
                -1,
                $"Слишком много точек ({points.Count}). Максимальное количество — {MaximumPoints}."));
        }

        for (int i = 0; i < points.Count; i++)
        {
            Point2D point = points[i];
            if (!double.IsFinite(point.X) || !double.IsFinite(point.Y))
            {
                issues.Add(new PointValidationIssue(
                    i,
                    $"Точка №{i + 1}: координаты должны быть конечными числами."));
            }
        }

        var ordered = Enumerable.Range(0, points.Count)
            .OrderBy(i => points[i].X)
            .ToArray();

        for (int k = 1; k < ordered.Length; k++)
        {
            int current = ordered[k];
            int previous = ordered[k - 1];
            double left = points[previous].X;
            double right = points[current].X;

            double tolerance = 1e-12 * Math.Max(1.0, Math.Max(Math.Abs(left), Math.Abs(right)));
            if (Math.Abs(left - right) <= tolerance)
            {
                issues.Add(new PointValidationIssue(
                    current,
                    $"Точка №{current + 1}: значение x = {right:G10} уже встречается. " +
                    "Для МНК все x должны быть различными."));
            }
        }

        return issues;
    }
}
