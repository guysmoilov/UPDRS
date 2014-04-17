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

        public NewExamSetWindow(User user)
        {
            ActiveUser = user;

            // Init exam list
            ExamList = new ExamFactory().GetAllExams();
            SelectedExams = new List<bool>();
            ExamList.ForEach(e => SelectedExams.Add(false));
            DisplayExamSelected = Visibility.Hidden;
            DisplayExamIndex = 0;
            SetDisplayExamInfo(ExamList[DisplayExamIndex]);

            InitializeComponent();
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

        public void SetCheckmarkVisibility(bool isVisible)
        {
            if (isVisible)
            {
                DisplayExamSelected = System.Windows.Visibility.Visible;
            }
            else
            {
                DisplayExamSelected = System.Windows.Visibility.Hidden;
            }
        }

        private void UpArrowButton_Click(object sender, RoutedEventArgs e)
        {
            if (DisplayExamIndex == 0)
            {
                DisplayExamIndex = ExamList.Count;
            }

            DisplayExamIndex--;

            // Update display
            SetCheckmarkVisibility(SelectedExams[DisplayExamIndex]);
            SetDisplayExamInfo(ExamList[DisplayExamIndex]);
        }

        private void DownArrowButton_Click(object sender, RoutedEventArgs e)
        {
            DisplayExamIndex = (DisplayExamIndex + 1) % ExamList.Count;

            // Update display
            SetCheckmarkVisibility(SelectedExams[DisplayExamIndex]);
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


        private void ExamHedaerStackPanel_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SelectedExams[DisplayExamIndex] = !SelectedExams[DisplayExamIndex];
            SetCheckmarkVisibility(SelectedExams[DisplayExamIndex]);
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow(ActiveUser).Show();
            this.Close();
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            // Create new exam set, attach to user, start launching exam windows
            ExamSet examset = new ExamSet();

            using (var context = new UPDRS.DAL.UpdrsContext())
            {
                examset.UserID = ActiveUser.ID;
                examset.ExamTime = DateTime.Now;

                context.ExamSets.Add(examset);
                context.SaveChanges();
            }

            this.Hide();

            for (int i = 0; i < ExamList.Count; i++)
            {
                if (SelectedExams[i])
                {
                    
                    Exam exam = new Exam();

                    // TODO: add additional properties of Exam

                    examset.Exams.Add(exam);

                    // TODO: pass Exam object to exam window.

                    // Create a window using factory
                    var examWindow = new ExamFactory().GetExamWindow(ExamList[i]);
                    
                    examWindow.ShowDialog();

                    // TODO: Save exam results to DB
                }
            }

            // After exam set is done, return to main window
            new MainWindow(ActiveUser).Show();
            this.Close();
        }
    }
}
