using Ecommerce.DTOs;
using System.ComponentModel.DataAnnotations;

namespace Ecommerece.DTOs;
public class ProductRequestDTO
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 999999999)]
    public decimal Price { get; set; }
    public ProductDetailRequestDTO? ProductDetailDTO { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }
    public List<int> TagsIds { get; set; } = new();

}
