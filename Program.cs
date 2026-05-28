
using Amazon.Util;
using System;
using Amazon.IdentityManagement;
public class Program
{
    public static void Main(string[] args)
    {
        // You need to set your AWS credentials as environment variables before running the samples.
        //SetEnvironment();


        Console.WriteLine("Welcome to AWS IAM Samples");
        Console.BackgroundColor = ConsoleColor.Blue;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Please select a sample to run:");
        Console.WriteLine("1. Create User");
        Console.WriteLine("2. List Users");
        Console.WriteLine("3. Delete User");
        Console.WriteLine("4. Exit");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                CreateUserSample.Run();
                break;
            case "2":
                ListUsersSample.Run();
                break;
            case "3":
                DeleteUserSample.Run();
                break;
            case "4":
                Console.WriteLine("Exiting...");
                Console.Clear();
                Environment.Exit(0);
                return;
            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }
    }

    public static class CreateUserSample
    {
        public static void Run()
        {
            Console.WriteLine("Running Create User Sample...");
            // Code to create a user in AWS IAM
           using (var client = new AmazonIdentityManagementServiceClient())
            {
                var request = new Amazon.IdentityManagement.Model.CreateUserRequest()
                {
                    UserName = "NewUser"
                };
                var response = client.CreateUserAsync(request).Result;
                Console.WriteLine($"User {response.User.UserName} created successfully.");
            }




        }
    }

    public static class ListUsersSample
    {
        public static void Run()
        {
            Console.WriteLine("Running List Users Sample...");
            // Code to list users in AWS IAM
                using (var client = new AmazonIdentityManagementServiceClient())
                {
                    var response = client.ListUsersAsync().Result;
                    Console.WriteLine("Users in AWS IAM:");
                    foreach (var user in response.Users)
                    {
                        Console.WriteLine($"- {user.UserName}");
                    }
            }
        }
    }

    public static class DeleteUserSample
    {
        public static void Run()
        {
            Console.WriteLine("Running Delete User Sample...");
            // Code to delete a user in AWS IAM
            using (var client = new AmazonIdentityManagementServiceClient())
            {
                var request = new Amazon.IdentityManagement.Model.DeleteUserRequest()
                {
                    UserName = "NewUser"
                };
                var response = client.DeleteUserAsync(request).Result;
                Console.WriteLine("User NewUser deleted successfully.");
            }
        }
    }

    public static void SetEnvironment()
    {
        // Replace "YOUR_ACCESS_KEY_ID", "YOUR_SECRET_ACCESS_KEY", and "YOUR_SESSION_TOKEN"
        // with your actual credentials.
        string accessKeyId = "YOUR_ACCESS_KEY_ID";
        string secretAccessKey = "YOUR_SECRET_ACCESS_KEY";
        string sessionToken = "YOUR_SESSION_TOKEN"; // Only needed for temporary credentials

        // Set the environment variables for the current process
        Environment.SetEnvironmentVariable("AWS_ACCESS_KEY_ID", accessKeyId, EnvironmentVariableTarget.Process);
        Environment.SetEnvironmentVariable("AWS_SECRET_ACCESS_KEY", secretAccessKey, EnvironmentVariableTarget.Process);

        if (!string.IsNullOrEmpty(sessionToken))
        {
            Environment.SetEnvironmentVariable("AWS_SESSION_TOKEN", sessionToken, EnvironmentVariableTarget.Process);
        }

        Console.WriteLine("AWS environment variables set successfully.");
    }
}   