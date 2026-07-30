using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RoomStyler.Models
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        [BsonElement("price")]
        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }

        [BsonElement("category")]
        public string Category { get; set; } = string.Empty;

        [BsonElement("styleTag")]
        public string StyleTag { get; set; } = string.Empty;

        [BsonElement("isBestSeller")]
        public bool IsBestSeller { get; set; }

        [BsonElement("imageUrl")]
        public string ImageUrl { get; set; } = string.Empty;

        [BsonElement("stock")]
        public int Stock { get; set; }

        [BsonElement("isOutOfStock")]
        public bool IsOutOfStock { get; set; }
    }
}