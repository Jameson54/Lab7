using Lab7.Models;
using System.Windows.Forms;

namespace Lab7.Services;

public sealed record GridInputIssue(int RowIndex, int ColumnIndex, string Message)
{
    public bool IsGridLevel => RowIndex < 0 || ColumnIndex < 0;
}

public sealed class GridReadResult
{
    public GridReadResult(
        IReadOnlyList<Point2D> points,
        IReadOnlyList<GridInputIssue> issues,
        IReadOnlyList<int> sourceRows)
    {
        Points = points;
        Issues = issues;
        SourceRows = sourceRows;
    }

    public IReadOnlyList<Point2D> Points { get; }

    public IReadOnlyList<GridInputIssue> Issues { get; }

    public IReadOnlyList<int> SourceRows { get; }

    public bool IsValid => Issues.Count == 0;
}

public static class GridInputReader
{
    public static GridReadResult Read(DataGridView grid)
    {
        ArgumentNullException.ThrowIfNull(grid);

        grid.EndEdit();

        var points = new List<Point2D>();
        var rows = new List<int>();
        var issues = new List<GridInputIssue>();

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.IsNewRow)
                continue;

            row.ErrorText = string.Empty;
            foreach (DataGridViewCell cell in row.Cells)
                cell.ErrorText = string.Empty;

            string xText = Convert.ToString(row.Cells[0].Value)?.Trim() ?? string.Empty;
            string yText = Convert.ToString(row.Cells[1].Value)?.Trim() ?? string.Empty;

            if (xText.Length == 0 && yText.Length == 0)
                continue;

            bool validRow = true;
            double x = 0;
            double y = 0;

            if (xText.Length == 0)
            {
                issues.Add(new GridInputIssue(row.Index, 0, $"Строка {row.Index + 1}: не заполнено значение x."));
                validRow = false;
            }
            else if (!NumberParser.TryParse(xText, out x))
            {
                issues.Add(new GridInputIssue(row.Index, 0, $"Строка {row.Index + 1}: «{xText}» не является числом для x."));
                validRow = false;
            }

            if (yText.Length == 0)
            {
                issues.Add(new GridInputIssue(row.Index, 1, $"Строка {row.Index + 1}: не заполнено значение y."));
                validRow = false;
            }
            else if (!NumberParser.TryParse(yText, out y))
            {
                issues.Add(new GridInputIssue(row.Index, 1, $"Строка {row.Index + 1}: «{yText}» не является числом для y."));
                validRow = false;
            }

            if (!validRow)
                continue;

            if (!double.IsFinite(x) || !double.IsFinite(y))
            {
                issues.Add(new GridInputIssue(row.Index, 0, $"Строка {row.Index + 1}: координаты должны быть конечными числами."));
                continue;
            }

            points.Add(new Point2D(x, y));
            rows.Add(row.Index);
        }

        foreach (PointValidationIssue issue in PointValidator.Validate(points))
        {
            if (issue.PointIndex >= 0 && issue.PointIndex < rows.Count)
            {
                int gridRow = rows[issue.PointIndex];
                issues.Add(new GridInputIssue(gridRow, 0, issue.Message));
            }
            else
            {
                issues.Add(new GridInputIssue(-1, -1, issue.Message));
            }
        }

        foreach (GridInputIssue issue in issues)
        {
            if (issue.IsGridLevel)
                continue;

            if (issue.RowIndex >= 0 && issue.RowIndex < grid.Rows.Count)
            {
                DataGridViewRow row = grid.Rows[issue.RowIndex];
                if (issue.ColumnIndex >= 0 && issue.ColumnIndex < row.Cells.Count)
                    row.Cells[issue.ColumnIndex].ErrorText = issue.Message;

                row.ErrorText = issue.Message;
            }
        }

        return new GridReadResult(points, issues, rows);
    }
}
