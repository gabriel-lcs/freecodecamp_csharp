namespace MindHub.Models;

public class Meta
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public DateOnly DataInicio { get; set; }
    public DateOnly DataFim { get; set; }
    public List<Habit> Habitos { get; set; } = new List<Habit>();
}
