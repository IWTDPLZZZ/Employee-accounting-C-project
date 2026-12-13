using EmployeeAccounting.Api.Contracts;
using EmployeeAccounting.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAccounting.Api.Controllers;

[ApiController]
[Route("api/dictionaries")]
public class DictionariesController : ControllerBase
{
    private readonly IDictionaryRepository _dictionaries;

    public DictionariesController(IDictionaryRepository dictionaries)
    {
        _dictionaries = dictionaries;
    }

    [HttpGet("departments")]
    [ProducesResponseType(typeof(List<DepartmentDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DepartmentDto>>> GetDepartments(CancellationToken cancellationToken = default)
    {
        var items = await _dictionaries.GetDepartmentsAsync(cancellationToken);
        return Ok(items.Select(x => new DepartmentDto(x.Id, x.Name)).ToList());
    }

    [HttpGet("posts")]
    [ProducesResponseType(typeof(List<PostDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PostDto>>> GetPosts(CancellationToken cancellationToken = default)
    {
        var items = await _dictionaries.GetPostsAsync(cancellationToken);
        return Ok(items.Select(x => new PostDto(x.Id, x.Name, x.Description)).ToList());
    }

    [HttpGet("cities")]
    [ProducesResponseType(typeof(List<CityDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CityDto>>> GetCities(CancellationToken cancellationToken = default)
    {
        var items = await _dictionaries.GetCitiesAsync(cancellationToken);
        return Ok(items.Select(x => new CityDto(x.Id, x.Name)).ToList());
    }
}
