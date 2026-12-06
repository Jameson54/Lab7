using ClosedXML.Excel;
using System.Globalization;

namespace Lab7.Services;

public static class ExcelDataLoader
{
    public static DataLoadResult LoadFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new DataLoadException("Не указан путь к Excel-файлу.");

        if (!File.Exists(path))
            throw new DataLoadException($"Файл не найден: {path}");

        try
        {
            using var workbook = new XLWorkbook(path);
            var worksheet = workbook.Worksheets.FirstOrDefault(ws => ws.RangeUsed() is not null);
            if (worksheet is null)
                throw new DataLoadException("В книге Excel нет заполненных листов.");

            var rows = ReadRows(worksheet);
            return TabularDataParser.Parse(rows, $"Excel «{Path.GetFileName(path)}», лист «{worksheet.Name}»");
        }
        catch (DataLoadException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DataLoadException(
                "Не удалось открыть Excel-файл. Поддерживаются книги .xlsx и .xlsm; " +
                $"подробности: {ex.Message}",
                ex);
        }
    }

    private static IReadOnlyList<IReadOnlyList<string>> ReadRows(IXLWorksheet worksheet)
    {
        IXLRange? range = worksheet.RangeUsed();
        if (range is null)
            return Array.Empty<IReadOnlyList<string>>();

        int firstRow = range.FirstRow().RowNumber();
        int lastRow = range.LastRow().RowNumber();
        int firstColumn = range.FirstColumn().ColumnNumber();
        int lastColumn = Math.Min(range.LastColumn().ColumnNumber(), firstColumn + 49);

        var rows = new List<IReadOnlyList<string>>();

        for (int row = firstRow; row <= lastRow; row++)
        {
            var values = new List<string>(lastColumn - firstColumn + 1);
            bool hasContent = false;

            for (int column = firstColumn; column <= lastColumn; column++)
            {
                IXLCell cell = worksheet.Cell(row, column);
                string text = GetCellText(cell);
                values.Add(text);
                hasContent |= text.Length > 0;
            }

            if (hasContent)
                rows.Add(values);
        }

        return rows;
    }

    private static string GetCellText(IXLCell cell)
    {
        if (cell.Value.IsBlank)
            return string.Empty;

        try
        {
            return cell.DataType switch
            {
                XLDataType.Number => cell.GetDouble().ToString("G17", CultureInfo.InvariantCulture),
                XLDataType.Text => cell.GetString(),
                XLDataType.Boolean => cell.GetBoolean() ? "TRUE" : "FALSE",
                XLDataType.DateTime => cell.GetDateTime().ToString("O", CultureInfo.InvariantCulture),
                XLDataType.TimeSpan => cell.GetTimeSpan().ToString("c", CultureInfo.InvariantCulture),
                XLDataType.Error => "#ERROR",
                _ => cell.GetFormattedString(CultureInfo.InvariantCulture)
            };
        }
        catch
        {
            return cell.GetFormattedString(CultureInfo.InvariantCulture);
        }
    }
}
