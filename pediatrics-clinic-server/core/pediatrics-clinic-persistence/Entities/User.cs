namespace pediatrics_clinic_persistence.Entities
{
    using MongoDB.Bson;
    using MongoDB.Bson.Serialization.Attributes;
    using pediatrics_clinic_contracts.Enumerations;
    using pediatrics_clinic_persistence.Common.Entities;

    [BsonIgnoreExtraElements]
    public class User : BaseEnity
    {
        [BsonElement("username")]
        public string Username { get; set; } = null!;

        [BsonElement("email")]
        public string Email { get; set; } = null!;

        [BsonElement("password")]
        public string Password { get; set; } = null!;

        [BsonElement("role")]
        [BsonRepresentation(BsonType.String)]
        public string Role { get; set; } = RoleEnumeration.Patient.ToString();

        [BsonElement("firstName")]
        public string? FirstName { get; set; }

        [BsonElement("lastName")]
        public string? LastName { get; set; }

        [BsonElement("specialty")]
        public string? Specialty { get; set; }

        [BsonElement("tokens")]
        public List<AuthToken> Tokens { get; set; } = new();

        [BsonElement("availability")]
        public List<Availability> Availability { get; set; } = new();
    }

    [BsonIgnoreExtraElements]
    public class Availability
    {
        [BsonElement("date")]
        public string Date { get; set; } // Or DateTime, if you prefer

        [BsonElement("slots")]
        public List<string> Slots { get; set; } = new();
    }

    [BsonIgnoreExtraElements]
    public class AuthToken
    {
        [BsonElement("token")]
        public string Token { get; set; } = null!;
    }
}
