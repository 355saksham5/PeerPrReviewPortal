using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ReviewPortalApi.Models.MongoDbModels;

public class UserMg
{
    [BsonId]
    public ObjectId Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public int TotalReviews { get; set; }
    public DateTime LastAssigned { get; set; } = DateTime.MinValue;
}
