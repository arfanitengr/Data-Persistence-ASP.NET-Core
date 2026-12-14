using Ecommerce.Services;
using Ecommerece.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Controllers;

[ApiController] // similar to @RestController in spring boot
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;

    public ProductsController(ProductService productService) 
    {
        _productService = productService;
    }

    [HttpGet] // equalant to @GetMapping in spring boot
    // IActionResult represents an HTTP action result
    // and similar to ResponseEntity<?> in spring boot
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAll();

        // Ok() returns http 200 with response body
        // Ok() is similar to ResponseEntity.ok(products)
        return Ok(products);
    }

    [HttpGet("{id}")] // equalant to @GetMapping("/{id}") in spring boot
    public async Task<IActionResult> GetById(int id) // asp.net core auto binds the URL route value to parameter id
                                                     // equalant to getById(@PathVariable int id) in spring boot
    {
        var product = await _productService.GetById(id);

        if (product == null)
            // return http 404
            // equalant to ResponseEntity.notFound().build()
            return NotFound();

        return Ok(product);
    }

    [HttpPost] // equalant to @PostMapping in spring boot
    public async Task<IActionResult> Create(ProductRequestDTO dto) // asp.net core binds json request body to dto
                                                                   // equalant to @RequestBody ProductRequestDTO in spring boot
    {
        var response = await _productService.Create(dto);


        // CreatedAtAction() returns http 201 and generates location header pointing to GetById action
        // equalant of ResponseEntity.created(uri).body(response)
        return CreatedAtAction(
            nameof(GetById),
            new { id = response.Id },
            response
            );
    }

    [HttpPut("{id}")] // equalant to @PutMapping("/{id}")
    // asp.net core binds URL id value to id parameter and json request body to dto
    public async Task<IActionResult> Update(int id, ProductRequestDTO dto) 
    {
        var updated = await _productService.Update(id, dto);

        if (!updated)
            return NotFound();

        // NoContent() returns HTTP 204
        // equalant to ResponseBody.noContent().build()
        return NoContent();
    }

    [HttpDelete("{id}")] // equalant to @DeleteMapping("/{id}")
    //asp.net core binds URL id value to id parameter
    // equalant to @PathVariable int id in spring boot
    public async Task<IActionResult> Delete(int id) 
    {
        var deleted = await _productService.Delete(id);

        if (!deleted)
            // ResponseEntity.notFound().build()
            return NotFound(); // returns HTTP 404
            

        // equalant to ResponseEntity.noContent().build()
        return NoContent(); // returns HTTP 204
    }
}
