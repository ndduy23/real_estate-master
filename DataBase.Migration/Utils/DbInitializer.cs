using Core.Models;
using System;
using System.Linq;

namespace batdongsan.Utils
{
    public class DbInitializer
    {
        public static void Initialize(BatdongsanContext context)
        {
            context.Database.EnsureCreated();

            if (context.Users.Any())
            {
                return;
            }

            var users = new User[]
            {
                new User{Username="Admin",Password="bc9b5718afdffe85fb13555347969ff5", Salt="abcd", Active = true, Created = DateTime.Now, Updated = DateTime.Now, IsAdmin = true},
            };
            context.Users.AddRange(users);
            context.SaveChanges();
        }
    }
}
