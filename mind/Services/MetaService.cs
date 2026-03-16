using SistemaHabitos.Models;
using SistemaHabitos.Repositories;

namespace SistemaHabitos.Services;

public class MetaService
{
    private readonly MetaRepository _repo;
    private readonly HabitRepository _habitRepo;

    public MetaService(MetaRepository repo, HabitRepository habitRepo)
    {
        _repo = repo;
        _habitRepo = habitRepo;
    }

    public Meta CriarMeta(string titulo, DateOnly inicio, DateOnly fim, List<Habit> habitos)
    {
        var meta = new Meta
        {
            Titulo = titulo,
            DataInicio = inicio,
            DataFim = fim,
            Habitos = habitos
        };

        _repo.Add(meta);
        return meta;
    }

    public double CalcularProgresso(Meta meta)
    {
        int totalDias = 0;
        int diasConcluidos = 0;

        foreach (var habit in meta.Habitos)
        {
            var dia = meta.DataInicio;

            while (dia <= meta.DataFim)
            {
                if (habit.Frequencia.Contains(dia.DayOfWeek))
                {
                    totalDias++;

                    if (habit.Concluidos.Contains(dia))
                        diasConcluidos++;
                }

                dia = dia.AddDays(1);
            }
        }

        if (totalDias == 0) return 0;

        return Math.Round((double)diasConcluidos / totalDias * 100, 2);
    }

    public string Status(Meta meta)
    {
        var hoje = DateOnly.FromDateTime(DateTime.Now);
        var progresso = CalcularProgresso(meta);

        if (hoje < meta.DataFim)
            return "Em andamento";

        if (progresso >= 100)
            return "Concluída";

        return "Falha";
    }
}
