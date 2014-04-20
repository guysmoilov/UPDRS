using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Kinect;
using System.IO;

namespace UPDRS.Exams
{
    public abstract class KinectExam : ExamBase
    {
        public virtual ICollection<JointData> ExamData { get; set; }
        public virtual string ExamDataFileName { get; set; }

        public KinectExam() : base()
        {
            Sensor = Sensor.Kinect;
            this.ExamData = new HashSet<JointData>();
        }

        public void SaveData()
        {

            string subPath = System.AppDomain.CurrentDomain.BaseDirectory + "\\EXAMSDATA\\";
            bool isExists = System.IO.Directory.Exists(subPath);
            if (!isExists)
                System.IO.Directory.CreateDirectory(subPath);

            this.ExamDataFileName = subPath + System.Guid.NewGuid().ToString("D") + ".csv";

            StreamWriter coordinatesStream = new StreamWriter(this.ExamDataFileName);
            coordinatesStream.WriteLine("Time,Position.X,Position.Y,Position.Z");

            foreach (JointData joint in this.ExamData)
            {
                coordinatesStream.WriteLine(joint.ElapsedTime + "," + joint.X + "," + joint.Y + "," + joint.Z);
            }
            coordinatesStream.Close();

            // TODO: Save to EF
        }
    }

    // TODO: Turn this into real joint data
    public class JointData
    {
        public TimeSpan ElapsedTime { get; set; }
        public JointType JointType { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }
}
