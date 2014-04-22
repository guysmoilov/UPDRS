using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UPDRS.Exams
{
    /// <summary>
    /// Interaction logic for LeapExamUserControl.xaml
    /// </summary>
    public partial class LeapExamUserControl : ExamUserControl
    {
        public override event Action ExamFinished;

        public ExamBase Exam { get; set; }

        public LeapExamUserControl(ExamBase Exam)
        {
            this.Exam = Exam;

            InitializeComponent();

            //TODO: Implement!
            var timer = new Timer(5000);
            timer.Elapsed += (s, e) => { this.Dispatcher.Invoke(() => { CallAction(ExamFinished); }); };
            timer.Start();
        }
    }
}
