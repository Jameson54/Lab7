using System.Net;
using System.Text.RegularExpressions;

namespace Lab7.Services;

public static class GoogleSheetsLoader
{
    private static readonly HttpClient Client = CreateClient();
    private static readonly Regex SheetIdRegex = new("^[A-Za-z0-9_-]{20,}$", RegexOptions.Compiled);

    public static async Task<DataLoadResult> LoadAsync(string urlOrId, CancellationToken cancellationToken = default)
    {
        string csvUrl = BuildCsvUrl(urlOrId);

        try
        {
            using var response = await Client.GetAsync(csvUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);

            Uri? finalUri = response.RequestMessage?.RequestUri;
            if (finalUri is not null &&
                finalUri.Host.Contains("accounts.google.com", StringComparison.OrdinalIgnoreCase))
            {
                throw new DataLoadException(
                    "Google требует авторизацию. Откройте таблицу доступом «Все, у кого есть ссылка» " +
                    "или опубликуйте её: Файл → Поделиться → Опубликовать в интернете.");
            }

            if (!response.IsSuccessStatusCode)
            {
                string hint = response.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized
                    ? "Проверьте, что доступ к таблице открыт по ссылке или она опубликована."
                    : "Проверьте ссылку и подключение к интернету.";

                throw new DataLoadException(
                    $"Google Таблица вернула ошибку {(int)response.StatusCode} ({response.ReasonPhrase}). {hint}");
            }

            string? mediaType = response.Content.Headers.ContentType?.MediaType;
            if (mediaType is not null &&
                mediaType.Contains("html", StringComparison.OrdinalIgnoreCase))
            {
                throw new DataLoadException(
                    "Вместо CSV получена HTML-страница. Скорее всего, таблица закрыта. " +
                    "Откройте доступ по ссылке или опубликуйте таблицу и повторите загрузку.");
            }

            string text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            if (LooksLikeHtml(text))
            {
                throw new DataLoadException(
                    "Вместо CSV получена HTML-страница. Проверьте доступ к Google Таблице.");
            }

            return CsvDataLoader.LoadText(text, "Google Таблица");
        }
        catch (DataLoadException)
        {
            throw;
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DataLoadException("Истекло время ожидания ответа Google. Проверьте подключение к интернету.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new DataLoadException($"Не удалось загрузить Google Таблицу: {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new DataLoadException($"Ошибка загрузки Google Таблицы: {ex.Message}", ex);
        }
    }

    public static string BuildCsvUrl(string urlOrId)
    {
        if (string.IsNullOrWhiteSpace(urlOrId))
            throw new DataLoadException("Введите ссылку на Google Таблицу.");

        string input = urlOrId.Trim();

        if (SheetIdRegex.IsMatch(input))
        {
            return $"https://docs.google.com/spreadsheets/d/{input}/export?format=csv";
        }

        if (!Uri.TryCreate(input, UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new DataLoadException("Ссылка должна начинаться с http:// или https://.");
        }

        if (HasCsvQuery(uri))
            return uri.ToString();

        if (!uri.Host.Contains("docs.google.com", StringComparison.OrdinalIgnoreCase) &&
            !uri.Host.Contains("googleusercontent.com", StringComparison.OrdinalIgnoreCase))
        {
            return uri.ToString();
        }

        string path = uri.AbsolutePath;

        if (path.Contains("/spreadsheets/d/e/", StringComparison.OrdinalIgnoreCase))
        {
            string baseUrl = uri.GetLeftPart(UriPartial.Path);
            if (baseUrl.EndsWith("pubhtml", StringComparison.OrdinalIgnoreCase))
                baseUrl = baseUrl[..^"pubhtml".Length] + "pub";
            else if (!baseUrl.EndsWith("/pub", StringComparison.OrdinalIgnoreCase))
                baseUrl += "/pub";

            string gid = GetGid(uri);
            return string.IsNullOrEmpty(gid)
                ? baseUrl + "?output=csv"
                : baseUrl + "?output=csv&gid=" + Uri.EscapeDataString(gid);
        }

        string[] segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        int dIndex = Array.FindIndex(segments, segment => string.Equals(segment, "d", StringComparison.OrdinalIgnoreCase));
        if (dIndex < 0 || dIndex + 1 >= segments.Length)
            throw new DataLoadException("Не удалось определить идентификатор Google Таблицы из ссылки.");

        string spreadsheetId = segments[dIndex + 1];
        string gidValue = GetGid(uri);
        string exportUrl = $"https://docs.google.com/spreadsheets/d/{spreadsheetId}/export?format=csv";
        if (!string.IsNullOrEmpty(gidValue))
            exportUrl += "&gid=" + Uri.EscapeDataString(gidValue);

        return exportUrl;
    }

    private static bool HasCsvQuery(Uri uri)
    {
        string query = uri.Query.ToLowerInvariant();
        return query.Contains("output=csv") ||
               query.Contains("format=csv") ||
               query.Contains("tqx=out%3acsv") ||
               query.Contains("tqx=out:csv");
    }

    private static string GetGid(Uri uri)
    {
        string gid = GetQueryValue(uri.Query, "gid");
        if (!string.IsNullOrEmpty(gid))
            return gid;

        string fragment = uri.Fragment.TrimStart('#');
        return GetQueryValue("?" + fragment, "gid");
    }

    private static string GetQueryValue(string query, string key)
    {
        foreach (string pair in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            int separator = pair.IndexOf('=');
            if (separator <= 0)
                continue;

            string name = Uri.UnescapeDataString(pair[..separator]);
            if (string.Equals(name, key, StringComparison.OrdinalIgnoreCase))
                return Uri.UnescapeDataString(pair[(separator + 1)..]);
        }

        return string.Empty;
    }

    private static bool LooksLikeHtml(string text)
    {
        string trimmed = text.TrimStart();
        return trimmed.StartsWith("<!DOCTYPE", StringComparison.OrdinalIgnoreCase) ||
               trimmed.StartsWith("<html", StringComparison.OrdinalIgnoreCase) ||
               trimmed.StartsWith("<script", StringComparison.OrdinalIgnoreCase);
    }

    private static HttpClient CreateClient()
    {
        var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(40)
        };

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Lab7/1.0");
        client.DefaultRequestHeaders.Accept.ParseAdd("text/csv,text/plain;q=0.9,*/*;q=0.8");
        return client;
    }
}
