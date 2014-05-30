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
using System.Windows.Navigation;
using System.Windows.Shapes;
using UPDRS.Model;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for HistoryGraphUserControl.xaml
    /// </summary>
    public partial class HistoryGraphUserControl : MyUserControl
    {
        public IEnumerable<Button> HoverButtons;

        public HistoryGraphUserControl(DateTime fromDate, DateTime toDate, IEnumerable<ExamType> examTypes)
        {
            InitializeComponent();

            // TODO: Load grades from UpdrsContext, organize in graph
            HoverButtons = new List<Button>()
            {
                BackButton
            };
        }

        public event Action Back;

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(Back);
        }
    }
}
