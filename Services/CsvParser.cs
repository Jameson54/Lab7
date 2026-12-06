using System.Text;

namespace Lab7.Services;

public static class CsvParser
{
    public static IReadOnlyList<IReadOnlyList<string>> Parse(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (text.Length > 0 && text[0] == '\uFEFF')
            text = text[1..];

        if (string.IsNullOrWhiteSpace(text))
            return Array.Empty<IReadOnlyList<string>>();

        char delimiter = DetectDelimiter(text);
        var rows = new List<IReadOnlyList<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char ch = text[i];

            if (inQuotes)
            {
                if (ch == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(ch);
                }

                continue;
            }

            if (ch == '"')
            {
                inQuotes = true;
                continue;
            }

            if (ch == delimiter)
            {
                row.Add(field.ToString());
                field.Clear();
                continue;
            }

            if (ch is '\r' or '\n')
            {
                row.Add(field.ToString());
                field.Clear();

                if (row.Any(cell => cell.Length > 0))
                    rows.Add(row);

                row = new List<string>();

                if (ch == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                    i++;

                continue;
            }

            field.Append(ch);
        }

        if (inQuotes)
            throw new DataLoadException("Ошибка CSV: не закрыта кавычка.");

        row.Add(field.ToString());
        if (row.Any(cell => cell.Length > 0))
            rows.Add(row);

        return rows;
    }

    private static char DetectDelimiter(string text)
    {
        int comma = 0;
        int semicolon = 0;
        int tab = 0;
        bool inQuotes = false;

        foreach (char ch in text)
        {
            if (ch == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (inQuotes)
                continue;

            if (ch is '\r' or '\n')
                break;

            switch (ch)
            {
                case ',': comma++; break;
                case ';': semicolon++; break;
                case '\t': tab++; break;
            }
        }

        if (tab > comma && tab > semicolon)
            return '\t';

        return semicolon > comma ? ';' : ',';
    }
}
