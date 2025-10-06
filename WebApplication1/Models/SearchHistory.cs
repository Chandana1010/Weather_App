using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WeatherWebApp.Models
{
    public class SearchHistory
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string UserEmail { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SearchedAt { get; set; } = DateTime.Now;
    }
}
