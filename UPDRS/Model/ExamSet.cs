using System;
using System.Collections.Generic;

namespace UPDRS.Model
{
    public class ExamSet
    {
        public int ID { get; set; }
        public DateTime ExamTime { get; set; }

        #region Navigation

        public int UserID { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<Exam> Exams { get; set; }

        public ExamSet()
        {
            this.Exams = new HashSet<Exam>();
        }

        #endregion
    }
}
