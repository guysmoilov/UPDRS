using Microsoft.Kinect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public class KinectSitStandExam : KinectExam
    {
        public KinectSitStandExam() : base()
        {
            ExamType = Model.ExamType.KinectSitStand;
            Header = "Stand up from seat";
            Description = "From a seated position on a chair, stand up then sit back down X times.";

            JointFilter = new HashSet<JointType>() { JointType.ElbowLeft, JointType.ElbowRight };

            DataFolder += "SitStandExam\\";
        }

        public override double CalculateGrade()
        {
            // set filtered data
            JointType filter = (JointType)Enum.Parse(typeof(JointType), "ElbowRight");
            var data = ExamData.Where(t => t.JointType.Equals(filter)).ToList();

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

            var expectedY = new List<double>();

            foreach (JointData d in data)
            {
                // normalize to remove negative values
                d.Y = d.Y - rangeFull.minRange;
                // set expected Y to threshold
                expectedY.Add(rangeFull.threshold);
                i++;
            }


            throw new NotImplementedException();
        }

        private double DoMsath(double threshold, ICollection<JointData> examFilteredData, IList<double> expectedY)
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
                            expectedY[i] =
                                (max - element.Y) * Math.Sin(Math.PI * (i - start) / (stop - start)) + element.Y;
                            distance = distance + Math.Abs(expectedY[i] - element.Y);
                        }
                    }
                }
                i++;
            }
            return distance; 
        }
    }
}
