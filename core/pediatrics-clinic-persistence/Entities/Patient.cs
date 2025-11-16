namespace pediatrics_clinic_persistence.Entities
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using pediatrics_clinic_persistence.Common.Entities;

    [BsonIgnoreExtraElements]
    public class Patient : BaseEnity
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; }  // Reference to User collection

        [BsonRepresentation(BsonType.ObjectId)]
        public string? AssignedProviderId { get; set; }  // Optional reference to a provider (User)

        public PersonalInfo PersonalInfo { get; set; }

        public InsuranceInfo InsuranceInfo { get; set; }

        public MedicalHistory MedicalHistory { get; set; }

        [BsonIgnore]
        public User? User { get; set; }

        [BsonIgnore]
        public User AssignedProvider { get; set; }
    }

    public class PersonalInfo
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
    }

    public class InsuranceInfo
    {
        public string Provider { get; set; }
        public string PolicyNumber { get; set; }
        public DateTime? ValidTill { get; set; }
    }

    public class MedicalHistory
    {
        public List<string> Conditions { get; set; }
        public List<string> Medications { get; set; }
        public List<string> Allergies { get; set; }
    }
}