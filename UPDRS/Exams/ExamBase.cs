using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public ExamBase()
        {
            DataFolder = Properties.Settings.Default.ExamDataFolder + "\\";
        }

        public abstract void SaveData();
        public abstract void ReadData();
        public abstract double CalculateGrade();
    }
}
