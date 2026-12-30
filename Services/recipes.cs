using System.Text.Json;
using cookingapk.Models;

namespace cookingapk.Services;

// Готова бібліотека рецептів: безкоштовний TheMealDB (рецепти + фото, ключ не потрібен)
public class recipes
{
    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri("https://www.themealdb.com/api/json/v1/1/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task<List<recipes>> SearchAsync(string query)
    {
        var json = await Http.GetStringAsync($"search.php?s={Uri.EscapeDataString(query)}");
        return Parse(json);
    }

    private static List<recipes> Parse(string json)
    {
        var result = new List<recipes>();
        using var doc = JsonDocument.Parse(json);

        if (!doc.RootElement.TryGetProperty("meals", out var meals) ||
            meals.ValueKind != JsonValueKind.Array)
            return result;

        foreach (var m in meals.EnumerateArray())
        {
            string S(string name) =>
                m.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String
                    ? (v.GetString() ?? "") : "";

            var r = new recipes
            {
                Id = S("idMeal"),
                Title = S("strMeal"),
                Category = S("strCategory"),
                Area = S("strArea"),
                Instructions = S("strInstructions"),
                Image = S("strMealThumb")
            };

            for (int i = 1; i <= 20; i++)
            {
                var ing = S($"strIngredient{i}").Trim();
                if (string.IsNullOrEmpty(ing)) continue;
                var amount = S($"strMeasure{i}").Trim();
                r.Ingredients.Add(string.IsNullOrEmpty(amount) ? ing : $"{ing} — {amount}");
            }
            result.Add(r);
        }
        return result;
    }
}
