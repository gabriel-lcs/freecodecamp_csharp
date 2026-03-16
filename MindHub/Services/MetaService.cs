using MindHub.Models;

namespace MindHub.Services;

public class MetaService
{
    public double CalcularProgresso(Meta meta)
    {
        int totalDias = 0;
        int diasConcluidos = 0;

        foreach (Habit habit in meta.Habitos)
        {
            DateOnly dia = meta.DataInicio;

            while (dia <= meta.DataFim)
            {
                if (habit.Frequencia.Contains(dia.DayOfWeek))
                {
                    totalDias++;

                    if (habit.Concluidos.Contains(dia))
                    {
                        diasConcluidos++;
                    }
                }

                dia = dia.AddDays(1);
            }
        }

        if (totalDias == 0)
        {
            return 0;
        }

        return Math.Round((double)diasConcluidos / totalDias * 100, 2);
    }
}
