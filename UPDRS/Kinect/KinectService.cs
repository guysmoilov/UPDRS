using Microsoft.Kinect;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UPDRS.Kinect
{
    public class KinectService
    {
        #region Singleton

        protected static KinectService _instance;

        public static KinectService Instance
        {
            get 
            {
                if (_instance == null)
                {
                    _instance = new KinectService();
                }

                return _instance; 
            }
        }

        #endregion

        protected KinectService()
        {
            DiscoverKinectSensor();

            ImageFrameReady += WriteColorImage;
            SkeletonFrameReady += WriteSkeletons;
        }

        #region Consts

        // TODO: Maybe put in configuration file? this probably affects sensitivity
        protected const int COLOR_IMAGE_DPI = 96;
        protected const float SKELETON_STREAM_CORRECTION = 0.5f;
        protected const float SKELETON_STREAM_JITTER_RADIUS = 0.05f;
        protected const float SKELETON_STREAM_MAX_DEVIATION_RADIUS = 0.04f;
        protected const float SKELETON_STREAM_SMOOTHING = 0.5f;

        #endregion

        #region Consumer facing

        public event Action<ColorImageFrameReadyEventArgs> ImageFrameReady;
        public event Action<SkeletonFrameReadyEventArgs> SkeletonFrameReady;

        protected void CallAction<T>(Action<T> action, T parameter)
        {
            if (action != null)
	        {
                action(parameter);
	        }
        }

        public Skeleton[] FrameSkeletons { get; protected set; }
        public Skeleton PrimarySkeleton { get; protected set; }
        public WriteableBitmap ColorImageBitmap { get; protected set; }

        protected void WriteColorImage(ColorImageFrameReadyEventArgs e)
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

        protected void WriteSkeletons(SkeletonFrameReadyEventArgs e)
        {
            using (var frame = e.OpenSkeletonFrame())
            {
                if (frame != null)
                {
                    frame.CopySkeletonDataTo(this.FrameSkeletons);
                    PrimarySkeleton = GetPrimarySkeleton(FrameSkeletons);
                }
            }
        }

        /// <summary>
        /// Returns the skeleton closest to the kinect sensor
        /// </summary>
        /// <param name="skeletons"></param>
        /// <returns></returns>
        public static Skeleton GetPrimarySkeleton(Skeleton[] skeletons)
        {
            Skeleton skeleton = null;
            if (skeletons != null)
            {
                for (int i = 0; i < skeletons.Length; i++)
                {
                    if (skeletons[i] != null && skeletons[i].TrackingState == SkeletonTrackingState.Tracked)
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

        #endregion

        #region Kinect manipulation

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
                            // TODO: Maybe find a way to let consumers know all kinects are disconnected?
                            Debug.WriteLine(DateTime.Now + " KinectService: All Kinect sensors disconnected!");
                        }
                    }
                    break;
            }
        }

        protected KinectSensor _kinect;
        public KinectSensor Kinect
        {
            get
            {
                return _kinect;
            }
            protected set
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
        
        protected Int32Rect ColorImageBitmapRect { get; set; }
        protected int ColorImageStride { get; set; }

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
                // Image stream
                ColorImageStream colorStream = kinectSensor.ColorStream;
                colorStream.Enable();
                this.ColorImageBitmap = new WriteableBitmap(colorStream.FrameWidth, colorStream.FrameHeight,
                    COLOR_IMAGE_DPI, COLOR_IMAGE_DPI, PixelFormats.Bgr32, null);
                this.ColorImageBitmapRect = new Int32Rect(0, 0, colorStream.FrameWidth, colorStream.FrameHeight);
                this.ColorImageStride = colorStream.FrameWidth * colorStream.FrameBytesPerPixel;

                kinectSensor.ColorFrameReady += Kinect_ColorFrameReady;

                // Skeleton stream
                kinectSensor.SkeletonStream.Enable(new TransformSmoothParameters()
                {
                    Correction = SKELETON_STREAM_CORRECTION,
                    JitterRadius = SKELETON_STREAM_JITTER_RADIUS,
                    MaxDeviationRadius = SKELETON_STREAM_MAX_DEVIATION_RADIUS,
                    Smoothing = SKELETON_STREAM_SMOOTHING
                });
                this.FrameSkeletons = new Skeleton[this.Kinect.SkeletonStream.FrameSkeletonArrayLength];
                kinectSensor.SkeletonFrameReady += Kinect_SkeletonFrameReady;


                kinectSensor.Start();
            }
        }

        void Kinect_SkeletonFrameReady(object sender, SkeletonFrameReadyEventArgs e)
        {
            CallAction<SkeletonFrameReadyEventArgs>(SkeletonFrameReady, e);
        }

        protected void Kinect_ColorFrameReady(object sender, ColorImageFrameReadyEventArgs e)
        {
            CallAction<ColorImageFrameReadyEventArgs>(ImageFrameReady, e);
        }

        #endregion
    }
}
