using DotNetEnv;
using UI;

Env.Load();

        // Environment variables for database path and email service configuration
          string databasePath = Environment.GetEnvironmentVariable("DATABASE_PATH") ?? throw new InvalidOperationException("Database path not set");
          string emailSender = Environment.GetEnvironmentVariable("EMAIL_SENDER") ?? throw new InvalidOperationException("Email sender not set");
          string appPassword = Environment.GetEnvironmentVariable("EMAIL_APP_PASSWORD") ?? throw new InvalidOperationException("Email app password not set"); 



ConsoleMenu menu = new ConsoleMenu(databasePath, emailSender, appPassword);

        // Start the application by showing the main menu
        await menu.ShowAsync();
    




