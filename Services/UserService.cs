using TesteBlazorServer.Models;

namespace TesteBlazorServer.Services
{
    public class UserService
    {
        private readonly List<User> _users = new();

        public bool Register(User user)
        {
            if (_users.Any(u => u.Email == user.Email))
                return false; 

            _users.Add(user);
            return true;
        }

        public bool Login(string email, string password)
        {
            return _users.Any(u => u.Email == email && u.Password == password);
        }
    }
}