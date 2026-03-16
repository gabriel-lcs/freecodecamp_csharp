namespace MindHub.Dtos;

public class CreateMetaDto
{
    public required string Titulo { get; set; }

    public DateTime Inicio { get; set; }

    public DateTime Fim { get; set; }

    // IDs dos hábitos que fazem parte da meta
    public List<Guid> HabitosIds { get; set; } = new();
}
