using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using pediatrics_clinic_contracts.Enumerations;
using pediatrics_clinic_persistence.Common.Entities;

namespace pediatrics_clinic_persistence.Entities
{
    [BsonIgnoreExtraElements]
    public class Payment : BaseEnity
    {
        [BsonElement("patientId")]
        [BsonRepresentation(BsonType.ObjectId)]
        public string PatientId { get; set; }

        [BsonElement("date")]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        [BsonElement("description")]
        public string Description { get; set; }

        [BsonElement("amount")]
        public double Amount { get; set; }

        [BsonElement("status")]
        [BsonRepresentation(BsonType.String)]
        public string Status { get; set; } = PaymentStatusEnumeration.Pending.Name;

        [BsonElement("method")]
        public string Method { get; set; }

        [BsonElement("invoiceNumber")]
        public string InvoiceNumber { get; set; }
    }
}