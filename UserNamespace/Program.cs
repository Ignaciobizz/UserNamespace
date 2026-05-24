using System;

namespace UserNamespace
{
    class User
    {
        private string user_id;
        protected string user_password;

        public User(string id, string pass)
        {
            user_id = id;
            user_password = pass;
        }

        public bool verifyLogin(string id, string pass)
        {
            return user_id.Equals(id) && user_password.Equals(pass);
        }

        public virtual void updatePassword(string newPassword)
        {
            user_password = newPassword;
            Console.WriteLine("User password updated.");
        }
    }

    class Administrator : User
    {
        private string admin_name;

        public Administrator(string name, string id, string pass)
            : base(id, pass)
        {
            admin_name = name;
        }

        public override void updatePassword(string newPassword)
        {
            user_password = newPassword;
            Console.WriteLine("Administrator password updated.");
        }

        public void updateAdminName(string name)
        {
            admin_name = name;
            Console.WriteLine("Admin name updated to: " + admin_name);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Administrator admin = new Administrator("Allen", "Allen", "123456");

            bool login = admin.verifyLogin("Allen", "123456");

            if (login)
            {
                Console.WriteLine("Login Successful");
            }
            else
            {
                Console.WriteLine("Login Failed");
            }

            admin.updatePassword("newpass123");

            admin.updateAdminName("Ignacio");

            Console.ReadLine();
        }
    }
}