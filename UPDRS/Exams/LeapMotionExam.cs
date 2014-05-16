using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public abstract class LeapMotionExam : ExamBase
    {
        public LeapMotionExam() : base()
        {
            Sensor = Sensor.LeapMotion;

            DataFolder += Properties.Settings.Default.LeapExamDataFolder + "\\";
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
