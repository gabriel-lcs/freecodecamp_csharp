using FinanceControl.Application.DTOs;
using FinanceControl.Domain.Entities;
using FinanceControl.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FinanceControl.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoriesController(ICategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponseDto>>> GetAll()
    {
        var categories = await _repository.GetAllAsync();
        var response = categories.Select(c => new CategoryResponseDto(
            c.Id, c.Name, c.Description, c.Color, c.CreatedAt));
        
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryResponseDto>> GetById(Guid id)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null)
            return NotFound();

        var response = new CategoryResponseDto(
            category.Id, category.Name, category.Description, 
            category.Color, category.CreatedAt);
        
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponseDto>> Create(
        [FromBody] CreateCategoryDto dto)
    {
        try
        {
            var category = new Category(dto.Name, dto.Description, dto.Color);
            await _repository.AddAsync(category);
            await _unitOfWork.CommitAsync();

            var response = new CategoryResponseDto(
                category.Id, category.Name, category.Description, 
                category.Color, category.CreatedAt);

            return CreatedAtAction(nameof(GetById), new { id = category.Id }, response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}