using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WeatherWebApp.Models
{
    public class FavouriteCity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string UserEmail { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
    }
}
