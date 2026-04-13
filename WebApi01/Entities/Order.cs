namespace WebApi01.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int CustomerId { get; set; }

        // Navigation properties
        public Customer Customer { get; set; } = null!;
        public List<OrderDetials> OrderDetails { get; set; } = new List<OrderDetials>();
    }
}
