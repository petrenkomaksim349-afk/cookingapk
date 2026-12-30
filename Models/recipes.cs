namespace cookingapk.Models;

public class recipes
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string Area { get; set; } = "";
    public string Instructions { get; set; } = "";
    public string Image { get; set; } = "";
    public List<string> Ingredients { get; set; } = new();
}
