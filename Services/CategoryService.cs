using Ecommerce.Data;
using Ecommerce.DTOs;
using Ecommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Services;

    public class CategoryService
    {
        private readonly AppDbContext _appDbContext;

        public CategoryService(AppDbContext appDbContext) 
        {
            _appDbContext = appDbContext;
        }
 
    // equalant to repository.findAll() in spring boot
    public async Task<List<CategoryResponseDTO>> GetAll() 
    {
        var categories = await _appDbContext.Categories
            // stream().map(c -> new Category()).toList();
            // EF Core translate this projection into SQL
            .Select(c => new CategoryResponseDTO
            {
                Id = c.Id,
                Name = c.Name
            })
            .ToListAsync(); // returns query result as list

        return categories;
        
    }

    public async Task<CategoryResponseDTO?> GetById(int id) 
    {
        var category = await _appDbContext.Categories
            // stream().filter(c -> c.getId() == id)
            .Where(c => c.Id == id)
            .Select(c => new CategoryResponseDTO
            {
                Id = c.Id,
                Name = c.Name
            })
            // first object from sequence orElse(null)
            .FirstOrDefaultAsync();

        return category;
    }


    // equalant to repository.save(category); in spring boot
    public async Task<CategoryResponseDTO> Create(CategoryRequestDTO dto) 
    {
        // dto to entity
        var category = new Category
        {
            Name = dto.Name
        };

        // marks entity for insertion
        _appDbContext.Categories.Add(category);

        // execute pending insertion query and retrieve generated entity Id 
        await _appDbContext.SaveChangesAsync();


        // entity to dto
        var response = new CategoryResponseDTO 
        {
            Id = category.Id,
            Name = category.Name
        };

        return response;
    }

    public async Task<bool> Update(int id, CategoryRequestDTO dto) 
    {
        // equalant to repository.findById(id).orElse(null) in spring boot
        var category = await _appDbContext.Categories.FindAsync(id);

        if (category == null)
            return false;

        // category.setName(dto.getName());
        category.Name = dto.Name;

        // executes pending update query
        await _appDbContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Delete(int id) 
    {
        // equalant to repository.findById(id).orElse(null); 
        var category = await _appDbContext.Categories.FindAsync(id);

        if (category == null)
            return false;

        // Marks entity for deletion
        _appDbContext.Categories.Remove(category);

        // executes pending delete query
        await _appDbContext.SaveChangesAsync();

        return true;
    }
}
