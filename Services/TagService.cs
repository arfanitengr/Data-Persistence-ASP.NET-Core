using Ecommerce.Data;
using Ecommerce.DTOs;
using Ecommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Services;

public class TagService
{
    // private final AppDbContext appDbContext;
    private readonly AppDbContext _appDbContext;

    // constructor injection
    public TagService(AppDbContext appDbContext) 
    {
        _appDbContext = appDbContext;
    }

    // Task is equailant to ResponseEntity<?> in Java spring boot
    public async Task<List<TagResponseDTO>> GetAll() 
    {
        var response = await _appDbContext.Tags
            // stream().map(tag -> mapToDTO(tag))
            // EF Core translates this projection to sql
            .Select(tag => MapToDTO(tag))
            // toList();
            // retrieving query result as list
            .ToListAsync();

        return response;
    }

    public async Task<TagResponseDTO?> GetById(int id) 
    {
        var dto = await _appDbContext.Tags
            // tagRepository.findById(id)orElse(null)
            // stream().filter(tag -> tag.getId() == id)
            .Where(tag => tag.Id == id)
            .Select(tag => MapToDTO(tag))
            // returns first object of sequence or null if sequence has no objects
            .FirstOrDefaultAsync();

        return dto;
    }

    public async Task<TagResponseDTO> Create(TagRequestDTO requestDTO) 
    {
        var tag = new Tag
        {
            Name = requestDTO.Name
        };

        // marks tag for insertion
        _appDbContext.Tags.Add(tag);

        // executes pending insertion query and retrieve generated Id
        await _appDbContext.SaveChangesAsync();

        return MapToDTO(tag);
    }

    // equailent to boolean in Java
    public async Task<bool> Update(int id, TagRequestDTO requestDTO) 
    {
        var tag = await _appDbContext.Tags
            // findById(id).orElse(null);
            .FindAsync(id);

        if (tag == null)
            return false;

        // tag.setName(requestDTO.getName())
        tag.Name = requestDTO.Name;

        // executes pending update query
        await _appDbContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Delete(int id) 
    {
        var tag = await _appDbContext.Tags.FindAsync(id);

        if (tag == null)
            return false;

        // marks tag for deletion
        _appDbContext.Tags.Remove(tag);

        // executes pending delete query
        await _appDbContext.SaveChangesAsync();

        return true;
    }

    // converts Tag entity into TagResponseDTO
    private static TagResponseDTO MapToDTO(Tag tag)
    {
        return new TagResponseDTO 
        {
            Id = tag.Id,
            Name = tag.Name
        };
    }
}
