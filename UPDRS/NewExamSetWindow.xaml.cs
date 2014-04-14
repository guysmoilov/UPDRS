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
using UPDRS.Model;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for NewExamSetWindow.xaml
    /// </summary>
    public partial class NewExamSetWindow : Window
    {
        public User ActiveUser { get; set; }

        public string DislpayExamHeader { get; set; }
        public string DisplayExamDescription { get; set; }
        public Visibility KinectLogoVisibility { get; set; }
        public Visibility LeapLogoVisibility { get; set; }

        public NewExamSetWindow(User user)
        {
            ActiveUser = user;
            InitializeComponent();
        }
    }
}
