using System.Text.Json;
using CurveCollect.APP.Views.Curves.Model;

namespace CurveCollect.APP.Views.Curves.helper;

public static class RecipeManager
{
    private static readonly JsonSerializerOptions? Options = new JsonSerializerOptions()
    {
        WriteIndented = true,
        IncludeFields = true
    };

    public static void SaveRecipe(CurveRecipe recipe)
    {
        if (string.IsNullOrEmpty(recipe.ProductName))
        {
            throw new Exception("Product name is empty");
        }
        string filePath = RecipePathHelper.GetRecipeFilePath(recipe.ProductName);
        string json = JsonSerializer.Serialize(recipe, Options);
        File.WriteAllText(filePath, json);
    }

    public static CurveRecipe? LoadRecipe(string productName)
    {
        string filePath = RecipePathHelper.GetRecipeFilePath(productName);
        if (!File.Exists(filePath))
        {
            return null;
        }
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<CurveRecipe>(json, Options);
    }
    
    public static List<CurveRecipe> LoadAllRecipes()
    {
        List<CurveRecipe> recipes = new();
        string dir = RecipePathHelper.GetRecipeDirectory();
        foreach (var file in Directory.GetFiles(dir, "*.json"))
        {
            string json = File.ReadAllText(file);
            var recipe = JsonSerializer.Deserialize<CurveRecipe>(json);
            if (recipe != null)
                recipes.Add(recipe);
        }
        return recipes;
    }
}