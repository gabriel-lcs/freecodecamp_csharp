using SistemaHabitos.Models;

namespace SistemaHabitos.Repositories;

public class MetaRepository
{
    public List<Meta> Metas { get; set; } = new();

    public void Add(Meta meta) => Metas.Add(meta);
}