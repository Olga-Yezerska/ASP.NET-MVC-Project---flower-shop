using Microsoft.AspNetCore.Identity;

namespace Project.Models
{
    public class User 
    {
        private string name;
        private string email;
        private string password;
        private int phoneNumber;
        private string role;
        public int UserId
        {
            get;
            set;
        }
        public string Name
        {
            get 
            { 
                return name; 
            }
            set 
            { 
                name = value; 
            }
        }
        public string Email
        {
            get 
            { 
                return email; 
            }
            set 
            { 
                email = value; 
            }
        }
        public string Password
        {
            get 
            { 
                return password; 
            }
            set 
            { 
                password = value; 
            }
        }
        public int PhoneNumber
        {
            get 
            { 
                return phoneNumber; 
            }
            set 
            { 
                phoneNumber = value; 
            }
        }
        public string Role
        {
            get
            {
                return role;
            }
            set
            {
                role = value;
            }
        }

    }
}
