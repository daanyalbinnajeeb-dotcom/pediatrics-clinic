namespace pediatrics_clinic_contracts.Interfaces
{
    public interface IMongoCollections
    {
        public string User { get; }
        public string Payment { get; }
        public string Patient { get; }
        public string Hospital { get; }
        public string Appointments { get; }
        public string ContactMessage { get; }
        public string InsuranceProvider { get; }
        public string MedicalRecord { get; }
    }
}