using Microsoft.Kinect;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Threading;
using UPDRS.Kinect;

namespace UPDRS.Exams
{
    /// <summary>
    /// Interaction logic for KinectExamUserControl.xaml
    /// </summary>
    public partial class KinectExamUserControl : ExamUserControl
    {
        #region Kinect

        public KinectService KinectService { get; set; }
        public KinectSensor Kinect { get; set; }
        public Skeleton[] FrameSkeletons { get; set; }

        /// <summary>
        /// The skeletons drawn on the scene.
        /// </summary>
        private Dictionary<int, SkeletonDrawing> drawnSkeletons;
        private bool bFlag = false;

        protected void Kinect_SkeletonFrameReady(object sender, SkeletonFrameReadyEventArgs e)
        {
            // use flag not to track movements, on timer flag will change to true.
            if (bFlag == false) return;

            // Opens the received SkeletonFrame
            using (SkeletonFrame skeletonFrame = e.OpenSkeletonFrame())
            {
                // Skeleton frame might be null if we are too late or if the Kinect has been stopped
                if (skeletonFrame == null)
                    return;

                // Copies the data in a Skeleton array (6 items) 
                skeletonFrame.CopySkeletonDataTo(FrameSkeletons);

                // Retrieves Skeleton objects with Tracked state
                var trackedSkeletons = FrameSkeletons.Where(s => s.TrackingState == SkeletonTrackingState.Tracked);

                // By default, assume all the drawn skeletons are inactive
                foreach (SkeletonDrawing skeleton in drawnSkeletons.Values)
                    skeleton.Status = ActivityState.Inactive;

                foreach (Skeleton trackedSkeleton in trackedSkeletons)
                {
                    SkeletonDrawing skeletonDrawing;
                    // Checks if the tracked skeleton is already drawn.
                    if (!drawnSkeletons.ContainsKey(trackedSkeleton.TrackingId))
                    {
                        // If not, create a new drawing on our canvas
                        skeletonDrawing = new SkeletonDrawing(this.SkeletonCanvas);
                        drawnSkeletons.Add(trackedSkeleton.TrackingId, skeletonDrawing);
                    }
                    else
                    {
                        skeletonDrawing = drawnSkeletons[trackedSkeleton.TrackingId];
                    }

                    // Update the drawing
                    foreach (Joint joint in trackedSkeleton.Joints)
                    {

                        // Transforms a SkeletonPoint to a ColorImagePoint
                        //var colorPoint = Kinect.MapSkeletonPointToColor(joint.Position, Kinect.ColorStream.Format);
                        var colorPoint = Kinect.CoordinateMapper.MapSkeletonPointToColorPoint(joint.Position, Kinect.ColorStream.Format);
                        // Scale the ColorImagePoint position to the current window size
                        var point = new Point((int)colorPoint.X / 640.0 * this.ActualWidth, (int)colorPoint.Y / 480.0 * this.ActualHeight);
                        // update the position of that joint
                        skeletonDrawing.Update(joint.JointType, point, joint.Position.Z);

                        JointData data = new JointData() { ElapsedTime = sw.Elapsed, JointType = joint.JointType, X = joint.Position.X, Y = joint.Position.Y, Z = joint.Position.Z };

                        if (joint.JointType == JointType.ElbowLeft || joint.JointType == JointType.ElbowRight)
                            Exam.ExamData.Add(data);
                    }

                    skeletonDrawing.Status = ActivityState.Active;
                }


                foreach (SkeletonDrawing skeleton in drawnSkeletons.Values)
                {
                    // Erase all the still inactive drawing. It means they are not tracked anymore.
                    if (skeleton.Status == ActivityState.Inactive)
                        skeleton.Erase();
                }

                this.InvalidateVisual();
            }
        }

        #endregion

        public override event Action ExamFinished;

        public KinectExam Exam { get; set; }

        public KinectExamUserControl(KinectExam exam, KinectService service)
        {
            this.KinectService = service;
            this.Exam = exam;
            this.FrameSkeletons = service.FrameSkeletons;

            InitializeComponent();

            this.Loaded += (s, e) => StartExam();
        }

        #region Exam

        /// <summary>
        /// Window Timers.
        /// </summary>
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
                        sw.Stop();
                        tbTime.Text = String.Format("Completed (captured {0} events)!", Exam.ExamData.Count);

                        // Save data to file
                        Exam.SaveData();

                        // display graph
                        //new ResultWindow(CurrentExam).Show();
                        CallAction(ExamFinished);
                    }

                    bFlag = !bFlag;
                }
                _time = _time.Add(TimeSpan.FromSeconds(-1));
            }, Application.Current.Dispatcher);

            _timer.Start();

            drawnSkeletons = new Dictionary<int, SkeletonDrawing>();
        }

        #endregion
    }
}
