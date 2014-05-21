using Leap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public abstract class LeapMotionExam : ExamBase
    {
        public virtual bool RecordFingers { get; set; }
        public virtual bool RecordHands { get; set; }
        public virtual ICollection<LeapFrameData> ExamData { get; set; }

        public LeapMotionExam() : base()
        {
            Sensor = Sensor.LeapMotion;

            DataFolder += Properties.Settings.Default.LeapExamDataFolder + "\\";
        }

        public void RecordData(Frame frame, TimeSpan elapsedTime)
        {
            //TODO: implement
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

    public class LeapFrameData
    {
        public ICollection<LeapHandData> HandsData { get; set; }

        public TimeSpan ElapsedTime { get; set; }
    }

    public class LeapHandData
    {
        public ICollection<LeapFingerData> FingersData { get; set; }

        public Vector PalmPosition { get; set; }
        public Vector Direction { get; set; }
        public Vector PalmVelocity { get; set; }
        public Vector PalmNormal { get; set; }
        public float Yaw { get; set; }
        public float Pitch { get; set; }
        public float Roll { get; set; }
        public Vector SphereCenter { get; set; }
        public float SphereRadius { get; set; }
    }

    public class LeapFingerData
    {
        public Vector TipPosition { get; set; }
        public Vector Direction { get; set; }
        public float Length { get; set; }
        public Vector TipVelocity { get; set; }
        public float TimeVisible { get; set; }
    }
}
