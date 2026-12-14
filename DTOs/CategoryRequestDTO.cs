using System.ComponentModel.DataAnnotations;

namespace Ecommerce.DTOs
{
    public class CategoryRequestDTO
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
