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
using System.Windows.Navigation;
using System.Windows.Shapes;
using UPDRS.Exams;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for NewExamSetUserControl.xaml
    /// </summary>
    public partial class NewExamSetUserControl : MyUserControl
    {
        #region Exam list view model

        public List<ExamBase> ExamList { get; set; }
        public List<bool> SelectedExams { get; set; }
        public int DisplayExamIndex { get; set; }

        protected string _displayExamHeader;
        public string DislpayExamHeader
        {
            get
            {
                return _displayExamHeader;
            }
            set
            {
                _displayExamHeader = value;
                NotifyPropertyChanged();
            }
        }

        protected string _displayExamDescription;
        public string DisplayExamDescription
        {
            get
            {
                return _displayExamDescription;
            }
            set
            {
                _displayExamDescription = value;
                NotifyPropertyChanged();
            }
        }

        protected Visibility _displayExamSelected;
        public Visibility DisplayExamSelected
        {
            get
            {
                return _displayExamSelected;
            }
            set
            {
                _displayExamSelected = value;
                NotifyPropertyChanged();
            }
        }

        protected Visibility _kinectLogoVisibility;
        public Visibility KinectLogoVisibility
        {
            get
            {
                return _kinectLogoVisibility;
            }
            set
            {
                _kinectLogoVisibility = value;
                NotifyPropertyChanged();
            }
        }

        protected Visibility _leapLogoVisibility;
        public Visibility LeapLogoVisibility
        {
            get
            {
                return _leapLogoVisibility;
            }
            set
            {
                _leapLogoVisibility = value;
                NotifyPropertyChanged();
            }
        }

        public void SetDisplayExamInfo(ExamBase exam)
        {
            DislpayExamHeader = exam.Header;
            DisplayExamDescription = exam.Description;

            KinectLogoVisibility = Visibility.Collapsed;
            LeapLogoVisibility = Visibility.Collapsed;

            switch (exam.Sensor)
            {
                case Sensor.None:
                    break;
                case Sensor.Kinect:
                    KinectLogoVisibility = Visibility.Visible;
                    break;
                case Sensor.LeapMotion:
                    LeapLogoVisibility = Visibility.Visible;
                    break;
                default:
                    break;
            }
        }

        public bool IsExamSelected
        {
            get 
            {
                if (SelectedExams != null && SelectedExams.Count > DisplayExamIndex)
                {
                    return SelectedExams[DisplayExamIndex]; 
                }
                else
                {
                    return false;
                }
            }
            set 
            {
                if (SelectedExams != null && SelectedExams.Count > DisplayExamIndex)
                {
                    SelectedExams[DisplayExamIndex] = value;
                    NotifyPropertyChanged();
                }
            }
        }

        #endregion

        public NewExamSetUserControl()
        {
            // Init exam list
            ExamList = new ExamFactory().GetAllExams();
            SelectedExams = new List<bool>();
            ExamList.ForEach(e => SelectedExams.Add(false));
            DisplayExamSelected = Visibility.Hidden;
            DisplayExamIndex = 0;
            SetDisplayExamInfo(ExamList[DisplayExamIndex]);

            InitializeComponent();

            HoverButtons = new List<Button>()
            {
                HomeButton,
                StartButton,
                DisplayedExamButton,
                DownArrowButton,
                UpArrowButton
            };
        }

        #region Click event handlers

        private void DisplayedExamButton_Click(object sender, RoutedEventArgs e)
        {
            IsExamSelected = !IsExamSelected;
        }

        protected void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(HomeClick);
        }

        public event Action HomeClick;

        protected void StartButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = new List<ExamBase>();

            for (int i = 0; i < SelectedExams.Count; i++)
			{
                if (SelectedExams[i])
	            {
                    selected.Add(ExamList[i]);
	            }
			}

            CallAction<IList<ExamBase>>(StartClick, selected);
        }

        public event Action<IList<ExamBase>> StartClick;

        protected void DownArrowButton_Click(object sender, RoutedEventArgs e)
        {
            DisplayExamIndex = (DisplayExamIndex + 1) % ExamList.Count;

            // Update display
            SetDisplayExamInfo(ExamList[DisplayExamIndex]);
        }

        protected void UpArrowButton_Click(object sender, RoutedEventArgs e)
        {
            if (DisplayExamIndex == 0)
            {
                DisplayExamIndex = ExamList.Count;
            }

            DisplayExamIndex--;

            // Update display
            SetDisplayExamInfo(ExamList[DisplayExamIndex]);
        } 

        #endregion
    }
}
