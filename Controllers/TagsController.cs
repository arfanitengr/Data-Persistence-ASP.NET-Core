using Ecommerce.DTOs;
using Ecommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly TagService _tagService;

    public TagsController(TagService tagService) 
    {
        _tagService = tagService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() 
    {
        var tags = await _tagService.GetAll();

        return Ok(tags); 
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) 
    {
        var tag = await _tagService.GetById(id);

        if (tag == null)
            NotFound();

        return Ok(tag);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TagRequestDTO dto) 
    {
        var response = await _tagService.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new {id = response.Id },
            response
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TagRequestDTO dto) 
    {
        var updated = await _tagService.Update(id, dto);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) 
    {
        var deleted = await _tagService.Delete(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
