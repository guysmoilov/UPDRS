using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace UPDRS
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            //AppDomain.CurrentDomain.SetData("DataDirectory", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + @"\College\UPDRS\DB");
            //var test = AppDomain.CurrentDomain.GetData("DataDirectory");

            //AppDomain.CurrentDomain.SetData("")
            
            var con = new UPDRS.DAL.UpdrsContext();

            new MainWindow().Show();
        }
    }
}
