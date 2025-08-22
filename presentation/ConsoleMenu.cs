using Controllers;
using Infrastructure;
using Services;

namespace UI
{
    public class ConsoleMenu
    {
        private readonly Repository repository;
        private readonly EmailService emailService;
        private readonly EmailController emailController;
        private readonly LoginController loginController;
        private readonly RegisterController registerController;
        private readonly Chatbot chatbot;

        public ConsoleMenu(string databasePath, string emailSender, string appPassword)
        {
            repository = new Repository($"Data Source={databasePath};Pooling=False");
            emailService = new EmailService(emailSender, appPassword);
            emailController = new EmailController(emailService);
            loginController = new LoginController(repository);
            registerController = new RegisterController(repository);
            chatbot = new Chatbot();
        }

        public async Task ShowAsync()
        {
            Console.WriteLine("Welcome to the Chatbot Application!");
            Console.WriteLine("1. Start Chat");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Register");
            Console.WriteLine("4. Exit");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    await chatbot.StartChatAsync();
                    break;
                case "2":
                    var currentUser = loginController.AskUserData();
                    var existingUser = await loginController.GetExistingUser(currentUser);
                    Console.WriteLine($"Welcome {existingUser.Name}! login successful.");
                    break;
                case "3":
                    var newUser = registerController.AskUserData();
                    await registerController.SaveUserAsync(newUser);
                    Console.WriteLine($"Welcome {newUser.Name}! registration successful.");
                    await emailController.SendWelcomeEmailAsync(newUser.Email, newUser.Name);
                    break;
                case "4":
                    Console.WriteLine("Exiting the application. Goodbye!");
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    await ShowAsync();
                    break;
            }
        }
    }
}
