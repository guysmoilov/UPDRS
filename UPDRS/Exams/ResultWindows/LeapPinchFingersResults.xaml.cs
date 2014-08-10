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
using Microsoft.Research.DynamicDataDisplay.ViewportRestrictions;

namespace UPDRS.Exams.ResultWindows
{
    /// <summary>
    /// Interaction logic for LeapTremorAtActivityResults.xaml
    /// </summary>
    public partial class LeapPinchFingersResults : ExamResultsUserControl
    {

        public LeapPinchFingersExam Exam { get; set; }
        
        private double _leftHandAverage;

        public double LeftHandAverage
        {
            get { return _leftHandAverage; }
            set
            {
                _leftHandAverage = value;
                NotifyPropertyChanged();
            }
        }

        private double _rightHandAverage;

        public double RightHandAverage
        {
            get { return _rightHandAverage; }
            set
            {
                _rightHandAverage = value;
                NotifyPropertyChanged();
            }
        }

        public LeapPinchFingersResults(LeapPinchFingersExam exam)
        {
            Exam = exam;

            InitializeComponent();

            HoverButtons = new List<Button>() { CloseButton };
        }

        public override void Show()
        {
            Grade = Exam.CalculateGrade();
            ShowChart();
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

        public class DisplayRange
        {
            public double Start { get; set; }
            public double End { get; set; }

            public DisplayRange(double start, double end)
            {
                Start = start;
                End = end;
            }
        }

        public class ViewportAxesRangeRestriction : IViewportRestriction
        {
            public DisplayRange XRange = null;
            public DisplayRange YRange = null;

            public Rect Apply(Rect oldVisible, Rect newVisible, Viewport2D viewport)
            {
                if (XRange != null)
                {
                    newVisible.X = XRange.Start;
                    newVisible.Width = XRange.End - XRange.Start;
                }

                if (YRange != null)
                {
                    newVisible.Y = YRange.Start;
                    newVisible.Height = YRange.End - YRange.Start;
                }

                return newVisible;
            }

            public event EventHandler Changed;
        }

        protected void ShowChart()
        {
            ClearLines();

           //ViewportAxesRangeRestriction restr = new ViewportAxesRangeRestriction();

           //restr.YRange = new DisplayRange(-1, 1);

            //Plotter.Viewport.Restrictions.Add(restr);

            List<int> xAxisSource = new List<int>();
            List<double> leftHandPinchDurations = Exam.PinchDurationsLeft;
            List<double> rightHandPinchDurations = Exam.PinchDurationsRight;
            LeftHandAverage = leftHandPinchDurations.Average();
            RightHandAverage = rightHandPinchDurations.Average();

            for (int i = 0; i < leftHandPinchDurations.Count || i < rightHandPinchDurations.Count; i++)
            {
                xAxisSource.Add(i);
            }

            // Pad shorter array
            var min = leftHandPinchDurations.Count < rightHandPinchDurations.Count ? leftHandPinchDurations : rightHandPinchDurations;
            var max = leftHandPinchDurations.Count <= rightHandPinchDurations.Count ? rightHandPinchDurations : leftHandPinchDurations;

            for (int i = min.Count; i < max.Count; i++)
            {
                min.Add(0);
            }

            var xEnumSrc = new EnumerableDataSource<int>(xAxisSource);
            var leftEnumSrc = new EnumerableDataSource<double>(leftHandPinchDurations);
            var rightEnumSrc = new EnumerableDataSource<double>(rightHandPinchDurations);

            //set the mappings
            xEnumSrc.SetXMapping(x => x);
            leftEnumSrc.SetYMapping(y => y);
            rightEnumSrc.SetYMapping(y => y);

            //combine into CompositeDataSource
            CompositeDataSource leftCompositeSource = new CompositeDataSource(xEnumSrc, leftEnumSrc);
            CompositeDataSource rightCompositeSource = new CompositeDataSource(xEnumSrc, rightEnumSrc);

            //draw the graph
            Plotter.AddLineGraph(leftCompositeSource, Brushes.Blue.Color, 3, "Left Hand - Pinch motion duration");
            Plotter.AddLineGraph(rightCompositeSource, Brushes.Green.Color, 3, "Right Hand - Pinch motion duration");
        }

        #endregion
    }
}
