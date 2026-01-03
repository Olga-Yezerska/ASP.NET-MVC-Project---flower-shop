namespace Project.Models
{
    public class Admin : User
    {
        private string roleAdmin;
        public string RoleAdmin
        {
            get
            {
                return roleAdmin;
            }
            set
            {
                roleAdmin = value;
            }
        }
        public Admin() : base()
        {
            roleAdmin = "";
        }
    }
}
