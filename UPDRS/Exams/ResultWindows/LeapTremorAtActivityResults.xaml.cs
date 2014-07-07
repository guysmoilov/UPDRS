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
    public partial class LeapTremorAtActivityResults : ExamResultsUserControl
    {

        public LeapTremorAtActivityExam Exam { get; set; }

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

        public LeapTremorAtActivityResults(LeapTremorAtActivityExam exam)
        {
            Exam = exam;

            InitializeComponent();

            HoverButtons = new List<Button>() { CloseButton };
        }

        public override void Show()
        {
            //this.Grade = 2;
            Grade = Exam.CalculateGrade();
            var defaultFrameData = new LeapFrameData() { HandsData = new List<LeapHandData>() { new LeapHandData() { Pitch = 0 }, new LeapHandData() { Pitch = 0 } } };
            LeftHandAverage = Exam.ExamData.DefaultIfEmpty(defaultFrameData).Where(r => r.HandsData != null && r.HandsData.Count > 0).DefaultIfEmpty(defaultFrameData).Average(r => r.HandsData[0].Pitch);
            RightHandAverage = Exam.ExamData.DefaultIfEmpty(defaultFrameData).Where(r => r.HandsData != null && r.HandsData.Count > 1).DefaultIfEmpty(defaultFrameData).Average(r => r.HandsData[1].Pitch);

            ShowChart(Exam.ExamData);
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

        protected void ShowChart(ICollection<LeapFrameData> filteredExamData)
        {
            ClearLines();

           ViewportAxesRangeRestriction restr = new ViewportAxesRangeRestriction();

           restr.YRange = new DisplayRange(-1, 1);

            Plotter.Viewport.Restrictions.Add(restr);

            List<int> xAxisSource = new List<int>();
            List<double> leftHandPitch = new List<double>();
            List<double> rightHandPitch = new List<double>();

            int i = 0;

            foreach (LeapFrameData frameData in filteredExamData)
            {
                xAxisSource.Add(i);
                if (frameData.HandsData != null && frameData.HandsData.Count > 0)
                {
                    leftHandPitch.Add(frameData.HandsData[0].Pitch);
                    if (frameData.HandsData.Count > 1)
                    {
                        rightHandPitch.Add(frameData.HandsData[1].Pitch);  
                    }
                }
                i++;
            }

            var xEnumSrc = new EnumerableDataSource<int>(xAxisSource);
            var leftEnumSrc = new EnumerableDataSource<double>(leftHandPitch);
            var rightEnumSrc = new EnumerableDataSource<double>(rightHandPitch);

            //set the mappings
            xEnumSrc.SetXMapping(x => x);
            leftEnumSrc.SetYMapping(y => y);
            rightEnumSrc.SetYMapping(y => y);

            //combine into CompositeDataSource
            CompositeDataSource leftCompositeSource = new CompositeDataSource(xEnumSrc, leftEnumSrc);
            CompositeDataSource rightCompositeSource = new CompositeDataSource(xEnumSrc, rightEnumSrc);

            //draw the graph
            Plotter.AddLineGraph(leftCompositeSource, Color.FromArgb(255,80,192,217), 3, "Left Hand - Pitch");
            Plotter.AddLineGraph(rightCompositeSource, Color.FromArgb(255, 180, 229, 57), 3, "Right Hand - Pitch");
        }

        #endregion
    }
}
