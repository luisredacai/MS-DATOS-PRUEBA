using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace domain.Entities
{
    [BsonIgnoreExtraElements]
    public class BatchConfig
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty; // _id de Mongo

        [BsonElement("job_type_id")]
        public int JobTypeId { get; set; }

        [BsonElement("api_uri")]
        public string ApiUri { get; set; } = string.Empty;

        [BsonElement("count")]
        public int Count { get; set; }

        [BsonElement("description")]
        public string Description { get; set; } = string.Empty;

        [BsonElement("job_type")]
        public string JobType { get; set; } = string.Empty;
    }
}
