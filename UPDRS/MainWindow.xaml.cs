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
using UPDRS.Kinect;
using UPDRS.DAL;
using UPDRS.Exams.ResultWindows;
using System.Runtime.InteropServices;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        #region Kinect

        public KinectService KinectService { get; protected set; }
        public KinectSensor Kinect { get; protected set; }
        public WriteableBitmap ColorImageBitmap { get; protected set; }
        public Skeleton[] FrameSkeletons { get; protected set; }

        #endregion

        #region HoverButton

        [DllImport("User32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        public float handX { get; set; }
        public float handY { get; set; }

        public IEnumerable<Button> HoverButtons { get; set; }
        public Button selected { get; set; }
        public bool ShowHoverButton { get; set; }

        protected void kinectButton_Click(object sender, RoutedEventArgs e)
        {
            selected.RaiseEvent(new RoutedEventArgs(Button.ClickEvent, selected));
        }

        protected void Kinect_SkeletonFrameReady(SkeletonFrameReadyEventArgs e)
        {
            if (!ShowHoverButton)
            {
                kinectButton.Visibility = Visibility.Collapsed;
            }
            else
            {
                var primary = KinectService.GetPrimarySkeleton(FrameSkeletons);

                if (primary == null)
                {
                    kinectButton.Visibility = Visibility.Collapsed;
                }
                else
                {
                    Joint primaryHand = GetPrimaryHand(primary);
                    TrackHand(primaryHand);
                } 
            }
        }

        // move mouse to the position

        private void SetPosition(int a, int b)
        {
            SetCursorPos(a, b);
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

               // SetPosition((int)handX, (int)handY);

                if (isHandOver(kinectButton, HoverButtons))
                {
                    kinectButton.Hovering();
                }
                else
                {
                    kinectButton.Release();
                    selected = null;
                }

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
        private bool isHandOver(FrameworkElement hand, IEnumerable<Button> buttonslist)
        {
            var handTopLeft = new Point(Canvas.GetLeft(hand), Canvas.GetTop(hand));
            var handX = handTopLeft.X + hand.ActualWidth / 2;
            var handY = handTopLeft.Y + hand.ActualHeight / 2;

            if (buttonslist != null)
            {
                try
                {
                    foreach (Button target in buttonslist)
                    {
                        //Point targetTopLeft = new Point(Canvas.GetLeft(target), Canvas.GetTop(target));
                        try
                        {
                            // Without this check, lots of InvalidOperationExceptions are thrwon
                            if (target.FindCommonVisualAncestor(HoverCanvas) == HoverCanvas)
                            {
                                Point targetTopLeft = target.TransformToAncestor(HoverCanvas).Transform(new Point(0, 0));
                                if (handX > targetTopLeft.X &&
                                    handX < targetTopLeft.X + target.ActualWidth &&
                                    handY > targetTopLeft.Y &&
                                    handY < targetTopLeft.Y + target.ActualHeight)
                                {
                                    if (selected != target)
                                    {
                                        if (selected != null)
                                        {
                                            var leaveArgs = new MouseEventArgs(Mouse.PrimaryDevice, 0);
                                            leaveArgs.RoutedEvent = Button.MouseLeaveEvent;
                                            selected.RaiseEvent(leaveArgs);
                                        }
                                        var enterArgs = new MouseEventArgs(Mouse.PrimaryDevice, 0);
                                        enterArgs.RoutedEvent = Button.MouseEnterEvent;
                                        target.RaiseEvent(enterArgs);
                                    }
                                    selected = target;
                                    return true;
                                }
                            } 
                        }
                        catch (NullReferenceException e)
                        {
                            // There was an attempt to access a button that is already null
                            System.Diagnostics.Debug.WriteLine("Null ref exception caught in isHandOver");
                        }
                    }
                }
                catch (InvalidOperationException e)
                {
                    // This seems to be caused by race condition when switching pages
                    System.Diagnostics.Debug.WriteLine("InvalidOperationException in isHandOver. Detail: " + e.Message);
                    if (selected != null)
                    {
                        var leaveArgs = new MouseEventArgs(Mouse.PrimaryDevice, 0);
                        leaveArgs.RoutedEvent = Button.MouseLeaveEvent;
                        selected.RaiseEvent(leaveArgs);
                    }
                    return false;
                }
            }

            if (selected != null)
            {
                var leaveArgs = new MouseEventArgs(Mouse.PrimaryDevice, 0);
                leaveArgs.RoutedEvent = Button.MouseLeaveEvent;
                selected.RaiseEvent(leaveArgs);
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

        protected UIElement PrepareMainMenu()
        {
            var mainMenu = new MainMenuUserControl();

            // Main menu event handlers
            mainMenu.NewExamClicked += delegate()
            {
                ActivePage = PrepareNewExamSetUserControl();
            };

            mainMenu.ViewResultsClicked += delegate()
            {
                ActivePage = PrepareViewResultsUserControl();
            };

            mainMenu.LogoutClicked += delegate()
            {
                new LoginWindow().Show();
                this.Close();
            };

            //mainMenu.ExitClicked += delegate()
            //{
            //    this.Close();
            //};

            selected = null;
            HoverButtons = mainMenu.HoverButtons;

            return mainMenu;
        }

        protected UIElement PrepareViewResultsUserControl()
        {
            var results = new ViewResultsUserControl();

            results.Back += () => ActivePage = PrepareMainMenu();
            results.View += () =>
                {
                    ActivePage = PrepareViewResultsUserControl2();
                };

            selected = null;
            HoverButtons = results.HoverButtons;

            return results;
        }

        protected UIElement PrepareViewResultsUserControl2()
        {
            var results2 = new ViewResultsUserControl2();

            results2.Back += () => ActivePage = PrepareViewResultsUserControl();
            results2.View += () =>
                {
                    var examTypes = from exam in results2.SelectedExams select exam.ExamType;
                    var fromDate = results2.FromDate;
                    var toDate = results2.ToDate;

                    ActivePage = PrepareHistoryGraphUserControl(fromDate, toDate, examTypes);
                };

            selected = null;
            HoverButtons = results2.HoverButtons;

            return results2;
        }

        protected UIElement PrepareHistoryGraphUserControl(DateTime fromDate, DateTime toDate, IEnumerable<UPDRS.Model.ExamType> examTypes)
        {
            var history = new HistoryGraphUserControl(fromDate, toDate, examTypes, ActiveUser);

            history.Back += () => ActivePage = PrepareViewResultsUserControl();

            selected = null;
            HoverButtons = history.HoverButtons;

            return history;
        }

        protected int ActiveExamIndex { get; set; }
        protected UPDRS.Model.ExamSet ActiveExamSet { get; set; }
        protected IList<ExamBase> RunningExams { get; set; }

        protected UIElement PrepareExamResultsUserControl(ExamBase exam)
        {
            var resultsControl = new ExamFactory().GetExamResultsControl(exam);
            resultsControl.Close += AdvanceExam;
            selected = null;

            resultsControl.CalculationFinished += () =>
            {
                HoverButtons = resultsControl.HoverButtons;
                ShowHoverButton = true;

                // Save completed exam to DB
                using (var context = new UpdrsContext())
                {
                    context.Exams.Add(new UPDRS.Model.Exam() { ExamSetID = ActiveExamSet.ID, ExamType = exam.ExamType, ExamDataFileName = exam.DataFileName, Grade = resultsControl.Grade });
                    context.SaveChanges();
                }
            };

            resultsControl.Show();
            return resultsControl;
        }

        protected void ShowExamResults()
        {
            var exam = RunningExams[ActiveExamIndex];

            

            // Show results view
            ActivePage = PrepareExamResultsUserControl(exam);
        }

        protected void AdvanceExam()
        {
            // Advance to next exam
            ActiveExamIndex++;

            // Check if any more exams remain
            if (ActiveExamIndex >= RunningExams.Count)
            {
                ActivePage = PrepareMainMenu();
                ShowHoverButton = true;
            }
            else
            {
                // Hide annoying flying hand during exam
                ShowHoverButton = false;

                // Show exam, when it finishes show results
                var exam = RunningExams[ActiveExamIndex];
                var examControl = new ExamFactory().GetExamControl(exam);

                examControl.ExamFinished += ShowExamResults;

                ActivePage = examControl;
            }
        }

        protected UIElement PrepareNewExamSetUserControl()
        {
            var newExamSet = new NewExamSetUserControl();

            newExamSet.HomeClick += delegate()
            {
                ActivePage = PrepareMainMenu();
            };

            newExamSet.StartClick += delegate(IList<ExamBase> examList)
            {
                RunningExams = examList;

                // Create new exam set and save to DB
                using (var context = new UpdrsContext())
                {
                    ActiveExamSet = context.ExamSets.Add(new Model.ExamSet() { ExamTime = DateTime.Now, UserID = ActiveUser.ID });
                    context.SaveChanges();
                }

                // Advance to the first exam
                ActiveExamIndex = -1;
                AdvanceExam();
            };

            selected = null;
            HoverButtons = newExamSet.HoverButtons;

            return newExamSet;
        }

        #endregion

        public UPDRS.DAL.UpdrsContext Context { get; set; }
        public UPDRS.Model.User ActiveUser { get; set; }

        public MainWindow(UPDRS.Model.User user)
        {
            ActiveUser = user;

            // Start in main menu
            ShowHoverButton = true;
            ActivePage = PrepareMainMenu();

            // Kinect init
            this.KinectService = KinectService.Instance;
            this.Kinect = KinectService.Kinect;

            this.ColorImageBitmap = KinectService.ColorImageBitmap;
            this.FrameSkeletons = KinectService.FrameSkeletons;

            KinectService.SkeletonFrameReady += this.Kinect_SkeletonFrameReady;

            InitializeComponent();
        }
    }
}
