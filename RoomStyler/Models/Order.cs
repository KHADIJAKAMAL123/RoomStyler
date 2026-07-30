using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RoomStyler.Models
{
    public class OrderItem
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }
    }

    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Pending"; // "Pending", "Processing", "Shipped", "Delivered", "Cancelled"

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    }
}