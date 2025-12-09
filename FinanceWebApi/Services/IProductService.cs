namespace FinanceWebApi.Services
{
    public interface IProductService
    {
        Task GetAll();
        Task GetProductById(int  productId);
        Task DeleteProduct(int productId);
    }
}
