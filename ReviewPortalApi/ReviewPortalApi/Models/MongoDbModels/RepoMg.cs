using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ReviewPortalApi.Models.MongoDbModels;

public class RepoMg
{
    [BsonId]
    public ObjectId Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Priority { get; set; }
}
