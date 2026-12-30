using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace cookingapk.Services;

// Рецепти в TheMealDB англійською, тому перекладаємо на українську через безкоштовний MyMemory.
// Якщо переклад не вдався (немає інтернету / ліміт), показуємо оригінал.
public class translator_to_ukrainian
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private static readonly Dictionary<string, string> Cache = new();

    public async Task<string> translateukrainian(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return text;
        if (Cache.TryGetValue(text, out var cached)) return cached;

        try
        {
            var sb = new StringBuilder();
            foreach (var chunk in Split(text, 450))
            {
                var url = "https://api.mymemory.translated.net/get" +
                    $"?q={Uri.EscapeDataString(chunk)}&langpair=en|uk";
                var json = await Http.GetStringAsync(url);
                using var doc = JsonDocument.Parse(json);
                var part = doc.RootElement.GetProperty("responseData")
                              .GetProperty("translatedText").GetString();
                sb.Append(part).Append(' ');
            }
            var result = sb.ToString().Trim();
            Cache[text] = result;
            return result;
        }
        catch
        {
            return text;
        }
    }

    // API приймає ~500 символів за запит, тому ділимо по реченнях
    private static IEnumerable<string> Split(string text, int max)
    {
        var cur = new StringBuilder();
        foreach (var s in Regex.Split(text, @"(?<=[.!?])\s+"))
        {
            if (cur.Length + s.Length + 1 > max && cur.Length > 0)
            {
                yield return cur.ToString().Trim();
                cur.Clear();
            }
            cur.Append(s).Append(' ');
        }
        if (cur.Length > 0) yield return cur.ToString().Trim();
    }
}
