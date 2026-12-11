using MVC_Basic_2.Models;
using MVC_Basic_2.Data;

namespace MVC_Basic_2.Services
{
    public class ProductService : IProductService
    {
        private readonly MVCBasic2_DbContext _context;

        public ProductService(MVCBasic2_DbContext context)
        {
            _context = context;
        }

        public List<Product> GetAll()
        {
            return _context.Products
                .OrderBy(p => p.Name)
                .ToList();
        }

        public Product? GetById(int id)
        {
            return _context.Products.Find(id);
        }

        public void Create(Product newProduct)
        {
            _context.Products.Add(newProduct);
            _context.SaveChanges();
        }

        public void Update(Product existingProduct)
        {
            _context.Products.Update(existingProduct);
            _context.SaveChanges();
        }

        public void Delete(Product delProduct)
        {
            _context.Products.Remove(delProduct);
            _context.SaveChanges();
        }
    }
}