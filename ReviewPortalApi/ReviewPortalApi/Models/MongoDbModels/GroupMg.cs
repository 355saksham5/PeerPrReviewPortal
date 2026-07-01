using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ReviewPortalApi.Models.MongoDbModels;

public class GroupMg
{
    [BsonId]
    public ObjectId Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
