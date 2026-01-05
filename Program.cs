// See https://aka.ms/new-console-template for more information
using AuthSystem.Services;

class Program
{
    static AuthService authService = new AuthService();
    static void Main()
    {
        while (true)
        {
            Console.Clear();

            if (!authService.IsLoggedIn)
            ShowGuestMenu();
            else
            ShowAuthenticatedMenu();
        }
    }

    static void ShowGuestMenu()
    {
        Console.WriteLine("==== Guest Menu ====");
        Console.WriteLine("1. Register");
        Console.WriteLine("2. Login");
        Console.WriteLine("3. Exit");
        Console.Write("Select an option: ");
        switch (Console.ReadLine())
        {
            case "1":
                Register();
                break;
            case "2":
                Login();
                break;
            case "3":
                Environment.Exit(0);
                break;
        }
    }

    static void ShowAuthenticatedMenu()
    {
        Console.WriteLine("==== LOGGED IN ====");
        Console.WriteLine("1. Logout");
        Console.WriteLine("2. Exit");
        Console.Write("Choice: ");
        switch (Console.ReadLine())
        {
             case "1":
                authService.Logout();
                break;
            case "2":
                Environment.Exit(0);
                break;
        }
    }

    static void Register()
    {
        Console.Write("Username: ");
        var user = Console.ReadLine();

        Console.Write("Password: ");
        var pass = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(user) && !string.IsNullOrWhiteSpace(pass) && authService.Register(user, pass))
        {
            Console.WriteLine("Registration successfull");
        } 
        else
        {
            Console.WriteLine("Registration failed");
        }

        Console.WriteLine("Press ENTER to continue...");
        Console.ReadLine();
    }

    static void Login()
    {
        Console.Write("Username: ");
        var user = Console.ReadLine();

        Console.Write("Password: ");
        var pass = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(user) && !string.IsNullOrWhiteSpace(pass) && authService.Login(user, pass))
        {
            Console.WriteLine("Login successful!");
        } 
        else
        {
            Console.WriteLine("Login failed!");
        }

        Console.WriteLine("Press ENTER to continue...");
        Console.ReadLine();
    }
}
