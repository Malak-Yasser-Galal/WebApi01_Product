namespace WebApi01.DOTs.ProductsDots
{
    public class ResponseProduct
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
