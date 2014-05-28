using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams.ResultWindows
{
    public abstract class ExamResultsUserControl : MyUserControl
    {
        public virtual event Action CalculationFinished;
        public virtual event Action Close;

        protected double grade;
        public virtual double Grade
        {
            get { return grade; }
            set
            {
                grade = value;
                NotifyPropertyChanged();
            }
        }

        public abstract void Show();
    }
}
