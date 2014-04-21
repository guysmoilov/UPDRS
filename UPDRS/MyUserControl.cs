using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Controls;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for MyUserControl.xaml
    /// </summary>
    public class MyUserControl : UserControl, INotifyPropertyChanged
    {
        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propertyName = "")
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion

        protected void CallAction(Action action)
        {
            if (action != null)
            {
                action();
            }
        }

        protected void CallAction<T>(Action<T> action, T param)
        {
            if (action != null)
            {
                action(param);
            }
        }

        public IEnumerable<Button> HoverButtons;
    }
}
