namespace AsynchronousRecipes;

class Program
{
    // Initial method to load recipe details
    public static async Task LoadRecipeDetailsAsync(Recipe recipe, CancellationToken cancellationToken = default)
    {
        try
        {
            Console.WriteLine($"Loading details for {recipe}...");
            // Start both requests before awaiting either one so they can run concurrently.
            Task<List<string>> ingredientsTask = RecipeAPI.GetIngredientsAsync(recipe.Id, cancellationToken);
            Task<List<string>> instructionsTask = RecipeAPI.GetInstructionsAsync(recipe.Id, cancellationToken);

            // Wait for both requests and collect their results in the same order as the tasks.
            List<string>[] results = await Task.WhenAll(ingredientsTask, instructionsTask);
            
            recipe.Ingredients = results[0];
            Console.WriteLine($"Loaded ingredients for {recipe}");
        
            recipe.Instructions = results[1];
            Console.WriteLine($"Loaded instructions for {recipe}");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"Loading details for recipe {recipe.Id} was cancelled.");
            // Let the caller decide how to handle cancellation.
            throw;
        }
    }
    
    public static async Task<Recipe> FetchRecipeAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            Console.WriteLine($"Loading recipe details for id {id}...");
            var recipe = await RecipeAPI.GetRecipeAsync(id, cancellationToken);
            Console.WriteLine($"Loaded recipe details for id {id}");
            return recipe;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"Recipe {id} fetch was canceled.");
            // Preserve cancellation rather than treating it as a successful fetch.
            throw;
        }
    } 

    public static async Task Main(string[] args)
    {
        // Your implementation here
        Console.WriteLine("Starting Recipe Application...");
        
        // Cancel operations five seconds after this source is created.
        // The same token is used for both recipe attempts below.
        CancellationTokenSource tokensource = new CancellationTokenSource(5000);
        
        Recipe recipe;
        try
        {
            recipe = await FetchRecipeAsync(1, tokensource.Token);
            await LoadRecipeDetailsAsync(recipe, tokensource.Token);
        }
        catch (KeyNotFoundException)
        {
            Console.WriteLine("Error: Recipe not found.");
            recipe = new Recipe { Id = 0, Name = "Empty Recipe" };
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Recipe operation was canceled due to the timeout.");
            recipe = new Recipe { Id = 0, Name = "Empty Recipe" };
        }
        recipe.Display();
        
        try
        {
            recipe = await FetchRecipeAsync(2, tokensource.Token);
            await LoadRecipeDetailsAsync(recipe, tokensource.Token);
        }
        catch (KeyNotFoundException)
        {
            Console.WriteLine("Error: Recipe not found.");
            recipe = new Recipe { Id = 0, Name = "Empty Recipe" };
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Recipe operation was canceled due to the timeout.");
            recipe = new Recipe { Id = 0, Name = "Empty Recipe" };
        }
        recipe.Display();
    }
}