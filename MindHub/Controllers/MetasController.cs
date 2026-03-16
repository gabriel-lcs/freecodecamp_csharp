using Microsoft.AspNetCore.Mvc;
using MindHub.Models;
using MindHub.Repositories;
using MindHub.Services;
using MindHub.Dtos;

namespace MindHub.Controllers;

[ApiController]
[Route("api/metas")]
public class MetasController : ControllerBase
{
    private readonly MetaRepository _repository;
    private readonly MetaService _service;
    private readonly HabitRepository _habitRepository;

    public MetasController(
        MetaRepository repository,
        MetaService service,
        HabitRepository habitRepository)
    {
        _repository = repository;
        _service = service;
        _habitRepository = habitRepository;
    }

    [HttpPost]
    public IActionResult CriarMeta(CreateMetaDto dto)
    {
        List<Habit> habitos = new();

        foreach (Guid habitId in dto.HabitosIds)
        {
            Habit? habit = _habitRepository.GetById(habitId);

            if (habit != null)
            {
                habitos.Add(habit);
            }
        }

        Meta meta = new Meta
        {
            Id = Guid.NewGuid(),
            Titulo = dto.Titulo,
            DataInicio = DateOnly.FromDateTime(dto.Inicio),
            DataFim = DateOnly.FromDateTime(dto.Fim),
            Habitos = habitos
        };

        _repository.Add(meta);
        return Ok(meta);

    }

    [HttpGet]
    public IActionResult ListarMetas()
    {
        return Ok(_repository.GetAll());
    }

    [HttpGet("{id}/progresso")]
    public IActionResult Progresso(Guid id)
    {
        Meta? meta = _repository.GetAll().FirstOrDefault(m => m.Id == id);

        if (meta == null)
        {
            return NotFound();
        }

        double progresso = _service.CalcularProgresso(meta);
        return Ok(progresso);
    }
}
