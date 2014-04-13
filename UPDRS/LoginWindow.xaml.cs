using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UPDRS.Model;
using UPDRS.ViewModel;
using System.Data.Entity;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public ObservableCollection<UPDRS.Model.User> AllUsers { get; set; }
        public UPDRS.Model.User SelectedUser { get; set; }

        public LoginWindow()
        {
            using (var context = new UPDRS.DAL.UpdrsContext())
            {
                context.Users.Load();
                AllUsers = context.Users.Local;
                SelectedUser = new Model.User() { BirthDate = DateTime.Today };
            }

            InitializeComponent();
        }

        private void Login_Button_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedUser.ID == 0)
            {
                using (var context = new UPDRS.DAL.UpdrsContext())
                {
                    context.Users.Add(SelectedUser);
                    context.SaveChanges();
                }
            }

            // Launch main window
            new MainWindow() { ActiveUser = this.SelectedUser }.Show();
            this.Close();
        }

        private void User_Selected(object sender, SelectionChangedEventArgs e)
        {
            var user = e.AddedItems[0] as User;
            SelectedUser = user;
            UserNameBox.GetBindingExpression(TextBox.TextProperty).UpdateTarget();
            UserDateBox.GetBindingExpression(DatePicker.DisplayDateProperty).UpdateTarget();
            UserDateBox.GetBindingExpression(DatePicker.TextProperty).UpdateTarget();
        }
    }
}
