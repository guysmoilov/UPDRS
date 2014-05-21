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

        #endregion

        #region Leap Manipulation

        public Controller LeapController { get; set; }

        public override void OnFrame(Controller LeapController)
        {
            base.OnFrame(LeapController);

            CallAction<Controller>(OnLeapFrame, LeapController);
        }

        #endregion
    }
}
