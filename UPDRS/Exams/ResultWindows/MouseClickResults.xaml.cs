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
    public partial class MouseClickResults : ExamResultsUserControl
    {

        public MouseClickExam Exam { get; set; }

        public MouseClickResults(MouseClickExam exam)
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
        }

        #endregion
    }
}
