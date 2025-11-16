using MongoDB.Bson.Serialization.Attributes;
using pediatrics_clinic_persistence.Common.Entities;

namespace pediatrics_clinic_persistence.Entities
{
    [BsonIgnoreExtraElements]
    public class InsuranceProvider : BaseEnity
    {
        [BsonElement("name")]
        [BsonRequired]
        required public string Name { get; set; }
    }
}