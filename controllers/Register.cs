using Services;
using Infrastructure;
using Models;

namespace Controllers
{
    public class RegisterController
    {
        private readonly Repository repository;
        private readonly Password passwordService;

        public RegisterController(Repository repository)
        {
            this.repository = repository;
            passwordService = new Password();
        }

        public User AskUserData()
        {
            Console.WriteLine("Please enter your details to register:");
            Console.WriteLine("========================================");
            Console.Write("Type your name: ");
            var userName = Console.ReadLine();
            Console.Write("Type your email: ");
            var userEmail = Console.ReadLine();
            Console.Write("Type your password: ");
            var userPassword = Console.ReadLine();

            return new User(userName ?? throw new InvalidOperationException("Name not set"),
            userEmail ?? throw new InvalidOperationException("Email not set"),
            userPassword ?? throw new InvalidOperationException("Password not set"));
        }

        public async Task SaveUserAsync(User user)
        {
            var existingUser = await repository.GetUserByEmail(user.Email);
            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists.");

            user.Password = passwordService.HashPassword(user.Password);
            await repository.SaveUser(user);
        }
    }
}