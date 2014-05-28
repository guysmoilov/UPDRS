using Leap;
using System;
using System.Collections.Generic;
using System.IO;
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
            ExamData = new List<LeapFrameData>();

            DataFolder += Properties.Settings.Default.LeapExamDataFolder + "\\";
        }

        public void RecordData(Frame frame, TimeSpan elapsedTime)
        {
            var frameData = new LeapFrameData() { ElapsedTime = elapsedTime };
            frameData.HandsData = new List<LeapHandData>();

            if (RecordHands)
            {
                for (int i = 0; i < frame.Hands.Count; i++)
                {
                    var hand = frame.Hands[i];
                    var handData = new LeapHandData()
                    {
                        Direction = hand.Direction,
                        PalmNormal = hand.PalmNormal,
                        PalmVelocity = hand.PalmVelocity,
                        PalmPosition = hand.PalmPosition,
                        Yaw = hand.Direction.Yaw,
                        Pitch = hand.Direction.Roll,
                        Roll = hand.PalmNormal.Roll,
                        SphereCenter = hand.SphereCenter,
                        SphereRadius = hand.SphereRadius,
                    };
                    handData.FingersData = new List<LeapFingerData>();

                    if (RecordFingers)
                    {
                        for (int j = 0; j < hand.Fingers.Count; j++)
                        {
                            var finger = hand.Fingers[j];

                            var fingerData = new LeapFingerData()
                            {
                                Direction = finger.Direction,
                                Length = finger.Length,
                                TipPosition = finger.TipPosition,
                                TipVelocity = finger.TipVelocity,
                                TimeVisible = finger.TimeVisible,
                            };

                            handData.FingersData.Add(fingerData);
                        }
                    }

                    frameData.HandsData.Add(handData);
                }
            }

            ExamData.Add(frameData);
        }

        public override void SaveData()
        {
            string subPath = System.AppDomain.CurrentDomain.BaseDirectory + DataFolder;

            // Create folder if it doesn't exist yet
            bool isExists = System.IO.Directory.Exists(subPath);
            if (!isExists)
                System.IO.Directory.CreateDirectory(subPath);

            // Create file with unique name
            DataFileName = DateTime.Now.ToString("dd_MM_yyyy_hh_mm_") + System.Guid.NewGuid().ToString("D") + ".csv";

            // Save relative path to exam data file
            var examDataFilePath = DataFolder + DataFileName;

            StreamWriter coordinatesStream = new StreamWriter(examDataFilePath);

            // CSV header line
            coordinatesStream.WriteLine("Time,Type,HandIndex,FingerIndex,Position_x,Position_y,Position_z,Direction_x,Direction_y,Direction_z,Velocity_x,Velocity_y,Velocity_z,PalmNormal_x,PalmNormal_y,PalmNormal_z,Yaw,Pitch,Roll,SphereCenter_x,SphereCenter_y,SphereCenter_z,SphereRadius,Length,TipVisible");

            foreach (LeapFrameData datum in ExamData)
            {
                coordinatesStream.Write(datum.ToString());
            }
            coordinatesStream.Close();
        }


        public override void ReadData()
        {
            // TODO: Implement
            throw new NotImplementedException();
        }
    }

    public class LeapFrameData
    {
        public IList<LeapHandData> HandsData { get; set; }

        public TimeSpan ElapsedTime { get; set; }

        public override string ToString()
        {
            string str = this.ElapsedTime.ToString() + ",Frame," + new String(',', 22) + "\n";

            for (int i = 0; i < HandsData.Count; i++)
            {
                str += HandsData[i].ToString(ElapsedTime.ToString(), i.ToString());
            }
            
            return str;
        }
    }

    public class LeapHandData
    {
        public IList<LeapFingerData> FingersData { get; set; }

        public Vector PalmPosition { get; set; }
        public Vector Direction { get; set; }
        public Vector PalmVelocity { get; set; }
        public Vector PalmNormal { get; set; }
        public float Yaw { get; set; }
        public float Pitch { get; set; }
        public float Roll { get; set; }
        public Vector SphereCenter { get; set; }
        public float SphereRadius { get; set; }

        public string ToString(string time, string index)
        {
            string str = time + "," + "Hand" + "," + index + "," + "\n"; // TODO: Fill in all the fields
            for (int i = 0; i < FingersData.Count; i++)
            {
                str += FingersData[i].ToString(time, index, i.ToString());
            }

            return str;
        }
    }

    public class LeapFingerData
    {
        public Vector TipPosition { get; set; }
        public Vector Direction { get; set; }
        public float Length { get; set; }
        public Vector TipVelocity { get; set; }
        public float TimeVisible { get; set; }

        public string ToString(string time, string handIndex, string fingerIndex)
        {
            return time + ",Finger," + handIndex + "," + fingerIndex + "," + "\n"; // TODO: FIll in the other fields
        }
    }
}
