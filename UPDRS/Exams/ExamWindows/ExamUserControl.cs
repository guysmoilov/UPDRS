using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public class ExamUserControl : MyUserControl
    {
        public virtual event Action ExamFinished;
    }
}
