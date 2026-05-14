using JAGPROSync.Contracts.Models;

namespace JAGPROSync.Contracts.Services
{
    public interface IXlApiService
    {
        public void Login();
        public void Logout();
        public void CreateProduct(Product product);
    }
}
