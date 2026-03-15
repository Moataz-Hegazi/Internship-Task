using InternshipTask.Models;
using System.Collections.Generic;

namespace InternshipTask.Services
{
    public interface IProductService
    {
        List<Product> GetAll();
        Product GetById(int id);
        void Create(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}