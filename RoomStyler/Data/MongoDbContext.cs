using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using RoomStyler.Models;

namespace RoomStyler.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("MongoDb");
            var mongoUrl = new MongoUrl(connectionString);
            var client = new MongoClient(mongoUrl);

            _database = client.GetDatabase("RoomStylerDB");
        }

        public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
        public IMongoCollection<Product> Products => _database.GetCollection<Product>("Products");
        public IMongoCollection<Order> Orders => _database.GetCollection<Order>("Orders");
    }
}