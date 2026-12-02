using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Utils
{
    public static class PasswordHasher
    {
        public static Task<string> HashPassword(string password)
        {
            return Task.Run(() => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12));
        }
        public static Task<bool> VerifyPassword(string password, string hashedPassword)
        {
            return Task.Run(() => BCrypt.Net.BCrypt.Verify(password, hashedPassword));

        }
    }
}
