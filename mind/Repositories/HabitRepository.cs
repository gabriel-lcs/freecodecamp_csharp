using SistemaHabitos.Models;

namespace SistemaHabitos.Repositories;

public class HabitRepository
{
    public List<Habit> Habitos { get; set; } = new();

    public void Add(Habit habit) => Habitos.Add(habit);

    public List<Habit> GetAtivos() =>
        Habitos.Where(h => h.Ativo).ToList();
}