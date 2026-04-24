using ProductApi.Models;
using System.Collections.Generic;

public interface IProductService
{
    List<Product> GetAll();
    Product GetById(int id);
    void Add(Product product);
    void Update(int id, Product product);
    void Delete(int id);
}