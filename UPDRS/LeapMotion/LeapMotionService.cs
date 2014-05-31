using Leap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPDRS.LeapMotion
{
    public class LeapMotionService : Listener
    {
        #region Consts

        public const double LEAP_TOP_MOST = 600;
        public const double LEAP_BOTTOM_MOST = 0;
        public const double LEAP_LEFT_MOST = -450;
        public const double LEAP_RIGHT_MOST = 450;

        #endregion

        #region Singleton

        protected static LeapMotionService _instance;
        public static LeapMotionService Instance 
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new LeapMotionService();
                }

                return _instance;
            }
            protected set
            {
                _instance = value;
            }
        }

        #endregion

        protected LeapMotionService()
        {
            this.LeapController = new Controller(this);
        }

        #region Consumer Facing

        public event Action<Controller> OnLeapFrame;

        protected void CallAction<T>(Action<T> action, T parameter)
        {
            if (action != null)
            {
                action(parameter);
            }
        }

        public virtual double GetNormalizedX(double x)
        {
            var normalizedLeft = (x - LEAP_LEFT_MOST) / (LEAP_RIGHT_MOST - LEAP_LEFT_MOST);
            return Clamp(normalizedLeft, 0, 1);
        }

        public virtual double GetNormalizedY(double y)
        {
            var normalizedTop = (y - LEAP_BOTTOM_MOST) / (LEAP_TOP_MOST - LEAP_BOTTOM_MOST);
            return Clamp(normalizedTop, 0, 1);
        }
        
        protected static T Clamp<T>(T val, T min, T max) where T : IComparable<T>
        {
            if (val.CompareTo(min) < 0) return min;
            else if (val.CompareTo(max) > 0) return max;
            else return val;
        }

        #endregion

        #region Leap Manipulation

        public Controller LeapController { get; set; }

        public override void OnFrame(Controller LeapController)
        {
            CallAction<Controller>(OnLeapFrame, LeapController);
        }

        #endregion
    }
}
