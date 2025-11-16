namespace pediatrics_clinic_api.Settings
{
    using pediatrics_clinic_contracts.Interfaces;

    public class MongoDbSettings(IConfiguration _configuration) : IMongoDbSettings
    {
        public string ConnectionURI => _configuration.GetValue<string>("MongoDB:ConnectionURI")!;
        public string DatabaseName => _configuration.GetValue<string>("MongoDB:DatabaseName")!;
        public IMongoCollections Collections => new MongoCollections(_configuration);
    }

    public class MongoCollections(IConfiguration _configuration) : IMongoCollections
    {
        public string User => _configuration.GetValue<string>("MongoDB:Collections:User")!;

        public string Payment => _configuration.GetValue<string>("MongoDB:Collections:Payment")!;

        public string Patient => _configuration.GetValue<string>("MongoDB:Collections:Patient")!;

        public string Hospital => _configuration.GetValue<string>("MongoDB:Collections:Hospital")!;

        public string ContactMessage => _configuration.GetValue<string>("MongoDB:Collections:ContactMessage")!;

        public string InsuranceProvider => _configuration.GetValue<string>("MongoDB:Collections:InsuranceProvider")!;

        public string MedicalRecord => _configuration.GetValue<string>("MongoDB:Collections:MedicalRecord")!;

        public string Appointments => _configuration.GetValue<string>("MongoDB:Collections:Appointments")!;
    }
}