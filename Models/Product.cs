using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
namespace CS392Midterm.Models;


 [BsonIgnoreExtraElements]
public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("productId")]
    public string ProductId { get; set; } = "";

    [BsonElement("sku")]
    public string Sku { get; set; } = "";

    [BsonElement("name")]
    public string Name { get; set; } = "";

    [BsonElement("price")]
    public double Price { get; set; }

    [BsonElement("category")]
    public string Category { get; set; } = "";

    [BsonElement("inStock")]
    public bool InStock { get; set; }

    [BsonElement("quantity")]
    public int Quantity { get; set; }

    [BsonElement("tags")]
    public List<string> Tags { get; set; } = new();

    [BsonElement("specifications")]
    public Specifications Specifications { get; set; } = new();

    [BsonElement("supplier")]
    public Supplier Supplier { get; set; } = new();

    [BsonElement("bakeryInfo")]
    public BakeryInfo BakeryInfo { get; set; } = new();
}

public class BakeryInfo
{
    [BsonElement("bakedToday")]
    public bool BakedToday { get; set; }

    [BsonElement("shelfLifeDays")]
    public int ShelfLifeDays { get; set; }
}

public class Specifications
{
    [BsonElement("brand")]
    public string Brand { get; set; } = "";

    [BsonElement("size")]
    public string Size { get; set; } = "";

    [BsonElement("unit")]
    public string Unit { get; set; } = "";

    [BsonElement("origin")]
    public string Origin { get; set; } = "";
}

public class Supplier
{
    [BsonElement("supplierId")]
    public string SupplierId { get; set; } = "";

    [BsonElement("name")]
    public string Name { get; set; } = "";

    [BsonElement("contactEmail")]
    public string ContactEmail { get; set; } = "";

    [BsonElement("deliveryDays")]
    public int DeliveryDays { get; set; }
}