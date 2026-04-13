namespace WebApi01.DOTs.Order
{
    public class CreateOrder
    {
        public int CustomerId { get; set; }
        public required List<OrderItem> Items { get; set; }
    }
}
