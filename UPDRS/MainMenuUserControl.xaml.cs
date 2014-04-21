using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for MainMenuUserControl.xaml
    /// </summary>
    public partial class MainMenuUserControl : MyUserControl
    {
        public MainMenuUserControl()
        {
            InitializeComponent();

            HoverButtons = new List<Button>()
            {
                NewExamButton,
                ViewResultsButton,
                HelpButton,
                LogoutButton,
                ExitButton
            };
        }

        protected void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(ExitClicked);
        }

        public event Action ExitClicked;

        protected void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(LogoutClicked);
        }

        public event Action LogoutClicked;

        protected void NewExamButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(NewExamClicked);
        }

        public event Action NewExamClicked;

        protected void ViewResultsButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(ViewResultsClicked);
        }

        public event Action ViewResultsClicked;
    }
}
