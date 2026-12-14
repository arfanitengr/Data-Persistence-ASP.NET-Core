using System.ComponentModel;

namespace Ecommerce.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        // one-to-one
        // ? mean optional relationship
        public ProductDetail? ProductDetail { get; set; }

        public int? CategoryId { get; set; }

        public required Category Category { get; set; }

        // many-to-many
        public List<Tag> Tags { get; set; } = new(); // new() initilizes an empty list

        
    }
}