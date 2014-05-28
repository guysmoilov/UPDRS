
namespace UPDRS.Model
{
    public class Exam
    {
        public int ID { get; set; }
        public string ExamDataFileName { get; set; }
        public ExamType ExamType { get; set; }
        public double Grade { get; set; }

        #region Navigation

        public int ExamSetID { get; set; }
        public virtual ExamSet ExamSet { get; set; }

        #endregion
    }
}
