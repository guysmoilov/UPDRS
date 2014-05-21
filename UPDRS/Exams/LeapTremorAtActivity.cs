using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public class LeapTremorAtActivityExam : LeapMotionExam
    {
        public LeapTremorAtActivityExam()
        {
            ExamType = Model.ExamType.LeapTremorAtActivity;
            Header = "Hand tremor at activity";
            Description = "Place your hands in the air above the Leap Motion Sensor and try not to move them for the duration of the test.";
            DataFolder += "TremorAtActivityExam\\";

            // TODO: Load images

        }

        public override double CalculateGrade()
        {
            throw new NotImplementedException();
        }
    }
}
