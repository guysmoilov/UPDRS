using System.IO;
using System.Collections.Generic;

namespace UPDRS.Model
{
    public class Exam
    {
        public int ID { get; set; }
        public string ExamDataFileName { get; set; }
        public virtual ICollection<JointData> ExamData { get; set; }
        public ExamType ExamType { get; set; }

        public Exam()
        {
            this.ExamData = new HashSet<JointData>();
        }

        #region Navigation

        public int ExamSetID { get; set; }
        public virtual ExamSet ExamSet { get; set; }

        #endregion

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
        }
    }
}
