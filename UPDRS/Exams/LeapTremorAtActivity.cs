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
            DataFolder += "TremorAtActivityExam\\";
        }

        public override double CalculateGrade()
        {
            throw new NotImplementedException();
        }
    }
}
