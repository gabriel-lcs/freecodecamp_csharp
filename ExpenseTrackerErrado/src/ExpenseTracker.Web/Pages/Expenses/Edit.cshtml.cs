using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;

public class EditModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EditModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        public Guid Id { get; set; }
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public decimal Amount { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        public string Category { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:5170");

            var response = await client.GetAsync($"/api/expenses/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var expense = JsonSerializer.Deserialize<ExpenseDto>(json, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });

                if (expense != null)
                {
                    Input = new InputModel
                    {
                        Id = expense.Id,
                        Description = expense.Description,
                        Amount = expense.Amount,
                        Date = expense.Date,
                        Category = expense.Category
                    };
                    return Page();
                }
            }
        }
        catch
        {
            // Ignora erro
        }

        return NotFound();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:5170");

            var dto = new
            {
                description = Input.Description,
                amount = Input.Amount,
                date = Input.Date,
                category = Input.Category
            };

            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"/api/expenses/{Input.Id}", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Expenses/Index");
            }
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Erro ao atualizar despesa");
        }

        return Page();
    }
}