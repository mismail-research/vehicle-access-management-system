using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWA
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(Provider.LoginForm);


            #region Test objects
            //Application.Run(Provider.ADD_Dps);
            //Application.Run(Provider.UpdateDeleteEntryExit);
            //Application.Run(Provider.AddVehicle);
            //Application.Run(Provider.VehicleManage);
            //Application.Run(new Rahdari());
            // Application.Run(Provider.Rahdari);
            //Application.Run(new RahdariNew1());
            //Application.Run(new SummaryForm1());
            //Application.Run(new RahdariTab());
            #endregion
        }
    }
}
