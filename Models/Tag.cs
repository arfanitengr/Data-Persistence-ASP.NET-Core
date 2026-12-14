namespace Ecommerce.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // many-to-many relationship
        public List<Product> Products { get; set; } = new();
    }
}
