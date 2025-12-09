namespace FinanceWebApi.Models
{
    public class Products
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductDescription { get; set; }
        public string ProductCategory { get; set; }
        public bool IsActive { get; set; }
    }
}
