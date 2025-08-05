using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session05
{
    // Define an interface IAuthenticationService with methods AuthenticateUser and AuthorizeUser.
    // Implement this interface in BasicAuthenticationService class with logic to check username, password, and role.
    // Create instance of BasicAuthenticationService and use it through IAuthenticationService reference.

    using System;
    using System.Collections.Generic;

    public interface IAuthenticationService
    {
        bool AuthenticateUser(string username, string password);
        bool AuthorizeUser(string username, string role);
    }

    public class BasicAuthenticationService : IAuthenticationService
    {
        private Dictionary<string, (string Password, string Role)> users = new Dictionary<string, (string, string)>
    {
        { "admin", ("admin123", "Administrator") },
        { "user", ("user123", "StandardUser") }
    };

        public bool AuthenticateUser(string username, string password)
        {
            return users.ContainsKey(username) && users[username].Password == password;
        }

        public bool AuthorizeUser(string username, string role)
        {
            return users.ContainsKey(username) && users[username].Role == role;
        }


     
    }
}
