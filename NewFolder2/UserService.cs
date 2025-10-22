namespace TesteBlazorServer.Services
{
    public class UserService
    {
        private readonly List<User> _user = new();

        public bool Register(User user)
        {
            if (_user.Any(user=>user.Email == user.Email))
                return false;

            _user.Add(user);
            return true;
        }

        public bool Login(string email, string password)
        {
            return _user.Any(u=>u.Email == email && u.Password == password);
        }
    }
}
