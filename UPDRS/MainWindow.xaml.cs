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
using UPDRS.Exams;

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

        #endregion

        #region HoverButton

        public float handX { get; set; }
        public float handY { get; set; }

        public List<Button> buttons { get; set; }
        public Button selected { get; set; }

        protected void InitializeButtons()
        {
            //this.buttons = new List<Button>()
            //{
            //    NewExamButton,
            //    ViewResultsButton,
            //    HelpButton,
            //    LogoutButton,
            //    ExitButton
            //};
        }

        protected void kinectButton_Click(object sender, RoutedEventArgs e)
        {
            selected.RaiseEvent(new RoutedEventArgs(Button.ClickEvent, selected));
        }

        protected void Kinect_SkeletonFrameReady(object sender, SkeletonFrameReadyEventArgs e)
        {
            using (SkeletonFrame frame = e.OpenSkeletonFrame())
            {
                if (frame != null)
                {
                    frame.CopySkeletonDataTo(this.FrameSkeletons);
                    Skeleton skeleton = GetPrimarySkeleton(this.FrameSkeletons);

                    if (skeleton == null)
                    {
                        kinectButton.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        Joint primaryHand = GetPrimaryHand(skeleton);
                        TrackHand(primaryHand);

                    }
                }
            }
        }

        //track and display hand
        private void TrackHand(Joint hand)
        {
            if (hand.TrackingState == JointTrackingState.NotTracked)
            {
                kinectButton.Visibility = System.Windows.Visibility.Collapsed;
            }
            else
            {
                kinectButton.Visibility = System.Windows.Visibility.Visible;

                DepthImagePoint point;
                try
                {
                    // TODO: Correct resolution
                    point = this.Kinect.MapSkeletonPointToDepth(hand.Position, DepthImageFormat.Resolution640x480Fps30);
                }
                catch (NullReferenceException)
                {
                    // Kinect sensor was unintialized while we were working on the frame
                    return;
                }

                handX = (int)((point.X * LayoutRoot.ActualWidth / this.Kinect.DepthStream.FrameWidth) -
                    (kinectButton.ActualWidth / 2.0));
                handY = (int)((point.Y * LayoutRoot.ActualHeight / this.Kinect.DepthStream.FrameHeight) -
                    (kinectButton.ActualHeight / 2.0));
                Canvas.SetLeft(kinectButton, handX);
                Canvas.SetTop(kinectButton, handY);

                if (isHandOver(kinectButton, buttons)) kinectButton.Hovering();
                else kinectButton.Release();
                if (hand.JointType == JointType.HandRight)
                {
                    kinectButton.ImageSource = "/Images/RightHand.png";
                    kinectButton.ActiveImageSource = "/Images/RightHand.png";
                }
                else
                {
                    kinectButton.ImageSource = "/Images/LeftHand.png";
                    kinectButton.ActiveImageSource = "/Images/LeftHand.png";
                }
            }
        }

        //detect if hand is overlapping over any button
        private bool isHandOver(FrameworkElement hand, List<Button> buttonslist)
        {
            var handTopLeft = new Point(Canvas.GetLeft(hand), Canvas.GetTop(hand));
            var handX = handTopLeft.X + hand.ActualWidth / 2;
            var handY = handTopLeft.Y + hand.ActualHeight / 2;

            if (buttonslist != null)
            {
                foreach (Button target in buttonslist)
                {
                    //Point targetTopLeft = new Point(Canvas.GetLeft(target), Canvas.GetTop(target));
                    Point targetTopLeft = target.TransformToAncestor(HoverCanvas).Transform(new Point(0, 0));
                    if (handX > targetTopLeft.X &&
                        handX < targetTopLeft.X + target.ActualWidth &&
                        handY > targetTopLeft.Y &&
                        handY < targetTopLeft.Y + target.ActualHeight)
                    {
                        selected = target;
                        return true;
                    }
                } 
            }

            return false;
        }

        private static Joint GetPrimaryHand(Skeleton skeleton)
        {
            Joint primaryHand = new Joint();
            if (skeleton != null)
            {
                primaryHand = skeleton.Joints[JointType.HandLeft];
                Joint rightHand = skeleton.Joints[JointType.HandRight];
                if (rightHand.TrackingState != JointTrackingState.NotTracked)
                {
                    if (primaryHand.TrackingState == JointTrackingState.NotTracked)
                    {
                        primaryHand = rightHand;
                    }
                    else
                    {
                        if (primaryHand.Position.Z > rightHand.Position.Z)
                        {
                            primaryHand = rightHand;
                        }
                    }
                }
            }
            return primaryHand;
        }

        //get the skeleton closest to the Kinect sensor
        private static Skeleton GetPrimarySkeleton(Skeleton[] skeletons)
        {
            Skeleton skeleton = null;
            if (skeletons != null)
            {
                for (int i = 0; i < skeletons.Length; i++)
                {
                    if (skeletons[i].TrackingState == SkeletonTrackingState.Tracked)
                    {
                        if (skeleton == null)
                        {
                            skeleton = skeletons[i];
                        }
                        else
                        {
                            if (skeleton.Position.Z > skeletons[i].Position.Z)
                            {
                                skeleton = skeletons[i];
                            }
                        }
                    }
                }
            }
            return skeleton;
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

        #region Pages

        protected UIElement _activePage;
        public UIElement ActivePage 
        { 
            get
            {
                return _activePage;
            }
            set
            {
                _activePage = value;
                NotifyPropertyChanged();
            }
        }

        #endregion

        public UPDRS.DAL.UpdrsContext Context { get; set; }
        public UPDRS.Model.User ActiveUser { get; set; }

        protected UIElement PrepareMainMenu()
        {
            var mainMenu = new MainMenuUserControl();

            // Main menu event handlers
            mainMenu.NewExamClicked += delegate()
            {
                //TODO: Switch to new exam user control
                ActivePage = PrepareNewExamSetUserControl();
            };

            mainMenu.ViewResultsClicked += delegate()
            {
                //TODO: Switch to view results user control
            };

            mainMenu.ViewResultsClicked += delegate()
            {
                //TODO: Switch to view results user control
            };

            mainMenu.LogoutClicked += delegate()
            {
                new LoginWindow().Show();
                this.Close();
            };

            mainMenu.ExitClicked += delegate()
            {
                this.Close();
            };

            return mainMenu;
        }

        protected UIElement PrepareNewExamSetUserControl()
        {
            var newExamSet = new NewExamSetUserControl();

            newExamSet.HomeClick += delegate()
            {
                ActivePage = PrepareMainMenu();
            };

            newExamSet.StartClick += delegate(IEnumerable<ExamBase> examList)
            {
                this.Hide();

                foreach (var exam in examList)
                {
                    // TODO: Make this work with user controls
                    var examWin = new ExamFactory().GetExamWindow(exam);
                    examWin.ShowDialog();
                }

                ActivePage = PrepareMainMenu();
                this.Show();
            };

            return newExamSet;
        }

        public MainWindow(UPDRS.Model.User user)
        {
            ActiveUser = user;

            // Start in main menu
            ActivePage = PrepareMainMenu();

            InitializeComponent();
            InitializeButtons();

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
