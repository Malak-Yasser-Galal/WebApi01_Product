namespace WebApi01.DOTs.ProductsDots
{
    public class CreateProduct
    {

        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
    }
}
