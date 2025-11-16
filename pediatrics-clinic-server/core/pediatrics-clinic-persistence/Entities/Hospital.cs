using MongoDB.Bson.Serialization.Attributes;
using pediatrics_clinic_persistence.Common.Entities;

namespace pediatrics_clinic_persistence.Entities
{
    [BsonIgnoreExtraElements]
    public class Hospital : BaseEnity
    {
        [BsonElement("name")]
        [BsonRequired]
        required public string Name { get; set; }

        [BsonElement("address")]
        [BsonRequired]
        required public string Address { get; set; }

        [BsonElement("phone")]
        required public string Phone { get; set; }

        [BsonElement("email")]
        required public string Email { get; set; }
    }
}