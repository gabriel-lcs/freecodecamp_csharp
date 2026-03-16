namespace SistemaHabitos.Models;

public class Habit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Titulo { get; set; }
    public List<DayOfWeek> Frequencia { get; set; } = new();
    public int Streak { get; set; } = 0;
    public bool Ativo { get; set; } = true;

    // Dias concluídos
    public HashSet<DateOnly> Concluidos { get; set; } = new();
}