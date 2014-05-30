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
                        Pitch = hand.Direction.Pitch,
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
            coordinatesStream.WriteLine("Time,Type,HandIndex,FingerIndex,Position_x,Position_y,Position_z,Direction_x,Direction_y,Direction_z,Velocity_x,Velocity_y,Velocity_z,PalmNormal_x,PalmNormal_y,PalmNormal_z,Yaw,Pitch,Roll,SphereCenter_x,SphereCenter_y,SphereCenter_z,SphereRadius,Length,TimeVisible");

            foreach (LeapFrameData datum in ExamData)
            {
                coordinatesStream.Write(datum.ToString());
            }
            coordinatesStream.Close();
        }
        public Vector StringToVector(string x, string y, string z)
        {
            Vector vec = new Vector();
            vec.x = System.Convert.ToSingle(x);
            vec.y = System.Convert.ToSingle(y);
            vec.z = System.Convert.ToSingle(z);
            return vec;
        }
        public override void ReadData()
        {
            char[] delimiterChars = { ',' };

            StreamReader coordinatesStream = new StreamReader(DataFolder + DataFileName);
            string readString = coordinatesStream.ReadLine();

            readString = coordinatesStream.ReadLine();

            LeapFrameData ReadframeData = new LeapFrameData();
            LeapHandData handData = new LeapHandData();
            LeapFingerData fingerData = new LeapFingerData();

            while (readString != null)
            {
                string[] words = readString.Split(delimiterChars);
                
                switch (words[1])
                {
                    case @"Frame":
                        if (ReadframeData != null)
                            ExamData.Add(ReadframeData);
                        
                        ReadframeData = new LeapFrameData();
                        ReadframeData.HandsData = new List<LeapHandData>();
                        ReadframeData.ElapsedTime = TimeSpan.Parse(words[0]);
                        break;
                    case @"Hand":
                        handData = new LeapHandData();
                        handData.Direction = StringToVector(words[7],words[8],words[8]);
                        handData.PalmNormal = StringToVector(words[13],words[14],words[15]);
                        handData.PalmVelocity = StringToVector(words[10],words[11],words[12]);
                        handData.PalmPosition = StringToVector(words[4],words[5],words[6]);
                        handData.Yaw = System.Convert.ToSingle(words[16]);
                        handData.Pitch = System.Convert.ToSingle(words[17]);
                        handData.Roll = System.Convert.ToSingle(words[18]);
                        handData.SphereCenter = StringToVector(words[19],words[20],words[21]);
                        handData.SphereRadius = System.Convert.ToSingle(words[22]);
                        handData.FingersData = new List<LeapFingerData>();
                        ReadframeData.HandsData.Add(handData);
                        break;
                    case @"Finger":
                        fingerData = new LeapFingerData();
                        fingerData.Direction = StringToVector(words[7],words[8],words[8]);
                        fingerData.Length = System.Convert.ToSingle(words[23]);
                        fingerData.TipPosition = StringToVector(words[4],words[5],words[6]);
                        fingerData.TipVelocity = StringToVector(words[10],words[11],words[12]);
                        fingerData.TimeVisible = System.Convert.ToSingle(words[24]);
                        handData.FingersData.Add(fingerData);
                        break;
                    default:
                        break;
                }
                readString = coordinatesStream.ReadLine();
            }

            if (ReadframeData != null)
                ExamData.Add(ReadframeData);

            coordinatesStream.Close();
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
            string str = time + "," + "Hand" + "," + index + ",," + PalmPosition.x + "," + PalmPosition.y + "," + PalmPosition.z + "," + Direction.x +"," + Direction.y +"," + Direction.z + "," + PalmVelocity.x + "," + PalmVelocity.y + "," + PalmVelocity.z + "," + PalmNormal.x + "," + PalmNormal.y + "," + PalmNormal.z + "," + Yaw + "," + Pitch +"," + Roll + "," + SphereCenter.x + "," + SphereCenter.y + ","  + SphereCenter.z +"," +SphereRadius + ",,,\n"; // TODO: Fill in all the fields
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
            return time + ",Finger," + handIndex + "," + fingerIndex + "," + TipPosition.x + "," + TipPosition.y + "," + TipPosition.z +"," + Direction.x +"," + Direction.y +"," + Direction.z + "," + TipVelocity.x + "," + TipVelocity.y + "," + TipVelocity.z +",,,,,,,,,,," + Length +"," +TimeVisible+  ",\n"; // TODO: FIll in the other fields
        }
    }
}
