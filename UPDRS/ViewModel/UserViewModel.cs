using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPDRS.DAL;
using UPDRS.Model;

namespace UPDRS.ViewModel
{
    public class UserViewModel
    {
        public virtual UpdrsContext UserContext { get; protected set; }

        public virtual string Name { get; set; }
        //public virtual DateTime BirthDate { get; set; }
        public virtual string Age { get; set; }
        public UserViewModel(UpdrsContext con)
        {
            UserContext = con;
        }

        public virtual void Save()
        {
            UserContext.Users.Add(new User { Name = this.Name, Age = this.Age });
            UserContext.SaveChanges();
        }
    }
}
