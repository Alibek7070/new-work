using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWork1.BLL.Helpers
{
    public class PasswordHelper
    {
        public static string Hash(string password)
        {
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            return hash;
        }
        public static bool Verify(string password, string hash)
        {
            var result = BCrypt.Net.BCrypt.Verify(password, hash);
            return result;
        }
    }
}
