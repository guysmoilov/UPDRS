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
    public partial class MouseExamUserControl : ExamUserControl
    {
        public override event Action ExamFinished;

        public MouseClickExam Exam { get; set; }
        private int clickCounter = 0;
        public int ClickCounter
        {
            get { return clickCounter; }
            set 
            { 
                clickCounter = value;
                NotifyPropertyChanged();
            }
        }
        private bool bFlag = false;

        public MouseExamUserControl(MouseClickExam Exam)
        {
            this.Exam = Exam;

            InitializeComponent();

            this.Loaded += (s, e) => StartExam();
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

                        // Show the button
                        TargetButton.Visibility = System.Windows.Visibility.Visible;
                    }
                    else
                    {
                        // Stop listening to events
                        TargetButton.Visibility = System.Windows.Visibility.Hidden;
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

        private void TargetButton_Click(object sender, RoutedEventArgs e)
        {
            ClickCounter++;
            Exam.RecordData(sw.Elapsed);
        }
    }

}
