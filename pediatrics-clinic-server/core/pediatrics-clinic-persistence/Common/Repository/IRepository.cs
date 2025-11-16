namespace pediatrics_clinic_persistence.Common.Repository
{
    using pediatrics_clinic_persistence.Common.Entities;

    public interface IRepository<TEntity> where TEntity : BaseEnity
    {
        Task<TEntity?> GetByIdAsync(string id);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity> InsertAsync(TEntity entity);
        Task<TEntity> UpdateAsync(TEntity entity);
    }
}