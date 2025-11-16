namespace pediatrics_clinic_contracts.Interfaces
{
    public interface IMongoDbSettings
    {
        public string ConnectionURI { get; }
        public string DatabaseName { get; }
        public IMongoCollections Collections { get; }
    }
}