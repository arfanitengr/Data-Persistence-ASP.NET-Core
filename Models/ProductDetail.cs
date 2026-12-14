namespace Ecommerce.Models
{
    public class ProductDetail
    {
        public int Id { get; set; }

        public bool Available { get; set; }
        public DateTime CreatedAt { get; set; }

        public int ProductId { get; set; }

        // one-to-one relationship
        public Product Product { get; set; } = null!; // null! suppresses compiler's null warning
    }
}
