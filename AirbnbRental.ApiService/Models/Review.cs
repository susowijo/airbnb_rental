using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AirbnbRental.ApiService.Models
{
    [BsonIgnoreExtraElements]
    public sealed class Review
    {
        [BsonId]
        [BsonRepresentation(BsonType.String)]
        [BsonElement("_id")]
        public string Id { get; set; } = default!;

        [BsonElement("date")]
        public DateTime? Date { get; set; }

        [BsonElement("listing_id")]
        [BsonRepresentation(BsonType.String)]
        public string? ListingId { get; set; }

        [BsonElement("reviewer_id")]
        [BsonRepresentation(BsonType.String)]
        public string? ReviewerId { get; set; }

        [BsonElement("reviewer_name")]
        public string? ReviewerName { get; set; }

        [BsonElement("comments")]
        public string? Comments { get; set; }
    }
}
