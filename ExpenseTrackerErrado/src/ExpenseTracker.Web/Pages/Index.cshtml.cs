using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

public class ExpenseDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class IndexModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public IndexModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public int TotalExpenses { get; set; }
    public decimal TotalAmount { get; set; }
    public string CurrentMonth { get; set; } = string.Empty;
    public List<ExpenseDto> RecentExpenses { get; set; } = new();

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
                var expenses = JsonSerializer.Deserialize<List<ExpenseDto>>(json, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                }) ?? new();

                TotalExpenses = expenses.Count;
                TotalAmount = expenses.Sum(e => e.Amount);
                CurrentMonth = DateTime.Now.ToString("MMMM/yyyy");
                RecentExpenses = expenses.Take(5).ToList();
            }
        }
        catch
        {
            // Se der erro, deixa valores padrão
            TotalExpenses = 0;
            TotalAmount = 0;
            CurrentMonth = DateTime.Now.ToString("MMMM/yyyy");
            RecentExpenses = new();
        }
    }
}