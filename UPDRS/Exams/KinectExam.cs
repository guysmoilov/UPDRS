using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Kinect;
using System.IO;
using System.Windows.Media;

namespace UPDRS.Exams
{
    public abstract class KinectExam : ExamBase
    {
        public virtual ICollection<JointData> ExamData { get; set; }
        public virtual ICollection<JointType> JointFilter { get; set; }
        public virtual ImageSource InfographicLeft { get; set; }
        public virtual ImageSource InfographicRight { get; set; }

        public KinectExam() : base()
        {
            Sensor = Sensor.Kinect;
            this.ExamData = new HashSet<JointData>();

            DataFolder += Properties.Settings.Default.KinectExamDataFolder + "\\";
        }

        /// <summary>
        /// Saves every joint in the given skeleton to ExamData, if the joint is included in the Exam's JointFilter
        /// </summary>
        /// <param name="skeleton"></param>
        /// <param name="elapsedTime"></param>
        public virtual void RecordData(Skeleton skeleton, TimeSpan elapsedTime)
        {
            foreach (Joint joint in skeleton.Joints)
	        {
		        if (JointFilter.Contains(joint.JointType))
                {
                    ExamData.Add(new JointData() { ElapsedTime = elapsedTime, JointType = joint.JointType, X = joint.Position.X, Y = joint.Position.Y, Z = joint.Position.Z });
                } 
	        }
        }

        override public void SaveData()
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
            coordinatesStream.WriteLine("Time,JointType,Position.X,Position.Y,Position.Z");

            foreach (JointData joint in this.ExamData)
            {
                coordinatesStream.WriteLine(joint.ToString());
            }
            coordinatesStream.Close();
        }

        override public void ReadData()
        {
            var data = new List<JointData>();
            char[] delimiterChars = { ',' };

            StreamReader coordinatesStream = new StreamReader(DataFolder + DataFileName);
            string readString = coordinatesStream.ReadLine();

            readString = coordinatesStream.ReadLine();

            long i = 0;
            while (readString != null)
            {
                string[] words = readString.Split(delimiterChars);
                JointData joint = new JointData
                {
                    ElapsedTime = TimeSpan.Parse(words[0]),
                    JointType = (JointType)Enum.Parse(typeof(JointType), words[1]),
                    X = Convert.ToDouble(words[2]),
                    Y = Convert.ToDouble(words[3]),
                    Z = Convert.ToDouble(words[4])
                };
                ExamData.Add(joint);
                i++;
                readString = coordinatesStream.ReadLine();
            }
            coordinatesStream.Close();
        }
    }

    public class JointData
    {
        public TimeSpan ElapsedTime { get; set; }
        public JointType JointType { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public override string ToString()
        {
            return (this.ElapsedTime.ToString() + "," + this.JointType + "," + this.X + "," + this.Y + "," + this.Z);
        }
    }
}
