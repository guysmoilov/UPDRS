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
    }
}
