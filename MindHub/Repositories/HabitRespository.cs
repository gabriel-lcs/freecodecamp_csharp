using MindHub.Models;

namespace MindHub.Repositories;

public class HabitRepository
{
    private readonly List<Habit> _habitos = new List<Habit>();

    public void Add(Habit habit)
    {
        _habitos.Add(habit);
    }

    public List<Habit> GetAll()
    {
        return _habitos;
    }

    public Habit? GetById(Guid id)
    {
        return _habitos.FirstOrDefault(h => h.Id == id);
    }
}
