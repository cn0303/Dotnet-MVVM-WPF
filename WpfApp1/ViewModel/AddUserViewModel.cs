using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WpfApp1.Commands;
using WpfApp1.Models;

namespace WpfApp1.ViewModel
{
    public class AddUserViewModel
    {
        public ICommand AddUserCommand { get; set; }
        public string VM_Name { get; set; }
        public string VM_Email { get; set; }
        public AddUserViewModel() 
        {
            AddUserCommand = new RelayCommand(AddUser, CanAddUser);

        }

        private bool CanAddUser(object obj)
        {
            return true;
        }

        private void AddUser(object obj)
        {
            UserManager.AddUser(new User { M_Name = VM_Name, M_Email = VM_Email });
        }
    }
}
