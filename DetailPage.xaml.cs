using cookingapk.Models;
using cookingapk.Services;

namespace cookingapk;

public partial class DetailPage : ContentPage
{
    private readonly recipes _recipe;
    private readonly translator_to_ukrainian _translator = new();

    public DetailPage(recipes recipe)
    {
        InitializeComponent();
        _recipe = recipe;

        Photo.Source = recipe.Image;
        IngredientsHeader.Text = Strings.Ingredients;
        InstructionsHeader.Text = Strings.Instructions;

        // Спочатку показуємо оригінал, потім підміняємо українським перекладом
        Show(recipe.Title, recipe.Category, recipe.Area,
             recipe.Ingredients, recipe.Instructions);
        Loaded += async (_, _) => await TranslateAsync();
    }

    private void Show(string title, string cat, string area,
                      IEnumerable<string> ingredients, string instructions)
    {
        Title = title;
        TitleLabel.Text = title;
        MetaLabel.Text = $"{cat} • {area}";
        IngredientsLabel.Text = string.Join("\n", ingredients.Select(i => "• " + i));
        InstructionsLabel.Text = instructions;
    }

    private async Task TranslateAsync()
    {
        try
        {
            var title = await _translator.translateukrainian(_recipe.Title);
            var cat = await _translator.translateukrainian(_recipe.Category);
            var area = await _translator.translateukrainian(_recipe.Area);
            var instr = await _translator.translateukrainian(_recipe.Instructions);

            var ings = new List<string>();
            foreach (var i in _recipe.Ingredients)
                ings.Add(await _translator.translateukrainian(i));

            Show(title, cat, area, ings, instr);
        }
        finally
        {
            Busy.IsRunning = false;
        }
    }
}
