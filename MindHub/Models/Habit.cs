namespace MindHub.Models;

public class Habit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public List<DayOfWeek> Frequencia { get; set; } = new List<DayOfWeek>();
    public int Streak { get; set; } = 0;
    public bool Ativo { get; set; } = true;
    public HashSet<DateOnly> Concluidos { get; set; } = new HashSet<DateOnly>();
}
