using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;

public class CreateModel : PageModel
{
    private readonly IHttpClientFactory _httpClientFactory;

    public CreateModel(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public decimal Amount { get; set; }
        
        [Required]
        public DateTime Date { get; set; } = DateTime.Now;
        
        [Required]
        public string Category { get; set; } = string.Empty;
    }

    public void OnGet()
    {
        Input.Date = DateTime.Now;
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

            var response = await client.PostAsync("/api/expenses", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Expenses/Index");
            }
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "Erro ao criar despesa");
        }

        return Page();
    }
}