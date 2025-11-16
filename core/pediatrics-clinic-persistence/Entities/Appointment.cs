using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using pediatrics_clinic_contracts.Enumerations;
using pediatrics_clinic_persistence.Common.Entities;

namespace pediatrics_clinic_persistence.Entities
{
    [BsonIgnoreExtraElements]
    public class Appointment : BaseEnity
    {
        [BsonElement("patientId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string PatientId { get; set; }

        [BsonElement("providerId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProviderId { get; set; }

        [BsonElement("date")]
        public DateTime Date { get; set; }

        [BsonElement("appointmentType")]
        public string AppointmentType { get; set; } = "General Checkup";

        [BsonElement("reason")]
        public string? Reason { get; set; }

        [BsonElement("notes")]
        public string? Notes { get; set; }

        [BsonElement("status")]
        public string Status { get; set; } = StatusEnumeration.Scheduled.Name;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [BsonIgnore]
        public Patient? Patient { get; set; }

        [BsonIgnore]
        public User? Provider { get; set; }
    }
}