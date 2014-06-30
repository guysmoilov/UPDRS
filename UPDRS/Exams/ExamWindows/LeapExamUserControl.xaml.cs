using Leap;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Threading;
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
        private bool bFlag = false;

        #region VM

        public Visibility LeftHandVisible { get; set; }
        public double LeftHandTop { get; set; }
        public double LeftHandLeft { get; set; }

        public Visibility RightHandVisible { get; set; }
        public double RightHandTop { get; set; }
        public double RightHandLeft { get; set; }

        #endregion

        public LeapExamUserControl(LeapMotionExam Exam, LeapMotionService leapService)
        {
            this.Exam = Exam;
            this.LeapService = leapService;
            
            LeftHandVisible = System.Windows.Visibility.Collapsed;
            RightHandVisible = System.Windows.Visibility.Collapsed;

            InitializeComponent();
        }

        void leapService_OnLeapFrame(Controller controller)
        {
            if (!bFlag) return; // Exam is not currently in progress

            Leap.Frame frame = controller.Frame();

            DrawHands(controller);

            if (twoHands(frame)) // TODO: Save frame even if there are not two hands
            {
                //first = left, second = right

                HandList hands = frame.Hands;
                Hand firstHand = hands.Leftmost;
                Hand secondHand = hands.Rightmost;

                Exam.RecordData(frame, sw.Elapsed); 
            }
        }

        void DrawHands(Controller controller)
        {
            var frame = controller.Frame();
            var hands = frame.Hands;

            if (hands.Count > 0)
            {
                var leftHand = hands.Leftmost;
                LeftHandVisible = Visibility.Visible;

                var normalizedLeft = LeapService.GetNormalizedX(leftHand.PalmPosition.x);
                LeftHandLeft = normalizedLeft * HandCanvas.ActualWidth;

                var normalizedTop = LeapService.GetNormalizedY(leftHand.PalmPosition.y);
                LeftHandTop = (1 - normalizedTop) * HandCanvas.ActualHeight;

                if (hands.Count > 1)
                {
                    var rightHand = hands.Rightmost;
                    RightHandVisible = System.Windows.Visibility.Visible;

                    normalizedLeft = LeapService.GetNormalizedX(rightHand.PalmPosition.x);
                    RightHandLeft = normalizedLeft * HandCanvas.ActualWidth;

                    normalizedTop = LeapService.GetNormalizedY(rightHand.PalmPosition.y);
                    RightHandTop = (1 - normalizedTop) * HandCanvas.ActualHeight;
                }
                else
                {
                    RightHandVisible = Visibility.Collapsed;
                }
            }
            else
            {
                LeftHandVisible = Visibility.Collapsed;
                RightHandVisible = Visibility.Collapsed;
            }

            NotifyPropertyChanged();
        }

        public bool twoHands(Leap.Frame frame)
        {
            if (frame.Hands.Count == 2)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// Window Timers.
        DispatcherTimer _timer;
        Stopwatch sw;
        TimeSpan _time;

        protected void StartExam()
        {
            string message = "Get Ready...";
            _time = TimeSpan.FromSeconds(10);

            sw = new Stopwatch();

            _timer = new DispatcherTimer(new TimeSpan(0, 0, 1), DispatcherPriority.Normal, delegate
            {
                tbTime.Text = message + _time.Seconds.ToString();
                if (_time == TimeSpan.Zero)
                {
                    _timer.Stop();
                    message = null;

                    if (!bFlag)
                    {
                        tbTime.Text = "GO!";
                        sw.Start();
                        // exam duration 15 sec
                        _time = TimeSpan.FromSeconds(15);
                        _timer.Start();
                    }
                    else
                    {
                        // Stop listening to leap events
                        LeapService.OnLeapFrame -= leapService_OnLeapFrame;
                        sw.Stop();
                        tbTime.Text = String.Format("Completed (captured {0} events)!", Exam.ExamData.Count);

                        // Save data to file
                        Exam.SaveData();

                        // display graph
                        //new ResultWindow(CurrentExam).Show();
                        //Exam.ReadData();
                        CallAction(ExamFinished);
                    }

                    bFlag = !bFlag;
                }
                _time = _time.Add(TimeSpan.FromSeconds(-1));
            }, Application.Current.Dispatcher);

            _timer.Start();
        }

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            PreviewFinished(PreviewControl, ExamControl);
            LeapService.OnLeapFrame += leapService_OnLeapFrame;
            StartExam();
        }
    }

}
