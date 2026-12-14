using Ecommerce.Data;
using Ecommerce.DTOs;
using Ecommerce.Models;
using Ecommerece.DTOs;
using Microsoft.EntityFrameworkCore;
using System;

namespace Ecommerce.Services;

public class ProductService
{
	private readonly AppDbContext _context;
	public ProductService(AppDbContext context)
	{
		_context = context;
	}

	public async Task<List<ProductResponseDTO>> GetAll()
	{
		var products = await _context.Products
			// loads related one-to-one ProductDetail entity
			.Include(p => p.ProductDetail)
			// loads related many-to-one Categort entity
			.Include(p => p.Category)
			// loads related many-to-many Tags collection
			.Include(p => p.Tags)

			// map Product entity into ProductResponseDTO
			.Select(p => MapToDTO(p))
			.ToListAsync();

		return products;
	}

	public async Task<ProductResponseDTO?> GetById(int id) 
	{
		var product = await _context.Products.Where(p => p.Id == id)
			// loads related one-to-one ProductDetail entity
			.Include(p => p.ProductDetail)
			// loads related many-to-one Category entity
			.Include(p => p.Category)
			// loads realted many-to-many Tags collection
			.Include(p => p.Tags)

			.Select(p => MapToDTO(p))
			.FirstOrDefaultAsync();

		return product;
	}

	public async Task<ProductResponseDTO> Create(ProductRequestDTO dto) 
	{
		// many-to-one relationship Product-Category
		var category = await _context.Categories.FindAsync(dto.CategoryId);

		if (category == null)
			throw new Exception("Category with this Id: " + dto.CategoryId + " does not exist");

		// many-to-many relationship Product-Tag
		var tags = await GetValidTagsAsync(dto.TagsIds);

		if (tags == null)
			throw new Exception("Invalid Tag Ids");

		var product = new Product 
		{
			Name = dto.Name,
			Price = dto.Price,
			Category = category,
			Tags = tags
		};

		// one-to-one relationship Product-ProductDetail
		if (dto.ProductDetailDTO != null) 
		{
			product.ProductDetail = new ProductDetail
			{
				Available = dto.ProductDetailDTO.Available,
				CreatedAt = DateTime.Now

            };
		}


		// marks product and its related entities for insertion
		_context.Products.Add(product);

		// executes pending insertion for product and its related entities
		await _context.SaveChangesAsync();

		var productResponse = MapToDTO(product);

		return productResponse;
	}


	public async Task<bool> Update(int id, ProductRequestDTO requestDTO) 
	{
		var product = await _context.Products
			// loads related one-to-one ProductDetail entity
			.Include(p => p.ProductDetail)
			// loads related many-to-many Tags collection
			.Include(p => p.Tags)
			.Where(p => p.Id == id)
			.FirstOrDefaultAsync();


		if (product == null)
			return false;


		product.Name = requestDTO.Name; // equalant to product.setName(requestDTO.getName()) in java
		product.Price = requestDTO.Price;

		// many-to-one relationship
		product.CategoryId = requestDTO.CategoryId;

		// one-to-one relationship
		if (requestDTO.ProductDetailDTO != null)
		{
			product.ProductDetail ??= new ProductDetail();
			product.ProductDetail.Available = requestDTO.ProductDetailDTO.Available;
		} else if (product.ProductDetail != null)
		{
			// removes existing related one-to-one ProductDetail entity before updation
			_context.ProductDetails.Remove(product.ProductDetail);
		}

		// many-to-many relationship
		//removes existing related many-to-many Tags collection before updation
		product.Tags.Clear();

		var tags = await GetValidTagsAsync(requestDTO.TagsIds);

		if (tags == null)
			throw new Exception("Invalid Tag Ids");

		product.Tags = tags;

		// execute update query for product and its related entities
		await _context.SaveChangesAsync();

		return true;

	}

	public async Task<bool> Delete(int id) 
	{
		var product = await _context.Products.FindAsync(id); // equalant to repo.findById(id).orElse(null) in spring boot

		if (product == null)
			return false;

		_context.Products.Remove(product); // marks the entity for deletion

		// related records are handled according to configured cascade rules

		await _context.SaveChangesAsync(); // executes delete query

		return true;

	}

	// Retrieves Tag entities by their IDs.
	private async Task<List<Tag>?> GetValidTagsAsync(List<int> tagIds) 
	{
		// tagIds.stream().distinct().toList();
		var tIds = tagIds.Distinct().ToList();

		// tagRepository.findAllById(tagIds)
		// translates into sql
		var tags = await _context.Tags.Where(t => tIds.Contains(t.Id))
			.ToListAsync();

		return tIds.Count == tags.Count ? tags : null; 

	}

	// Converts Product entity into ProductResponseDTO.
	private static ProductResponseDTO MapToDTO(Product product) 
	{
		var productResponseDTO = new ProductResponseDTO
		{
			Id = product.Id,
			Name = product.Name,
			Price = product.Price,

			// ont-to-one
			ProductDetailDTO = product.ProductDetail == null ? null : new ProductDetailResponseDTO
			{
				Id = product.ProductDetail.Id,
				Available = product.ProductDetail.Available,
				CreatedAt = product.ProductDetail.CreatedAt

			},

			// many-to-one
			CategoryId = product.CategoryId,
			CategoryName = product.Category.Name,

			// many-to-many
			TagsIds = product.Tags.Select(t => t.Id).ToList(),
			TagsNames = product.Tags.Select(t => t.Name).ToList()
		};

		return productResponseDTO;
	}


}
