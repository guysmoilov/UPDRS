using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UPDRS.Exams
{
    public class ExamUserControl : MyUserControl
    {
        public virtual event Action ExamFinished;

        public void PreviewFinished(UIElement PreviewControl, UIElement ExamControl)
        {
            PreviewControl.Visibility = System.Windows.Visibility.Hidden;
            ExamControl.Visibility = System.Windows.Visibility.Visible;
        }
    }
}
