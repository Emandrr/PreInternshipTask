using PSQLListener.DataAccess.Models;

namespace PSQLListener.DataAccess.Repositories.Interfaces
{
    public interface IUserRepository
    {
        public Task InsertAsync(User user, CancellationToken cancellationToken);
        public Task UpdateAsync(User user, CancellationToken cancellationToken);
        public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);
    }
}
