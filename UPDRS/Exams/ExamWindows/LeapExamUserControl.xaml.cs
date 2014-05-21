using Leap;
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
using UPDRS.LeapMotion;

namespace UPDRS.Exams
{
    /// <summary>
    /// Interaction logic for LeapExamUserControl.xaml
    /// </summary>
    public partial class LeapExamUserControl : ExamUserControl
    {
        public override event Action ExamFinished;

        public LeapMotionExam Exam { get; set; }
        public LeapMotionService LeapService { get; set; }

        public LeapExamUserControl(LeapMotionExam Exam, LeapMotionService leapService)
        {
            this.Exam = Exam;
            this.LeapService = leapService;
            leapService.OnLeapFrame += leapService_OnLeapFrame;

            InitializeComponent();

            //TODO: Implement!
            var timer = new Timer(5000);
            timer.Elapsed += (s, e) => { this.Dispatcher.Invoke(() => { CallAction(ExamFinished); }); };
            timer.Start();
        }

        void leapService_OnLeapFrame(Controller controller)
        {
            throw new NotImplementedException();
        }
    }
}
