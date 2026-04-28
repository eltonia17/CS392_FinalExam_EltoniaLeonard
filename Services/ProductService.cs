using CS392Midterm.Models;
using MongoDB.Driver;

namespace CS392Midterm.Services;

public class ProductService
{
    private readonly IMongoCollection<Product> _products;

    public ProductService(IConfiguration config)
    {
        var client = new MongoClient(config["MongoDBSettings:ConnectionString"]);
        var database = client.GetDatabase(config["MongoDBSettings:DatabaseName"]);
        _products = database.GetCollection<Product>(config["MongoDBSettings:CollectionName"]);
    }

    public List<Product> GetAll()
    {
        return _products.Find(product => true).ToList();
    }

    public Product? GetById(string? id)
    {
        if (string.IsNullOrEmpty(id))
            return null;
        return _products.Find(product => product.Id == id).FirstOrDefault();
    }

    public void Create(Product product)
    {
        _products.InsertOne(product);
    }

    public void Update(string? id, Product product)
    {
        if (string.IsNullOrEmpty(id) || product == null)
            return;
        _products.ReplaceOne(existingProduct => existingProduct.Id == id, product);
    }

    public void Delete(string? id)
    {
        if (string.IsNullOrEmpty(id))
            return;
        _products.DeleteOne(product => product.Id == id);
    }
}