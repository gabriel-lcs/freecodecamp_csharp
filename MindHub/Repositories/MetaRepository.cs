using MindHub.Models;

namespace MindHub.Repositories;

public class MetaRepository
{
    private readonly List<Meta> _metas = new List<Meta>();

    public void Add(Meta meta)
    {
        _metas.Add(meta);
    }

    public List<Meta> GetAll()
    {
        return _metas;
    }
}
