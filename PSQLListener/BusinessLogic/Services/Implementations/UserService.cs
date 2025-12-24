using PSQLListener.BusinessLogic.Services.Interfaces;
using PSQLListener.DataAccess.Models;
using PSQLListener.DataAccess.Repositories.Interfaces;

namespace PSQLListener.BusinessLogic.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task CreateAsync(string name, string email, CancellationToken cancellationToken)
        {
            User user = new User();
            user.Name = name;   
            user.Email = email;
            await _userRepository.InsertAsync(user, cancellationToken);
        }

        public async Task UpdateAsync(User user, CancellationToken cancellationToken)
        {
            User excistingUser = await _userRepository.GetByIdAsync(user.Id, cancellationToken);
            if (excistingUser == null)
            {
                throw new ArgumentException();
            }
            excistingUser.Name = user.Name;
            excistingUser.Email = user.Email;
            await _userRepository.UpdateAsync(excistingUser, cancellationToken);
        }
    }
}
