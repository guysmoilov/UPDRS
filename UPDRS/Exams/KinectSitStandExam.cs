using Microsoft.Kinect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace UPDRS.Exams
{
    public class KinectSitStandExam : KinectExam
    {
        public IList<double> ExpectedY { get; set; }
        public double Threshold { get; set; }

        public KinectSitStandExam() : base()
        {
            ExamType = Model.ExamType.KinectSitStand;
            Header = "Stand up from seat";
            Description = "From a seated position on a chair, stand up then sit back down X times.";
            
            // Load infographics
            BitmapImage left = new BitmapImage();
            left.BeginInit();
            left.UriSource = new Uri("pack://application:,,,/UPDRS;component/Images/SitStandLeft.png");
            left.EndInit();
            InfographicLeft = left;
            BitmapImage right = new BitmapImage();
            right.BeginInit();
            right.UriSource = new Uri("pack://application:,,,/UPDRS;component/Images/SitStandRight.png");
            right.EndInit();
            InfographicRight = right;

            JointFilter = new HashSet<JointType>() { JointType.ShoulderCenter };

            DataFolder += "SitStandExam\\";
        }

        public override double CalculateGrade()
        {
            if (ExamData.Count == 0) return 0;
            
            // set filtered data
            var data = ExamData.Where(d => JointFilter.Contains(d.JointType)).ToList();

            // get min, max and set a treshold accordingly 
            var coordinates = from t in data select t.Y;

            var rangeFull = new
            {
                minRange = coordinates.Min(),
                maxRange = coordinates.Max(),
                // set treshold to 1/3
                threshold = (Math.Abs(coordinates.Max()) + Math.Abs(coordinates.Min())) / 3
            };

            var i = 0;

            // This will be used by the result view
            ExpectedY = new List<double>();

            foreach (JointData d in data)
            {
                // normalize to remove negative values
                d.Y = d.Y - rangeFull.minRange;
                // set expected Y to threshold
                ExpectedY.Add(rangeFull.threshold);
                i++;
            }

            // This will be used by the result view
            Threshold = rangeFull.threshold;

            return DoMath(rangeFull.threshold, data, ExpectedY);
        }

        private double DoMath(double threshold, ICollection<JointData> examFilteredData, IList<double> expectedY)
        {
            bool flag = false;
            int count = 0;
            List<JointData> oneCycle = new List<JointData>();
            int start = 0;
            int stop = 0;
            double max = 0;
            double distance = 0;
            int i = 0;

            foreach (JointData d in examFilteredData)
            {
                if (d.Y > threshold)
                {
                    oneCycle.Add(d);
                    if (!flag)
                        start = i;
                    flag = true;
                }
                else
                {
                    if (flag)
                    {
                        count++;
                        stop = i;
                        max = (from t in oneCycle select t.Y).Max();
                        oneCycle.Clear();
                        flag = false;
                        for (int j = start; j < stop; j++)
                        {
                            var element = examFilteredData.ElementAt(j);
                            expectedY[j] =
                                (max - threshold) * Math.Sin(Math.PI * (j - start) / (stop - start)) + threshold;
                            distance = distance + Math.Abs(expectedY[j] - element.Y);
                        }
                    }
                }
                i++;
            }
            return distance; 
        }
    }
}
