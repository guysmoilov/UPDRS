using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPDRS.DAL;
using UPDRS.Model;

namespace UPDRS.ViewModel
{
    public class AllUsersViewModel
    {
        public virtual UpdrsContext UsersContext { get; set; }
        public virtual ObservableCollection<User> AllUsers 
        { 
            get
            {
                return UsersContext.Users.Local;
            }
        }

        public AllUsersViewModel(UpdrsContext con)
        {
            UsersContext = con;
        }
    }
}
