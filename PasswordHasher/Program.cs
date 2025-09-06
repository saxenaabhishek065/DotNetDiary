using Microsoft.AspNetCore.Identity;
using System;

namespace PasswordHasher
{
    // Dummy user class just for hashing
    public class AppUser { }

    class Program
    {
        static void Main(string[] args)
        {
            var password = "SuperAdmin@123"; // plain password
            var hasher = new PasswordHasher<AppUser>();
            var user = new AppUser();

            string hashedPassword = hasher.HashPassword(user, password);

            Console.WriteLine("Password Hash:");
            Console.WriteLine(hashedPassword);
        }
    }
}
