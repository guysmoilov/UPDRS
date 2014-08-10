using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public class LeapPinchFingersExam : LeapMotionExam
    {
        public double AveragePinchTimeLeft { get; set; }
        public double AveragePinchTimeRight { get; set; }
        public List<TimeSpan> PinchTimesLeft { get; set; }
        public List<TimeSpan> PinchTimesRight { get; set; }
        public List<double> PinchDurationsLeft { get; set; }
        public List<double> PinchDurationsRight { get; set; }


        public LeapPinchFingersExam()
        {
            ExamType = Model.ExamType.LeapPinchFingers;
            Header = "Pinch fingers";
            Description = "Place your hands in the air above the Leap Motion Sensor and repeatedly pinch your index finger and thumb together.";
            DataFolder += "PinchFingersExam\\";

            //InfographicLeft = LoadImage("leap_tremor_left.png");
            //InfographicRight = LoadImage("leap_tremor_right.png");

            RecordHands = true;
            RecordFingers = true;
        }

        public override double CalculateGrade()
        {
            PinchTimesLeft = new List<TimeSpan>();
            PinchTimesRight = new List<TimeSpan>();
            bool isLeftPinched = false;
            bool isRightPinched = false;
            double leftHandGrade = 0;
            double rightHandGrade = 0;

            for (int i = 0; i < ExamData.Count; i++)
            {
                var data = ExamData.ElementAt(i);
                // Check left hand
                if (data.HandsData != null && data.HandsData.Count > 0)
                {
                    var leftHand = data.HandsData[0];
                    if (!isLeftPinched)
                    {
                        if (leftHand.FingersData == null || leftHand.FingersData.Count < 2)
                        {
                            isLeftPinched = true;
                            PinchTimesLeft.Add(data.ElapsedTime);
                        }
                    }
                    else
                    {
                        if (leftHand.FingersData != null && leftHand.FingersData.Count >= 2)
                        {
                            isLeftPinched = false;
                        }
                    }

                    // Check right hand
                    if (data.HandsData.Count > 1)
                    {
                        var rightHand = data.HandsData[1];
                        if (!isRightPinched)
                        {
                            if (rightHand.FingersData == null || rightHand.FingersData.Count < 2)
                            {
                                isRightPinched = true;
                                PinchTimesRight.Add(data.ElapsedTime); 
                            }
                        }
                        else
                        {
                            if (rightHand.FingersData != null && rightHand.FingersData.Count >= 2)
                            {
                                isRightPinched = false;
                            }
                        }
                    }
                }
            }

            // Turn pinch times to pinch motion duration
            PinchDurationsLeft = CalculatePinchDurations(PinchTimesLeft);
            PinchDurationsRight = CalculatePinchDurations(PinchTimesRight);
            leftHandGrade = CalculateHandGrade(PinchDurationsLeft);
            rightHandGrade = CalculateHandGrade(PinchDurationsRight);

            return leftHandGrade + rightHandGrade;
        }

        private List<double> CalculatePinchDurations(List<TimeSpan> pinchTimes)
        {
            var durations = new List<double>();
            durations.Add(pinchTimes[0].TotalMilliseconds);
            for (int i = 1; i < pinchTimes.Count; i++)
            {
                durations.Add((pinchTimes[i] - pinchTimes[i - 1]).TotalMilliseconds);
            }

            return durations;
        }

        private double CalculateHandGrade(List<double> pinchDurations)
        {
            double avg = pinchDurations.Average();

            double grade = 0;
            pinchDurations.ForEach(t => grade += Math.Abs(t - avg));

            return grade;
        }
    }
}
    