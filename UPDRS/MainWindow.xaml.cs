using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public UPDRS.DAL.UpdrsContext Context { get; set; }

        public UPDRS.Model.User ActiveUser { get; set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(UPDRS.Model.User user)
        {
            ActiveUser = user;

            InitializeComponent();
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }

        private void NewExamButton_Click(object sender, RoutedEventArgs e)
        {
            new NewExamSetWindow(ActiveUser).Show();
            this.Close();
        }

        private void ViewResultsButton_Click(object sender, RoutedEventArgs e)
        {
            //TODO: go to results view window
            throw new NotImplementedException();
        }
    }
}
