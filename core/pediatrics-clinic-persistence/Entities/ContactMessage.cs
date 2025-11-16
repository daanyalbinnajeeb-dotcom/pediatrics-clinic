using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using pediatrics_clinic_persistence.Common.Entities;

namespace pediatrics_clinic_persistence.Entities
{
    [BsonIgnoreExtraElements]
    public class ContactMessage: BaseEnity
    {
        [BsonElement("name")]
        required public string Name { get; set; }

        [BsonElement("email")]
        required public string Email { get; set; }

        [BsonElement("subject")]
        required public string Subject { get; set; }

        [BsonElement("message")]
        required public string Message { get; set; }

        [BsonElement("read")]
        public bool Read { get; set; } = false;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}