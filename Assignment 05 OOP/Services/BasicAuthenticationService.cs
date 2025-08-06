using Assignment_05_OOP.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_05_OOP.Services
{
    public class BasicAuthenticationService : IAuthenticationService
    {
        #region Question 02:
        //In this example, 
        //1 - We start by defining the IAuthenticationService interface with two methods: AuthenticateUser and AuthorizeUser.The BasicAuthenticationService class implements this interface and provides the specific implementation for these methods.
        //2-In the BasicAuthenticationService class, the AuthenticateUser method compares the provided username and password with the stored credentials.It returns true if the user is authenticated and false otherwise.The AuthorizeUser method checks if the user with the given username has the specified role.It returns true if the user is authorized and false otherwise.
        //3-In the Main method, we create an instance of the BasicAuthenticationService class and assign it to the authService variable of type IAuthenticationService.We then call the AuthenticateUser and AuthorizeUser methods using this interface reference..
        //This implementation allows you to switch the authentication service implementation easily by creating a new class that implements the IAuthenticationService interface and providing the desired logic for authentication and authorization.


        private readonly Dictionary<string, (string Password, string Role)> users;

        public BasicAuthenticationService()
        {
            users = new Dictionary<string, (string Password, string Role)>();

            Console.WriteLine("Enter number of users to add ");

            if (int.TryParse(Console.ReadLine(), out int userCount))
            {
                for (int i = 1; i <= userCount; i++)
                {
                    Console.WriteLine($"\n--- Add user #{i} ---");

                    Console.WriteLine("UserName: ");
                    string username = Console.ReadLine();

                    Console.WriteLine("Password: ");
                    string password = Console.ReadLine();

                    Console.WriteLine("Role: ");
                    string role = Console.ReadLine();

                    if (!users.ContainsKey(username))
                        users.Add(username, (password, role));
                    else
                        Console.WriteLine($"User {username} already exists. Please choose a different username.");

                }
            }
            else
            {
                Console.WriteLine("Invalid input for user count.");
            }
        }

        public bool AuthenticateUser(string username, string password) => users.ContainsKey(username)&& users[username].Password == password;

        public bool AuthorizeUser(string username, string role) => users.ContainsKey(username)&& users[username].Role == role;


        #endregion

    }
}
