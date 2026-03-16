using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

public class ExpensesIndexModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ExpensesIndexModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public List<ExpenseDto> Expenses { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:5170");

            var response = await client.GetAsync("/api/expenses");
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Expenses = JsonSerializer.Deserialize<List<ExpenseDto>>(json, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                }) ?? new();
            }
        }
        catch
        {
            Expenses = new();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:5170");

            await client.DeleteAsync($"/api/expenses/{id}");
        }
        catch
        {
            // Ignora erro
        }

        return RedirectToPage();
    }
}