namespace pediatrics_clinic_persistence.Repository.User
{
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Threading.Tasks;
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Interfaces;
    using pediatrics_clinic_persistence.Common.Repository;
    using pediatrics_clinic_persistence.Entities;

    public class UserRepository(IMongoClient client, IMongoDbSettings mongoDbSettings) : Repository<Entities.User>(client, mongoDbSettings), IUserRepository
    {
        public async Task<User?> GetUserByIdAndTokenAsync(string id, string token)
        {
            return await _dbCollection.Find(x => x.Id == id && x.Tokens.Any(t => t.Token == token))
                .FirstOrDefaultAsync()
                .ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return task.Result;
                    }
                    else
                    {
                        throw new Exception("Error retrieving user by email and token", task.Exception);
                    }
                });
        }

        public async Task<User?> GetUserByEmailIdAsync(string email)
        {
            return await _dbCollection.Find(x => x.Email == email).FirstOrDefaultAsync();
        }

        public async Task<bool> IsUserExistsByEmailIdAsync(string email)
        {
            return await _dbCollection.FindAsync(x => x.Email == email)
                .ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return task.Result.Any();
                    }
                    else
                    {
                        throw new Exception("Error checking if user exists by email", task.Exception);
                    }
                });
        }

        public async Task<User?> FindOneAndUpdateAsync(Expression<Func<User, bool>> filter,
                                                    UpdateDefinition<User> updateDefinition,
                                                    FindOneAndUpdateOptions<User> options)
        {
            return await _dbCollection.FindOneAndUpdateAsync(filter, updateDefinition, options);
        }

        public async Task<List<User>> GetByIdsAsync(List<string> userIds)
        {
            return await _dbCollection.Find(x => userIds.Contains(x.Id))
                .ToListAsync()
                .ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return task.Result;
                    }
                    else
                    {
                        throw new Exception("Error retrieving users by IDs", task.Exception);
                    }
                });
        }

        public Task<List<User>> GetAllByRoleAsync(string role)
        {
            return _dbCollection.Find(x => x.Role == role)
                .ToListAsync()
                .ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return task.Result;
                    }
                    else
                    {
                        throw new Exception("Error retrieving users by role", task.Exception);
                    }
                });
        }

        public async Task<bool> DeleteAsync(string id)
        {
            return await _dbCollection.DeleteOneAsync(x => x.Id == id)
                .ContinueWith(task =>
                {
                    if (task.IsCompletedSuccessfully)
                    {
                        return task.Result.DeletedCount > 0;
                    }
                    else
                    {
                        throw new Exception($"Error deleting user with Id '{id}': {task.Exception?.Message}");
                    }
                });
        }
    }
}