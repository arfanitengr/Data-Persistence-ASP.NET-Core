using Ecommerce.DTOs;
using Ecommerce.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers;

[ApiController] // similar to @RestController in spring boot
[Route("api/[controller]")] // @RequestMapping("api/categories")
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _categoryService;

    public CategoriesController(CategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet] // @GetMapping
    // IActionResult represents an HTTP action result
    // and similar to ResponseEntity<?>
    public async Task<IActionResult> GetAll()
    {
        var categories = await _categoryService.GetAll();

        // Ok() returns http 200 with response body
        // ResponseEntity.ok(categories)
        return Ok(categories);
    }

    [HttpGet("{id}")] // @GetMapping("/{id}")
    // getById(@PathVariable int id) in spring boot
    public async Task<IActionResult> GetById(int id) // asp.net core auto binds url path variable id value to parameter id
    {
        var category = await _categoryService.GetById(id);

        if (category == null)
            // returns http 404
            // ResponseEntity.notFound().build();
            return NotFound();

        // Ok() returns http 200 with response body
        // ResponseEntity.ok(category);
        return Ok(category);
    }

    [HttpPost] // @PostMapping
    // asp.net core binds json request body to dto
    // equailent to create(@RequestBody CategoryRequestDTO dto) in spring boot
    public async Task<IActionResult> Create(CategoryRequestDTO dto)
    {
        var response = await _categoryService.Create(dto);

        // returns http 201 and generates location header pointing to GetById
        // ResponseEntity.created(uri).body(response)
        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response
        );
    }

    [HttpPut("{id}")] // @PutMapping("/{id}")
    // asp.net core binds url path variable id value to parameter id and json request body to dto 
    public async Task<IActionResult> Update(int id, CategoryRequestDTO dto) 
    {
        var updated = await _categoryService.Update(id, dto);

        if (!updated)
            // returns http 404
            return NotFound();

        // returns http 204
        // ResponseEntity.noContent().build()
        return NoContent();
    }

    [HttpDelete("{id}")] // @DeleteMapping("/{id}")
    // asp.net core auto binds url path variable id to parameter id
    public async Task<IActionResult> Delete(int id) 
    {
        var deleted = await _categoryService.Delete(id);

        if (!deleted)
            // returns http 404
            return NotFound();

        // returns http 204
        // ResponseEntity.noContent().build();
        return NoContent();
    }
}
