using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using UPDRS.ViewModel;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // This is so entity framework finds UPDRS.mdf
            AppDomain.CurrentDomain.SetData("DataDirectory", System.IO.Directory.GetCurrentDirectory());
            
            // Create view model objects for main window
            var con = new UPDRS.DAL.UpdrsContext();
            var AllUsersVM = new AllUsersViewModel(con);
            var userVM = new UserViewModel(con) { Name = "Sasi" };
            AllUsersVM.UsersContext.Users.Add(new Model.User() { Name = "hummus" });

            // Create and show main window
            //var main = new LoginWindow(AllUsersVM, userVM);
            //main.AllUsersVM = AllUsersVM;
            //main.NewUserVM = userVM;
            var main = new LoginWindow(con);

            main.Show();
        }
    }
}
