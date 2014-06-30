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
using UPDRS.Exams;
using UPDRS.Model;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for ViewResultsUserControl.xaml
    /// </summary>
    public partial class ViewResultsUserControl2 : MyUserControl
    {
        public ObservableCollection<ExamBase> ExamTypes { get; set; }
        public ObservableCollection<ExamBase> SelectedExams { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public ViewResultsUserControl2()
        {
            ExamTypes = new ObservableCollection<ExamBase>(new ExamFactory().GetAllExams());
            SelectedExams = new ObservableCollection<ExamBase>();

            FromDate = DateTime.Parse("01/01/2014");
            ToDate = DateTime.Parse("01/01/2015");

            InitializeComponent();

            HoverButtons = new List<Button>()
            {
                BackButton,
                ViewButton
            };
        }

        public event Action Back;
        public event Action View;

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(Back);
        }

        private void ViewButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(View);
        }

        private void SelectAllButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedExams.Clear();
            foreach (var item in ExamTypes)
            {
                SelectedExams.Add(item);
            }
        }

        private void SelectNoneButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedExams.Clear();
        }
    }
}
