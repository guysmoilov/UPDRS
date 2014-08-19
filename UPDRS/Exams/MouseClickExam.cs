using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public class MouseClickExam : ExamBase
    {
        public double AverageClickDuration { get; set; }
        public List<double> ClickDurations { get; set; }
        public List<TimeSpan> ExamData { get; set; }

        public MouseClickExam ()
	    {
            ExamType = Model.ExamType.MouseClicks;
            ExamData = new List<TimeSpan>();
            Header = "Mouse Clicks";
            Description = "Using you mouse click on the screen area during whole exam.";
            DataFolder += "MouseClicksExam\\";
            Sensor = Sensor.Mouse;
	    }

        public void RecordData(TimeSpan clickTime)
        {
            ExamData.Add(clickTime);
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

            StreamWriter fileStream = new StreamWriter(examDataFilePath);

            // CSV header line
            fileStream.WriteLine("Time");

            foreach (var click in ExamData)
            {
                fileStream.WriteLine(click.ToString());
            }
            fileStream.Close();
        }

        public override void ReadData()
        {
            char[] delimiterChars = { ',' };

            StreamReader fileStream = new StreamReader(DataFolder + DataFileName);
            string readString = fileStream.ReadLine();

            readString = fileStream.ReadLine();

            long i = 0;
            while (readString != null)
            {
                string[] words = readString.Split(delimiterChars);
                var clickTime = TimeSpan.Parse(words[0]);
                ExamData.Add(clickTime);
                i++;
                readString = fileStream.ReadLine();
            }
            fileStream.Close();
        }

        public override double CalculateGrade()
        {
            ClickDurations = new List<double>();

            for (int i = 1; i < ExamData.Count; i++)
            {
                ClickDurations.Add((ExamData[i] - ExamData[i - 1]).TotalMilliseconds);
            }

            AverageClickDuration = ClickDurations.Average();

            double grade = 0;

            ClickDurations.ForEach(dur => grade += Math.Abs(dur - AverageClickDuration));

            return grade;
        }
    }
}
