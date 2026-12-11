using MVC_Basic_2.Models;

namespace MVC_Basic_2.Services
{
    public interface IProductService
    {
        List<Product> GetAll();
        //Product? GetById(int id);
        void Create(Product newProduct);
        //void Update(Product existingProduct);
        //void Delete(Product delProduct);

    }
}
