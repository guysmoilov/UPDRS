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
using UPDRS.Model;
using UPDRS.Exams;
using System.ComponentModel;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for NewExamSetWindow.xaml
    /// </summary>
    public partial class NewExamSetWindow : Window, INotifyPropertyChanged
    {
        public User ActiveUser { get; set; }
        public List<ExamBase> ExamList { get; set; }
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

        public NewExamSetWindow(User user)
        {
            ActiveUser = user;
            ExamList = new ExamFactory().GetAllExams();
            DisplayExamIndex = 0;
            SetDisplayExamInfo(ExamList[DisplayExamIndex]);

            InitializeComponent();
        }

        public void SetDisplayExamInfo(ExamBase exam)
        {
            DislpayExamHeader = exam.Header;
            DisplayExamDescription = exam.Description;

            KinectLogoVisibility = System.Windows.Visibility.Collapsed;
            LeapLogoVisibility = System.Windows.Visibility.Collapsed;

            switch (exam.Sensor)
            {
                case Sensor.None:
                    break;
                case Sensor.Kinect:
                    KinectLogoVisibility = System.Windows.Visibility.Visible;
                    break;
                case Sensor.LeapMotion:
                    LeapLogoVisibility = System.Windows.Visibility.Visible;
                    break;
                default:
                    break;
            }
        }

        private void UpArrowButton_Click(object sender, RoutedEventArgs e)
        {
            if (DisplayExamIndex == 0)
            {
                DisplayExamIndex = ExamList.Count;
            }

            DisplayExamIndex--;

            SetDisplayExamInfo(ExamList[DisplayExamIndex]);
        }

        private void DownArrowButton_Click(object sender, RoutedEventArgs e)
        {
            DisplayExamIndex = (DisplayExamIndex + 1) % ExamList.Count;
            SetDisplayExamInfo(ExamList[DisplayExamIndex]);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
