
using Ecommerce.DTOs;

public class ProductResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public ProductDetailResponseDTO? ProductDetailDTO { get; set; }
    public int? CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<int> TagsIds { get; set; } = new();
    public List<string> TagsNames { get; set; } = new();

}
