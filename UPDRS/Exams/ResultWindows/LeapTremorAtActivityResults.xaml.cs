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

namespace UPDRS.Exams.ResultWindows
{
    /// <summary>
    /// Interaction logic for LeapTremorAtActivityResults.xaml
    /// </summary>
    public partial class LeapTremorAtActivityResults : ExamResultsUserControl
    {
        public override event Action CalculationFinished;
        public override event Action Close;

        public LeapTremorAtActivityExam Exam { get; set; }

        public LeapTremorAtActivityResults(LeapTremorAtActivityExam exam)
        {
            Exam = exam;
            InitializeComponent();
        }

        public override void Show()
        {
            this.Grade = 2;
            CallAction(CalculationFinished);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(Close);
        }
    }
}
