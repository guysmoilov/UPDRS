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

            InfographicLeft = LoadImage("leap_tremor_left.png");
            InfographicRight = LoadImage("leap_tremor_right.png");

            RecordHands = true;
            RecordFingers = true;
        }

        public override double CalculateGrade()
        {
            // TODO: Implement
            //throw new NotImplementedException();
            // set filtered data
            //ICollection<LeapFrameData> data = ExamData.Where(d => ExamData.Contains(d.JointType)).ToList();
            double PitchSumLeft = 0;
            double PitchSumRight = 0;
            for ( int i = 2; i < ExamData.Count();i++ )
            {
                if (ExamData.ElementAt(i).HandsData != null && ExamData.ElementAt(i - 1).HandsData != null &&
                    ExamData.ElementAt(i).HandsData.Count > 0 && ExamData.ElementAt(i - 1).HandsData.Count > 0)
                {
                    PitchSumLeft += Math.Abs(ExamData.ElementAt(i).HandsData[0].Pitch - ExamData.ElementAt(i - 1).HandsData[0].Pitch);
                    if (ExamData.ElementAt(i).HandsData.Count > 1 && ExamData.ElementAt(i - 1).HandsData.Count > 1)
                    {
                        PitchSumRight += Math.Abs(ExamData.ElementAt(i).HandsData[1].Pitch - ExamData.ElementAt(i - 1).HandsData[1].Pitch);  
                    }
                }
            }
            return PitchSumLeft + PitchSumRight;
        }
    }
}
    