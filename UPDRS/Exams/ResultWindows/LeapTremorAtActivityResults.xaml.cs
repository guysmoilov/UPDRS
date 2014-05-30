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
            double moveAverage = Exam.ExamData.Average(r => r.HandsData[0].Pitch);    

            ShowChart(Exam.ExamData, moveAverage, -0.2);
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

        protected void ShowChart(ICollection<LeapFrameData> filteredExamData, double Optimal, double LowerThreshold)
        {
            ClearLines();

           ViewportAxesRangeRestriction restr = new ViewportAxesRangeRestriction();

           restr.YRange = new DisplayRange(-1, 1);

            Plotter.Viewport.Restrictions.Add(restr);

            List<int> xAxisSource = new List<int>();
            List<double> yAxisSource = new List<double>();
            List<double> yAxisUpperThreshold = new List<double>();
            List<double> yAxisLowerThreshold = new List<double>();

            int i = 0;

            foreach (LeapFrameData frameData in filteredExamData)
            {
                xAxisSource.Add(i);
                yAxisSource.Add(frameData.HandsData[0].Pitch);
                yAxisUpperThreshold.Add(Optimal);
                yAxisLowerThreshold.Add(frameData.HandsData[1].Pitch);
                i++;
            }

            var xEnumSrc = new EnumerableDataSource<int>(xAxisSource);
            var yEnumSrc = new EnumerableDataSource<double>(yAxisSource);
            var yEnumUpperThreshold = new EnumerableDataSource<double>(yAxisUpperThreshold);
            var yEnumLowerThreshold = new EnumerableDataSource<double>(yAxisLowerThreshold);

            //set the mappings

            xEnumSrc.SetXMapping(x => x);
            yEnumSrc.SetYMapping(y => y);
            yEnumUpperThreshold.SetYMapping(y => y);
            yEnumLowerThreshold.SetYMapping(y => y);

            //combine into CompositeDataSource
            CompositeDataSource compositeSource = new CompositeDataSource(xEnumSrc, yEnumSrc);
            CompositeDataSource compositeUpperThreshold = new CompositeDataSource(xEnumSrc, yEnumUpperThreshold);
            CompositeDataSource compositeLowerThreshold = new CompositeDataSource(xEnumSrc, yEnumLowerThreshold);

            //draw the graph
            Plotter.AddLineGraph(compositeSource, Brushes.Blue.Color, 3, "Left Hand - Pitch");
            Plotter.AddLineGraph(compositeUpperThreshold, Brushes.Red.Color, 3, "Optimal");
            Plotter.AddLineGraph(compositeLowerThreshold, Brushes.Green.Color, 3, "Right Hand - Pitch");

        }

        #endregion
    }
}
