using SistemaHabitos.Models;
using SistemaHabitos.Repositories;

namespace SistemaHabitos.Services;

public class HabitService
{
    private readonly HabitRepository _repo;

    public HabitService(HabitRepository repo)
    {
        _repo = repo;
    }

    public void MarcarConcluidoHoje(Habit habit)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Now);

        bool agendado = habit.Frequencia.Contains(hoje.DayOfWeek);

        if (!agendado)
        {
            Console.WriteLine("Esse hábito não estava agendado hoje.");
            return;
        }

        habit.Concluidos.Add(hoje);
        habit.Streak++;

        Console.WriteLine("Hábito marcado como concluído!");
    }

    public void ProcessarQuebra(Habit habit, DateOnly dia)
    {
        bool agendado = habit.Frequencia.Contains(dia.DayOfWeek);
        bool concluido = habit.Concluidos.Contains(dia);

        if (agendado && !concluido)
            habit.Streak = 0;
    }
}
