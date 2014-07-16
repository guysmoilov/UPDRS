using Microsoft.Kinect;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace UPDRS.Exams
{
    class KinectWalkingExam : KinectExam
    {
         public IList<double> ExpectedY { get; set; }
        public double Threshold { get; set; }

        public KinectWalkingExam()
            : base()
        {
            ExamType = Model.ExamType.KinectWalking;
            Header = "Walking";
            Description = "Stand in front of the sensor then walk a few steps towards Kinect and come back to the place you came from.";
            
            // Load infographics
            //InfographicLeft = LoadImage("SitStandLeft.png");
            //InfographicRight = LoadImage("SitStandRight.png");
            

            JointFilter = new HashSet<JointType>() { JointType.ShoulderCenter };

            DataFolder += "WalkingExam\\";
        }
        public override double CalculateGrade() {
            return 0;
        }
    }
}
