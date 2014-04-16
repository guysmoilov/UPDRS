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
using Microsoft.Kinect;
using System.ComponentModel;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        #region Kinect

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
            //using (SkeletonFrame frame = e.OpenSkeletonFrame())
            //{
            //    if (frame != null)
            //    {
            //        frame.CopySkeletonDataTo(this.FrameSkeletons);
            //        Skeleton skeleton = GetPrimarySkeleton(this.FrameSkeletons);

            //        if (skeleton == null)
            //        {
            //            kinectButton.Visibility = Visibility.Collapsed;
            //        }
            //        else
            //        {
            //            Joint primaryHand = GetPrimaryHand(skeleton);
            //            TrackHand(primaryHand);

            //        }
            //    }
            //}
        }

        //raise event for Kinect sensor status changed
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

        #endregion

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

        public UPDRS.DAL.UpdrsContext Context { get; set; }
        public UPDRS.Model.User ActiveUser { get; set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(UPDRS.Model.User user)
        {
            ActiveUser = user;

            InitializeComponent();

            this.Loaded += (s, e) => { DiscoverKinectSensor(); };
            this.Unloaded += (s, e) => { this.Kinect = null; };
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }

        private void NewExamButton_Click(object sender, RoutedEventArgs e)
        {
            new NewExamSetWindow(ActiveUser).Show();
            this.Close();
        }

        private void ViewResultsButton_Click(object sender, RoutedEventArgs e)
        {
            //TODO: go to results view window
            throw new NotImplementedException();
        }
    }
}
