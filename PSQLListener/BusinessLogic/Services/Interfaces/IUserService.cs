using PSQLListener.DataAccess.Models;

namespace PSQLListener.BusinessLogic.Services.Interfaces
{
    public interface IUserService
    {
        public Task CreateAsync(string name, string email, CancellationToken cancellationToken);

        public Task UpdateAsync(User user, CancellationToken cancellationToken);
    }
}
