using Lab7.Models;
using System.Text;

namespace Lab7.Services;

public sealed class DataLoadException : Exception
{
    public DataLoadException(string message) : base(message)
    {
    }

    public DataLoadException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

public sealed class DataLoadResult
{
    public DataLoadResult(IReadOnlyList<Point2D> points, string source)
    {
        Points = points;
        Source = source;
    }

    public IReadOnlyList<Point2D> Points { get; }

    public string Source { get; }
}

public static class TabularDataParser
{
    public static DataLoadResult Parse(
        IReadOnlyList<IReadOnlyList<string>> rows,
        string source)
    {
        ArgumentNullException.ThrowIfNull(rows);

        if (rows.Count == 0)
            throw new DataLoadException("Таблица пуста.");

        int xColumn = 0;
        int yColumn = 1;
        int firstDataRow = 0;

        int headerSearchLimit = Math.Min(rows.Count, 5);
        for (int rowIndex = 0; rowIndex < headerSearchLimit; rowIndex++)
        {
            IReadOnlyList<string> row = rows[rowIndex];
            int foundX = FindColumn(row, IsXHeader);
            int foundY = FindColumn(row, IsYHeader);

            if (foundX >= 0 && foundY >= 0 && foundX != foundY)
            {
                xColumn = foundX;
                yColumn = foundY;
                firstDataRow = rowIndex + 1;
                break;
            }
        }

        var points = new List<Point2D>();
        var lineNumbers = new List<int>();
        var errors = new List<string>();

        for (int rowIndex = firstDataRow; rowIndex < rows.Count; rowIndex++)
        {
            IReadOnlyList<string> row = rows[rowIndex];
            string xText = GetCell(row, xColumn).Trim();
            string yText = GetCell(row, yColumn).Trim();

            if (xText.Length == 0 && yText.Length == 0)
                continue;

            if (xText.Length == 0)
            {
                errors.Add($"строка {rowIndex + 1}: не заполнено значение x");
                continue;
            }

            if (yText.Length == 0)
            {
                errors.Add($"строка {rowIndex + 1}: не заполнено значение y");
                continue;
            }

            if (!NumberParser.TryParse(xText, out double x))
            {
                errors.Add($"строка {rowIndex + 1}: «{xText}» не является числом для x");
                continue;
            }

            if (!NumberParser.TryParse(yText, out double y))
            {
                errors.Add($"строка {rowIndex + 1}: «{yText}» не является числом для y");
                continue;
            }

            points.Add(new Point2D(x, y));
            lineNumbers.Add(rowIndex + 1);
        }

        if (errors.Count > 0)
        {
            var sb = new StringBuilder("В таблице найдены некорректные данные:");
            foreach (string error in errors.Take(8))
                sb.AppendLine().Append("• ").Append(error);
            if (errors.Count > 8)
                sb.AppendLine().Append($"• … ещё {errors.Count - 8} ошибок");

            throw new DataLoadException(sb.ToString());
        }

        if (points.Count == 0)
            throw new DataLoadException("В таблице не найдено ни одной пары чисел x, y.");

        if (points.Count < PointValidator.MinimumPoints)
            throw new DataLoadException($"Найдено только {points.Count} точка(и). Нужно минимум {PointValidator.MinimumPoints}.");

        var validationErrors = PointValidator.Validate(points);
        if (validationErrors.Count > 0)
        {
            var sb = new StringBuilder("Таблица содержит недопустимые точки:");
            foreach (PointValidationIssue issue in validationErrors.Take(8))
            {
                int dataRow = issue.PointIndex >= 0 && issue.PointIndex < lineNumbers.Count
                    ? lineNumbers[issue.PointIndex]
                    : -1;

                sb.AppendLine().Append("• ");
                if (dataRow > 0)
                    sb.Append($"строка {dataRow}: ");
                sb.Append(issue.Message);
            }

            throw new DataLoadException(sb.ToString());
        }

        return new DataLoadResult(points, source);
    }

    private static string GetCell(IReadOnlyList<string> row, int index)
        => index >= 0 && index < row.Count ? row[index] ?? string.Empty : string.Empty;

    private static int FindColumn(IReadOnlyList<string> row, Func<string, bool> predicate)
    {
        for (int i = 0; i < row.Count; i++)
        {
            if (predicate(row[i].Trim()))
                return i;
        }

        return -1;
    }

    private static bool IsXHeader(string value)
    {
        string normalized = value.ToLowerInvariant().Replace(" ", string.Empty).Replace("_", string.Empty);
        return normalized is "x" or "х" or "xi" or "xзначение";
    }

    private static bool IsYHeader(string value)
    {
        string normalized = value.ToLowerInvariant().Replace(" ", string.Empty).Replace("_", string.Empty);
        return normalized is "y" or "у" or "yi" or "yзначение";
    }
}
