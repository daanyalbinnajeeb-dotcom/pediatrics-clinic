using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using pediatrics_clinic_persistence.Common.Entities;

namespace pediatrics_clinic_persistence.Entities
{
    [BsonIgnoreExtraElements]
    public class MedicalRecord : BaseEnity
    {
        [BsonElement("patientId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string PatientId { get; set; } = null!;

        [BsonElement("date")]
        public DateTime Date { get; set; }

        [BsonElement("details")]
        public string? Details { get; set; }

        [BsonElement("doctor")]
        public string? Doctor { get; set; }
    }
}