using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UPDRS.Exams
{
    public abstract class ExamBase
    {
        public virtual UPDRS.Model.ExamType ExamType { get; set; }
        public virtual Sensor Sensor { get; set; }

        public virtual string Header { get; set; }
        public virtual string Description { get; set; }
        public virtual string DataFolder { get; set; }
        public virtual string DataFileName { get; set; }
        public virtual ImageSource InfographicLeft { get; set; }
        public virtual ImageSource InfographicRight { get; set; }

        public ExamBase()
        {
            DataFolder = Properties.Settings.Default.ExamDataFolder + "\\";
        }

        public virtual BitmapImage LoadImage(string imageName)
        {
            var img = new BitmapImage();
            img.BeginInit();
            img.UriSource = new Uri("pack://application:,,,/UPDRS;component/Images/" + imageName);
            img.EndInit();
            return img;
        }

        public abstract void SaveData();
        public abstract void ReadData();
        public abstract double CalculateGrade();
    }
}
