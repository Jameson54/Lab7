using System.Globalization;

namespace Lab7.Services;

public static class NumberParser
{
    private static readonly CultureInfo[] Cultures =
    {
        CultureInfo.CurrentCulture,
        CultureInfo.InvariantCulture,
        CultureInfo.GetCultureInfo("ru-RU"),
        CultureInfo.GetCultureInfo("en-US")
    };

    public static bool TryParse(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        string prepared = text
            .Trim()
            .Replace('\u00A0', ' ')
            .Replace('\u2212', '-')
            .Replace('−', '-');

        foreach (string candidate in new[] { prepared, prepared.Replace(" ", string.Empty) })
        {
            foreach (CultureInfo culture in Cultures)
            {
                if (double.TryParse(candidate, NumberStyles.Float, culture, out value) &&
                    double.IsFinite(value))
                {
                    return true;
                }
            }
        }

        value = 0;
        return false;
    }
}
