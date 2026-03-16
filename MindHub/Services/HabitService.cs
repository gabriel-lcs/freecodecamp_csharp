using MindHub.Models;
using MindHub.Repositories;

namespace MindHub.Services;

public class HabitService
{
    private readonly HabitRepository _repository;

    public HabitService(HabitRepository repository)
    {
        _repository = repository;
    }

    public void MarcarConcluidoHoje(Habit habit)
    {
        DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);

        if (!habit.Frequencia.Contains(hoje.DayOfWeek))
        {
            return;
        }

        habit.Concluidos.Add(hoje);
        habit.Streak++;
    }
}
