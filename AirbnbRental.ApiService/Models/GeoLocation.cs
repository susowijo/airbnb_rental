using MongoDB.Bson.Serialization.Attributes;

namespace AirbnbRental.ApiService.Models
{
    [BsonIgnoreExtraElements]
    public sealed class GeoLocation
    {
        [BsonElement("type")]
        public string? Type { get; set; }

        // GeoJSON standard is [longitude, latitude]
        [BsonElement("coordinates")]
        public List<double>? Coordinates { get; set; }

        [BsonElement("is_location_exact")]
        public bool? IsLocationExact { get; set; }
    }
}
