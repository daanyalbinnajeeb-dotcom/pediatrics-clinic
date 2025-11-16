using System.Linq.Expressions;
using MongoDB.Driver;
using pediatrics_clinic_persistence.Common.Repository;

namespace pediatrics_clinic_persistence.Repository.User
{
    public interface IUserRepository : IRepository<Entities.User>
    {
        Task<bool> IsUserExistsByEmailIdAsync(string email);
        Task<Entities.User?> GetUserByEmailIdAsync(string email);
        Task<Entities.User?> GetUserByIdAndTokenAsync(string email, string token);
        Task<List<Entities.User>> GetByIdsAsync(List<string> userIds);
        Task<List<Entities.User>> GetAllByRoleAsync(string role);
        Task<bool> DeleteAsync(string id);

        Task<Entities.User?> FindOneAndUpdateAsync(Expression<Func<Entities.User, bool>> filter,
                                                   UpdateDefinition<Entities.User> updateDefinition,
                                                   FindOneAndUpdateOptions<Entities.User> options);
    }
}