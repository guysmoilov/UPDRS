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
using UPDRS.Model;
using UPDRS.DAL;
using System.Data.Entity;
using Microsoft.Research.DynamicDataDisplay.DataSources;
using Microsoft.Research.DynamicDataDisplay;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for HistoryGraphUserControl.xaml
    /// </summary>
    public partial class HistoryGraphUserControl : MyUserControl
    {
        public IEnumerable<Button> HoverButtons;
        public IEnumerable<ExamSet> ExamSets { get; set; }
        public ILookup<DateTime, Exam> Exams { get; set; }
        public Dictionary<DateTime, double> Averages { get; set; }

        public HistoryGraphUserControl(DateTime fromDate, DateTime toDate, IEnumerable<ExamType> examTypes, User user)
        {
            using(var context = new UpdrsContext())
            {
                context.ExamSets.Load();
                context.Exams.Load();

                ExamSets = context.ExamSets.Local.Where(s => s.UserID == user.ID && s.ExamTime >= fromDate && s.ExamTime <= toDate).OrderBy(s => s.ExamTime);
                Exams = context.Exams.Local.Where(e => examTypes.Contains(e.ExamType) && ExamSets.Contains(e.ExamSet)).ToLookup(e => e.ExamSet.ExamTime.Date);
            }

            InitializeComponent();

            ShowGraph();

            HoverButtons = new List<Button>()
            {
                BackButton
            };
        }

        public void ShowGraph()
        {
            // Calculate averages of grades in each date
            Averages = new Dictionary<DateTime, double>();
            foreach (var item in Exams)
            {
                Averages.Add(item.Key, item.Average(e => e.Grade));
            }
            EnumerableDataSource<DateTime> dateAxis = new EnumerableDataSource<DateTime>(Averages.Keys);
            EnumerableDataSource<double> yAxis = new EnumerableDataSource<double>(from kv in Averages select kv.Value);

            DateTime minDate = Averages.Keys.Min();
            dateAxis.SetXMapping(x => (x - minDate).Days);
            yAxis.SetYMapping(y => y);

            CompositeDataSource avgGraph = new CompositeDataSource(dateAxis, yAxis);

            HistoryGraph.AddLineGraph(avgGraph, Brushes.Blue.Color, 3, "Average grade");
        }

        public event Action Back;

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            CallAction(Back);
        }
    }
}
