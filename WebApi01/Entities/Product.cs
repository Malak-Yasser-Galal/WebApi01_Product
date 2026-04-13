namespace WebApi01.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Non-nullable fix
        public decimal Price { get; set; }
        public int CategoryId { get; set; }

        // Navigation properties
        public Category Category { get; set; } = null!;
        public List<OrderDetials> OrderDetails { get; set; } = new List<OrderDetials>();

    }
}
