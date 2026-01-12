using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.Models
{
    public class UserManager
    {
        public static ObservableCollection<User> _DatabaseUser = new ObservableCollection<User>() { new User() { M_Email = "chan0303.cn@gmail.com", M_Name="Chan"}, new User() { M_Email = "quam@aol.couk", M_Name = "Erich Fry" }, new User { M_Email = "in@yahoo.com", M_Name = "Virginia Salas" }, new User { M_Email = "luctus@google.com", M_Name = "Alvin Velasquez" }, new User { M_Email = "etiam.bibendum@hotmail.edu", M_Name = "Zia Hutchinson" }, new User { M_Email = "augue.porttitor@protonmail.org", M_Name = "Justin Burch" } };
        
        public static ObservableCollection<User> _GetUsers()
        {
            return _DatabaseUser;
        }

        public static void AddUser(User user)
        {
            _DatabaseUser.Add(user);
        }
    }
}
