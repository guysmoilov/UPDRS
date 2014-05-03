using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public class LeapPinchFingersExam : LeapMotionExam
    {
        public LeapPinchFingersExam()
        {
            ExamType = Model.ExamType.LeapPinchFingers;
            Header = "Pinch fingers";
            Description = "Hold your hands above the Leap Motion sensor, and repeatedly touch your index finger to your thumb.";
        }
        public override double CalculateGrade() 
        {
            throw new NotImplementedException();
        }

        public override void SaveData()
        {
            throw new NotImplementedException();
        }

        public override void ReadData()
        {
            throw new NotImplementedException();
        }
    }
}
