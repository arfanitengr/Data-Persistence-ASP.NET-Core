using Ecommerce.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Data;

public class AppDbContext: DbContext

{
	public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
	{
	}

	public DbSet<Product> Products => Set<Product>();

	public DbSet<ProductDetail> ProductDetails => Set<ProductDetail>();
	public DbSet<Category> Categories => Set<Category>();
	public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

		// one-to-one Product - ProductDetail
		modelBuilder.Entity<Product>()
			.HasOne(p => p.ProductDetail)
			.WithOne(d => d.Product)
			// type is required in one-to-one relationship to specify which entity owns the foreign key
			.HasForeignKey<ProductDetail>(d => d.ProductId);

		// one-to-many Category - Products
		modelBuilder.Entity<Category>()
			.HasMany(c => c.Products)
			.WithOne(p => p.Category)
			.HasForeignKey(p => p.CategoryId);

		// many-to-many Products - Tags
		modelBuilder.Entity<Product>()
			.HasMany(p => p.Tags)
			.WithMany(t => t.Products);
    }

	
}
