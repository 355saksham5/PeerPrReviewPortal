using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ReviewPortalApi.Models.MongoDbModels;

public class PullReqMg
{
    [BsonId]
    public ObjectId Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Repository { get; set; } = string.Empty;
    public DateTime AddedDate { get; set; }
}
