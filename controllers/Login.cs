using Infrastructure;
using Models;
using Services;

namespace Controllers
{
    public class LoginController
    {
        private readonly Repository repository;
        private readonly Password passwordService;

        public LoginController(Repository repository)
        {
            this.repository = repository;
            passwordService = new Password();
        }

        public User AskUserData()
        {
            Console.WriteLine("Please enter your details to login:");
            Console.WriteLine("====================================");
            Console.Write("Type your email: ");
            var userEmail = Console.ReadLine();
            Console.Write("Type your password: ");
            var userPassword = Console.ReadLine();

            return new User(string.Empty,
            userEmail ?? throw new InvalidOperationException("Email not set"),
            userPassword ?? throw new InvalidOperationException("Password not set"));
        }

        public async Task<User> GetExistingUser(User user)
        {
            var existingUser = await repository.GetUserByEmail(user.Email);
            if (existingUser == null || !passwordService.VerifyPassword(user.Password, existingUser.Password))
                throw new InvalidOperationException("Invalid email or password.");

            return existingUser;
        }
    }
}