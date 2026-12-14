namespace Ecommerce.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // one-to-many relationship
        public List<Product> Products { get; set; } = new(); // new() initilizes with empty list
    }
}
