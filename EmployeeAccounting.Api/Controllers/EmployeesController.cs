using EmployeeAccounting.Api.Contracts;
using EmployeeAccounting.Application.Models;
using EmployeeAccounting.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAccounting.Api.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeService _employees;
    private readonly EmployeeDocumentService _documents;

    public EmployeesController(EmployeeService employees, EmployeeDocumentService documents)
    {
        _employees = employees;
        _documents = documents;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<EmployeeListItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<EmployeeListItemDto>>> GetAll(
        [FromQuery] string? fullName,
        [FromQuery] DateTime? birthDateFrom,
        [FromQuery] DateTime? birthDateTo,
        [FromQuery] int? departmentId,
        [FromQuery] int? postId,
        [FromQuery] bool includeDismissed = false,
        CancellationToken cancellationToken = default)
    {
        if (birthDateFrom != null && birthDateTo != null && birthDateFrom.Value.Date > birthDateTo.Value.Date)
        {
            return BadRequest(new { errors = new[] { "Дата «с» не может быть позже даты «по»." } });
        }

        var criteria = new EmployeeSearchCriteria
        {
            FullName = fullName,
            BirthDateFrom = birthDateFrom?.Date,
            BirthDateTo = birthDateTo?.Date,
            DepartmentId = departmentId,
            PostId = postId,
            IncludeDismissed = includeDismissed
        };

        var items = await _employees.GetFilteredAsync(criteria, cancellationToken);
        return Ok(items.Select(x => x.ToListItemDto()).ToList());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmployeeDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDetailsDto>> GetById(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByIdAsync(id, cancellationToken);
        if (employee == null)
        {
            return NotFound();
        }

        return Ok(employee.ToDetailsDto());
    }

    [HttpGet("{id:int}/document")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocument(int id, CancellationToken cancellationToken = default)
    {
        var result = await _documents.GenerateEmployeeCardAsync(id, cancellationToken);
        if (result == null)
        {
            return NotFound();
        }

        return File(
            result.Value.Content,
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            result.Value.FileName);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EmployeeDetailsDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EmployeeDetailsDto>> Create(
        [FromBody] SaveEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var employee = request.ToEntity();
        var errors = await _employees.CreateAsync(employee, cancellationToken);
        if (errors.Count > 0)
        {
            return BadRequest(new { errors });
        }

        var created = await _employees.GetByIdAsync(employee.Id!.Value, cancellationToken);
        var dto = (created ?? employee).ToDetailsDto();
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SaveEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        var existing = await _employees.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            return NotFound();
        }

        var employee = request.ToEntity(id);
        var errors = await _employees.UpdateAsync(employee, cancellationToken);
        if (errors.Count > 0)
        {
            return BadRequest(new { errors });
        }

        return NoContent();
    }

    [HttpPatch("{id:int}/dismiss")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Dismiss(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _employees.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            return NotFound();
        }

        await _employees.DismissAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _employees.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            return NotFound();
        }

        await _employees.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
