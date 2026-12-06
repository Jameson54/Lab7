using System.Text;

namespace Lab7.Services;

public static class CsvDataLoader
{
    public static DataLoadResult LoadFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new DataLoadException("Не указан путь к CSV-файлу.");

        if (!File.Exists(path))
            throw new DataLoadException($"Файл не найден: {path}");

        try
        {
            string text = File.ReadAllText(path, Encoding.UTF8);
            return LoadText(text, $"CSV-файл «{Path.GetFileName(path)}»");
        }
        catch (DataLoadException)
        {
            throw;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DataLoadException($"Не удалось прочитать CSV-файл: {ex.Message}", ex);
        }
    }

    public static DataLoadResult LoadText(string text, string source)
    {
        try
        {
            var rows = CsvParser.Parse(text);
            return TabularDataParser.Parse(rows, source);
        }
        catch (DataLoadException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DataLoadException($"Не удалось разобрать CSV: {ex.Message}", ex);
        }
    }
}
