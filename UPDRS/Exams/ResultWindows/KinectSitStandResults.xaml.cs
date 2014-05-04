using Microsoft.Research.DynamicDataDisplay.DataSources;
using Microsoft.Research.DynamicDataDisplay;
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

namespace UPDRS.Exams.ResultWindows
{
    /// <summary>
    /// Interaction logic for KinectSitStandResults.xaml
    /// </summary>
    public partial class KinectSitStandResults : ExamResultsUserControl
    {
        public KinectSitStandExam Exam { get; set; }

        private double grade;

        public double Grade
        {
            get { return grade; }
            set 
            { 
                grade = value;
                NotifyPropertyChanged();
            }
        }

        public KinectSitStandResults(KinectSitStandExam exam)
        {
            Exam = exam;

            InitializeComponent();
            
            HoverButtons = new List<Button>() { CloseButton };
        }

        public override void Show()
        {
            Grade = Exam.CalculateGrade();
            ShowChart(Exam.ExamData, Exam.ExpectedY, Exam.Threshold);
            CallAction(CalculationFinished);
        }

        public override event Action CalculationFinished;
        override public event Action Close;
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(Close);
        }

        #region Chart

        protected void ClearLines()
        {
            var lgc = new List<IPlotterElement>();
            foreach (var x in Plotter.Children)
            {
                if (x is LineGraph || x is ElementMarkerPointsGraph)
                    lgc.Add(x);
            }

            foreach (var x in lgc)
            {
                Plotter.Children.Remove(x);
            }
        }

        protected void ShowChart(IEnumerable<JointData> filteredExamData, IList<double> expectedY, double threshold)
        {
            ClearLines();

            List<int> xAxisSource = new List<int>();
            List<double> yAxisSource = new List<double>();
            List<double> yAxisExpectedSource = new List<double>();
            List<double> yAxisThreshold = new List<double>();

            int i = 0;

            foreach (JointData joint in filteredExamData) 
            {
                //xAxisSource[i] = joint.DataTime;
                xAxisSource.Add(i);
                yAxisSource.Add(joint.Y);
                yAxisExpectedSource.Add(expectedY[i]);
                yAxisThreshold.Add(threshold);
                i++;
            }

            var xEnumSrc = new EnumerableDataSource<int>(xAxisSource);
            var yEnumSrc = new EnumerableDataSource<double>(yAxisSource);
            var yEnumExpectedSrc = new EnumerableDataSource<double>(yAxisExpectedSource);
            var yEnumThreshold = new EnumerableDataSource<double>(yAxisThreshold);

            //set the mappings

            xEnumSrc.SetXMapping(x => x);
            yEnumSrc.SetYMapping(y => y);
            yEnumThreshold.SetYMapping(y => y);
            yEnumExpectedSrc.SetYMapping(y => y);

            //combine into CompositeDataSource
            CompositeDataSource compositeSource = new CompositeDataSource(xEnumSrc, yEnumSrc);
            CompositeDataSource compositeThresholdSource = new CompositeDataSource(xEnumSrc, yEnumThreshold);
            CompositeDataSource compositeExpectedSource = new CompositeDataSource(xEnumSrc, yEnumExpectedSrc);

            //draw the graph
            Plotter.AddLineGraph(compositeSource,Brushes.Blue.Color, 3, "Recorded body movement");
            Plotter.AddLineGraph(compositeExpectedSource, Brushes.Green.Color, 3, "Expected body movement");
            Plotter.AddLineGraph(compositeThresholdSource, Brushes.Red.Color, 3, "Threshold");

        }

        #endregion
    }
}
