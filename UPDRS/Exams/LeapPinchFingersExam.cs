using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.Exams
{
    public class LeapPinchFingersExam : LeapMotionExam
    {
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
            var leftPinchTimes = new List<TimeSpan>();
            var rightPinchTimes = new List<TimeSpan>();
            bool isLeftPinched = false;
            bool isRightPinched = false;
            double leftHandGrade = 0;
            double rightHandGrade = 0;

            for (int i = 1; i < ExamData.Count; i++)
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
                            leftPinchTimes.Add(data.ElapsedTime);
                        }
                    }
                    else
                    {
                        if (leftHand.FingersData != null && leftHand.FingersData.Count > 2)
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
                            if (rightHand.FingersData != null && rightHand.FingersData.Count < 2)
                            {
                                isRightPinched = true;
                                rightPinchTimes.Add(data.ElapsedTime); 
                            }
                        }
                        else
                        {
                            if (rightHand.FingersData != null && rightHand.FingersData.Count > 2)
                            {
                                isRightPinched = false;
                            }
                        }
                    }
                }
            }

            // Turn pinch times to pinch motion duration
            leftHandGrade = CalculatePinchTimes(leftPinchTimes);
            rightHandGrade = CalculatePinchTimes(rightPinchTimes);

            return leftHandGrade + rightHandGrade;
        }

        private double CalculatePinchTimes(List<TimeSpan> pinchTimes)
        {
            for (int i = 1; i < pinchTimes.Count; i++)
            {
                pinchTimes[i] -= pinchTimes[i - 1];
            }

            double avg = pinchTimes.Average(t => t.TotalMilliseconds);

            double grade = 0;
            pinchTimes.ForEach(t => grade += Math.Abs(t.TotalMilliseconds - avg));

            return grade;
        }
    }
}
    