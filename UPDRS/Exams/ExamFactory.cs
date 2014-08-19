using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPDRS.Kinect;
using UPDRS.Exams;
using UPDRS.Exams.ResultWindows;
using UPDRS.LeapMotion;

namespace UPDRS.Exams
{
    public class ExamFactory
    {
        public virtual List<ExamBase> GetAllExams()
        {
            var exams = new List<ExamBase>();

            foreach (var item in Enum.GetValues(typeof(Model.ExamType)))
            {
                exams.Add(this.GetExam((Model.ExamType)item));
            }

            return exams;
        }

        public virtual ExamBase GetExam(Model.ExamType type)
        {
            ExamBase exam;

            switch (type)
            {
                case Model.ExamType.LeapTremorAtActivity:
                    exam = new LeapTremorAtActivityExam();
                    break;
                case UPDRS.Model.ExamType.KinectSitStand:
                    exam = new KinectSitStandExam();
                    break;
                case UPDRS.Model.ExamType.LeapPinchFingers:
                    exam = new LeapPinchFingersExam();
                    break;
                case UPDRS.Model.ExamType.MouseClicks:
                    exam = new MouseClickExam();
                    break;
                default:
                    throw new ArgumentException("Unrecognized exam type: " + type);
            }

            return exam;
        }

        public virtual ExamUserControl GetExamControl(ExamBase exam)
        {
            switch (exam.Sensor)
            {
                case Sensor.None:
                    throw new NotImplementedException("No questionnaire user control defined yet");
                    break;
                case Sensor.Kinect:
                    return new KinectExamUserControl(exam as KinectExam, KinectService.Instance);
                    break;
                case Sensor.LeapMotion:
                    return new LeapExamUserControl(exam as LeapMotionExam, LeapMotionService.Instance);
                    break;
                case Sensor.Mouse:
                    return new MouseExamUserControl(exam as MouseClickExam);
                    break;
                default:
                    throw new ArgumentException("Unkown sensor type: " + exam.Sensor);
                    break;
            }
        }

        public virtual ExamResultsUserControl GetExamResultsControl(ExamBase exam)
        {
            switch (exam.ExamType)
            {
                case Model.ExamType.LeapTremorAtActivity:
                    return new LeapTremorAtActivityResults((LeapTremorAtActivityExam)exam);
                    break;
                case UPDRS.Model.ExamType.KinectSitStand:
                    return new KinectSitStandResults((KinectSitStandExam)exam);
                    break;
                case Model.ExamType.LeapPinchFingers:
                    return new LeapPinchFingersResults((LeapPinchFingersExam)exam);
                    break;
                case Model.ExamType.MouseClicks:
                    return new MouseClickResults((MouseClickExam)exam);
                    break;
                default:
                    throw new ArgumentException("Unkown sensor type: " + exam.Sensor);                    
                    break;
            }
        }
    }
}
