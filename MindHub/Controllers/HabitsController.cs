using Microsoft.AspNetCore.Mvc;
using MindHub.Models;
using MindHub.Repositories;
using MindHub.Services;

namespace MindHub.Controllers;

[ApiController]
[Route("api/habits")]
public class HabitsController : ControllerBase
{
    private readonly HabitRepository _repository;
    private readonly HabitService _service;

    public HabitsController(HabitRepository repository, HabitService service)
    {
        _repository = repository;
        _service = service;
    }

    [HttpPost]
    public IActionResult Criar([FromBody] CreateHabitDto dto)
    {
        Habit habit = new Habit
        {
            Id = Guid.NewGuid(),
            Titulo = dto.Titulo,
            Frequencia = dto.Frequencia,
            Streak = 0,
            Ativo = true
        };

        _repository.Add(habit);

        return Ok(habit);
    }


    [HttpGet]
    public IActionResult ListarHabitos()
    {
        List<Habit> habitos = _repository.GetAll();
        return Ok(habitos);
    }

    [HttpPost("{id}/concluir")]
    public IActionResult ConcluirHoje(Guid id)
    {
        Habit? habit = _repository.GetById(id);

        if (habit == null)
        {
            return NotFound();
        }

        _service.MarcarConcluidoHoje(habit);
        return Ok(habit);
    }
}
