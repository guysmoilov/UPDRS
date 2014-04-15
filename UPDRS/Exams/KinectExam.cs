using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public abstract class KinectExam : ExamBase
    {
        public KinectExam() : base()
        {
            Sensor = Sensor.Kinect;
        }
    }
}
