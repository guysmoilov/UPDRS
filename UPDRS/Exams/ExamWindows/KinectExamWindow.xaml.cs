using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Kinect;
using Coding4Fun.Kinect.Wpf;
using System.IO;
using System.Diagnostics;
//using UPDRS.Kinect;
using UPDRS.Model;
using System.ComponentModel;
using UPDRS.Kinect;

namespace UPDRS.Exams
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class KinectExamWindow : Window, INotifyPropertyChanged
    {
        protected KinectSensor _kinect;
        public KinectSensor Kinect
        {
            get
            {
                return _kinect;
            }
            set
            {
                if (this._kinect != value)
                {
                    if (this._kinect != null)
                    {
                        UninitializeKinectSensor(this._kinect);
                        this._kinect = null;
                    }
                    if (value != null && value.Status == KinectStatus.Connected)
                    {
                        this._kinect = value;
                        InitializeKinectSensor(this._kinect);
                    }
                }
            }
        }
        
        // TODO: get this as param from main window
        public KinectExam Exam { get; set; }

        #region VideoStream

        public WriteableBitmap ColorImageBitmap { get; set; }
        public Int32Rect ColorImageBitmapRect { get; set; }
        public int ColorImageStride { get; set; }
        public Skeleton[] FrameSkeletons { get; set; }
        
        // Consts
        // TODO: Maybe put in configuration file? this probably affects sensitivity
        protected const int COLOR_IMAGE_DPI = 96;
        protected const float SKELETON_STREAM_CORRECTION = 0.5f;
        protected const float SKELETON_STREAM_JITTER_RADIUS = 0.05f;
        protected const float SKELETON_STREAM_MAX_DEVIATION_RADIUS = 0.04f;
        protected const float SKELETON_STREAM_SMOOTHING = 0.5f;

        protected void DiscoverKinectSensor()
        {
            KinectSensor.KinectSensors.StatusChanged += KinectSensors_StatusChanged;
            this.Kinect = KinectSensor.KinectSensors.FirstOrDefault(x => x.Status == KinectStatus.Connected);
        }

        protected void KinectSensors_StatusChanged(object sender, StatusChangedEventArgs e)
        {
            switch (e.Status)
            {
                case KinectStatus.Connected:
                    if (this.Kinect == null)
                    {
                        this.Kinect = e.Sensor;
                    }
                    break;
                case KinectStatus.Disconnected:
                    if (this.Kinect == e.Sensor)
                    {
                        this.Kinect = null;
                        this.Kinect = KinectSensor.KinectSensors.FirstOrDefault(x => x.Status == KinectStatus.Connected);
                        if (this.Kinect == null)
                        {
                            MessageBox.Show("Sensor Disconnected. Please reconnect to continue.");
                        }
                    }
                    break;
            }
        }

        protected void InitVideoStream()
        {
            var colorStream = Kinect.ColorStream;
            this.ColorImageBitmap = new WriteableBitmap(colorStream.FrameWidth, colorStream.FrameHeight,
                    COLOR_IMAGE_DPI, COLOR_IMAGE_DPI, PixelFormats.Bgr32, null);
            this.ColorImageBitmapRect = new Int32Rect(0, 0, colorStream.FrameWidth, colorStream.FrameHeight);
            this.ColorImageStride = colorStream.FrameWidth * colorStream.FrameBytesPerPixel;

            Kinect.SkeletonFrameReady += Kinect_SkeletonFrameReady;
            Kinect.ColorFrameReady += Kinect_ColorFrameReady;
            this.FrameSkeletons = new Skeleton[this.Kinect.SkeletonStream.FrameSkeletonArrayLength];
        }

        protected void UninitializeKinectSensor(KinectSensor kinectSensor)
        {
            if (kinectSensor != null)
            {
                kinectSensor.Stop();
                kinectSensor.ColorFrameReady -= Kinect_ColorFrameReady;
                kinectSensor.SkeletonFrameReady -= Kinect_SkeletonFrameReady;
            }
        }

        protected void InitializeKinectSensor(KinectSensor kinectSensor)
        {
            if (kinectSensor != null)
            {
                ColorImageStream colorStream = kinectSensor.ColorStream;
                colorStream.Enable();
                this.ColorImageBitmap = new WriteableBitmap(colorStream.FrameWidth, colorStream.FrameHeight,
                    COLOR_IMAGE_DPI, COLOR_IMAGE_DPI, PixelFormats.Bgr32, null);
                this.ColorImageBitmapRect = new Int32Rect(0, 0, colorStream.FrameWidth, colorStream.FrameHeight);
                this.ColorImageStride = colorStream.FrameWidth * colorStream.FrameBytesPerPixel;

                // Update binding to video stream
                NotifyPropertyChanged();

                kinectSensor.SkeletonStream.Enable(new TransformSmoothParameters()
                {
                    Correction = SKELETON_STREAM_CORRECTION,
                    JitterRadius = SKELETON_STREAM_JITTER_RADIUS,
                    MaxDeviationRadius = SKELETON_STREAM_MAX_DEVIATION_RADIUS,
                    Smoothing = SKELETON_STREAM_SMOOTHING
                });

                kinectSensor.SkeletonFrameReady += Kinect_SkeletonFrameReady;
                kinectSensor.ColorFrameReady += Kinect_ColorFrameReady;
                kinectSensor.Start();
                this.FrameSkeletons = new Skeleton[this.Kinect.SkeletonStream.FrameSkeletonArrayLength];
            }
        }

        protected void Kinect_ColorFrameReady(object sender, ColorImageFrameReadyEventArgs e)
        {
            using (ColorImageFrame frame = e.OpenColorImageFrame())
            {
                if (frame != null)
                {
                    byte[] pixelData = new byte[frame.PixelDataLength];
                    frame.CopyPixelDataTo(pixelData);
                    this.ColorImageBitmap.WritePixels(this.ColorImageBitmapRect, pixelData,
                        this.ColorImageStride, 0);
                }
            }
        }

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

        private bool bFlag = false;

        /// <summary>
        /// This array will store the Skeletons
        /// received with each SkeletonFrame
        /// </summary>
        //private Skeleton[] skeletonData = new Skeleton[6];

        /// <summary>
        /// The skeletons drawn on the scene.
        /// </summary>
        private Dictionary<int, SkeletonDrawing> drawnSkeletons;

        /// <summary>
        /// Window Timers.
        /// </summary>
        DispatcherTimer _timer;
        Stopwatch sw;
        TimeSpan _time;

        public KinectExamWindow(KinectExam exam)
        {
            this.Exam = exam;

            InitializeComponent();

            this.Loaded += (s, e) => { DiscoverKinectSensor(); };
            this.Unloaded += (s, e) => { this.Kinect = null; };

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
                        this.Close();
                    }

                    bFlag = !bFlag;
                }
                _time = _time.Add(TimeSpan.FromSeconds(-1));
            }, Application.Current.Dispatcher);

            _timer.Start();

            drawnSkeletons = new Dictionary<int, SkeletonDrawing>();

            //KinectSensorChooser.KinectSensorChanged += new DependencyPropertyChangedEventHandler(KinectSensorChooser_KinectSensorChanged);
        }

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion
    }
}
