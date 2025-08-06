using Assignment_05_OOP.Interface;
using Assignment_05_OOP.Services;


namespace Assignment_05_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01:
            //Define an interface named IShape with a property Area and a method DisplayShapeInfo.Create two interfaces, ICircle and IRectangle, that inherit from IShape.Implement these interfaces in classes Circle and Rectangle. Test your implementation by creating instances of both classes and displaying their shape information.

            Console.WriteLine("Choose shape: ");
            Console.WriteLine("1. Circle  ");
            Console.WriteLine("2. Rectangle  ");

            string choice = Console.ReadLine();

            IShapeServices shape = null;

            if (choice == "1")
            {
                Console.WriteLine("Enter radius ");
                if (double.TryParse(Console.ReadLine(), out double radius))
                    shape = new CircleServices(radius);
            }
            else if (choice == "2")
            {
                Console.WriteLine("Enter Width: ");
                bool isValidWidth = double.TryParse(Console.ReadLine(), out double width);
                Console.WriteLine("Enter Height: ");
                bool isValidHeight = double.TryParse(Console.ReadLine(), out double height);

                if (isValidHeight && isValidWidth)
                    shape = new RectangleServices(width, height);
                else
                {
                    Console.WriteLine("Invalid input for width or height.");
                    return;
                }
            }

            if (shape is not null)
                shape.DisplayShapeInfo();
            else
                Console.WriteLine("Invalid choice. Please select either 1 or 2.");


            #endregion


            #region Question 02:
            //In this example, 
            //1 - We start by defining the IAuthenticationService interface with two methods: AuthenticateUser and AuthorizeUser.The BasicAuthenticationService class implements this interface and provides the specific implementation for these methods.
            //2-In the BasicAuthenticationService class, the AuthenticateUser method compares the provided username and password with the stored credentials.It returns true if the user is authenticated and false otherwise.The AuthorizeUser method checks if the user with the given username has the specified role.It returns true if the user is authorized and false otherwise.
            //3-In the Main method, we create an instance of the BasicAuthenticationService class and assign it to the authService variable of type IAuthenticationService.We then call the AuthenticateUser and AuthorizeUser methods using this interface reference..
            //This implementation allows you to switch the authentication service implementation easily by creating a new class that implements the IAuthenticationService interface and providing the desired logic for authentication and authorization.

            Console.WriteLine(" User Registration: ");

            IAuthenticationService authService = new BasicAuthenticationService();

            Console.WriteLine("\n Login: ");
            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            if (authService.AuthenticateUser(username, password))
            {
                Console.WriteLine("Authentication successful");

                Console.Write("Enter role to authorize: ");
                string role = Console.ReadLine();

                if (authService.AuthenticateUser(username, password))
                    Console.WriteLine("Authentication successful");
                else
                    Console.WriteLine("Authentication failed");
            }
            else
                Console.WriteLine("Authentication failed");


            #endregion


            #region Question 03:
            //1 - we define the INotificationService interface with a method SendNotification that takes a recipient and a message as parameters.
            //2-We then create three classes: EmailNotificationService, SmsNotificationService, and PushNotificationService, which implement the INotificationService interface.
            //3-In each implementation, we provide the logic to send notifications through the respective communication channel:
            //4-The EmailNotificationService class simulates sending an email by outputting a message to the console.
            //5-The SmsNotificationService class simulates sending an SMS by outputting a message to the console.
            //6-The PushNotificationService class simulates sending a push notification by outputting a message to the console.
            //7-In the Main method, we create instances of each notification service class and call the SendNotification method with sample recipient and message values.
            //This implementation allows you to easily switch between different notification channels by creating new classes that implement the INotificationService interface and provide the specific logic for each channel.


            Console.WriteLine("Notification Service Example");

            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            Console.WriteLine("Enter recipient name: ");
            string recipient = Console.ReadLine();

            Console.WriteLine("Enter message: ");
            string message = Console.ReadLine();

            Console.WriteLine(" Sending Notifications ");

            emailService.SendNotification(recipient, message);
            smsService.SendNotification(recipient, message);
            pushService.SendNotification(recipient, message);

            #endregion


        }
    }
}
