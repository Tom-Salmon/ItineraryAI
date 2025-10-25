using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace GourmetItinerary.Domain;

public class Itinerary
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; }

    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; }

    public RequestDetails RequestDetails { get; set; }
    
    public GeneratedContent GeneratedContent { get; set; }
}