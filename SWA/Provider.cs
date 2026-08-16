using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWA
{
    public class Provider
    {
        private static EntryDps _entryDps;
        private static ExitDps _exitDps;
        private static UpdateDeleteDPs _updateDeleteDps;
        private static EntryExitForm _entryExitForm;
        private static NewMainForm _newMainForm;
        private static ADD_DPs _addDps;
        private static SmartSearch _smartSearch;
        private static UpdateDeleteEntryExit _updateDeleteEntryExit;
        private static LoginForm _loginForm;
        private static AddVehicleNew _addVehicle;
        private static VehicleManage _vehicleManage;
        private static RahdariNew _rahdariNew;
        private static RahdariNew1 _rahdariNew1;
        private static RahdariTab _rahdariTab;
        private static MilitaryVehicle _convoy;
        private static ReportCNIC _reportCNIC;
        private static Report_WattanCard _reportWattanCard;
        private static DateReport _dateReport;
        private static ReportVillage _reportVillage;
        private static ColorReportForm _reportColorForm;



        public static ColorReportForm ReportByColor
        {
            get
            {
                if (_reportColorForm == null || _reportColorForm.IsDisposed)
                    _reportColorForm = new ColorReportForm();

                return _reportColorForm;
            }
        }
        public static RahdariTab Rahdari1
        {
            get
            {
                if (_rahdariTab == null || _rahdariTab.IsDisposed)
                    _rahdariTab = new RahdariTab();

                return _rahdariTab;
            }
        }
        public static ReportVillage ReportVillage
        {
            get
            {
                if (_reportVillage == null || _reportVillage.IsDisposed)
                    _reportVillage = new ReportVillage();

                return _reportVillage;
            }
        }
        public static DateReport DateReport
        {
            get
            {
                if (_dateReport == null || _dateReport.IsDisposed)
                    _dateReport = new DateReport();

                return _dateReport;
            }
        }
        public static Report_WattanCard ReportWattanCard
        {
            get
            {
                if (_reportWattanCard == null || _reportWattanCard.IsDisposed)
                    _reportWattanCard = new Report_WattanCard();

                return _reportWattanCard;
            }
        }
        public static ReportCNIC ReportCNIC
        {
            get
            {
                if (_reportCNIC == null || _reportCNIC.IsDisposed)
                    _reportCNIC = new ReportCNIC();

                return _reportCNIC;
            }
        }
        public static MilitaryVehicle Convoy
        {
            get
            {
                if (_convoy == null || _convoy.IsDisposed)
                    _convoy = new MilitaryVehicle();

                return _convoy;
            }
        }
        public static RahdariNew1 RahdariNewForm
        {
            get
            {
                if (_rahdariNew1 == null || _rahdariNew1.IsDisposed)
                    _rahdariNew1 = new RahdariNew1();

                return _rahdariNew1;
            }
        }
        public static RahdariNew Rahdari
        {
            get
            {
                if (_rahdariNew == null || _rahdariNew.IsDisposed)
                    _rahdariNew = new RahdariNew();

                return _rahdariNew;
            }
        }
        public static VehicleManage VehicleManage
        {
            get
            {
                if (_vehicleManage == null || _vehicleManage.IsDisposed)
                {
                    _vehicleManage = new VehicleManage();
                }
                return _vehicleManage;
            }
        }
        public static AddVehicleNew AddVehicle
        {
            get
            {
                if (_addVehicle == null || _addVehicle.IsDisposed)
                    _addVehicle = new AddVehicleNew();

                return _addVehicle;
            }
        }
        public static LoginForm LoginForm
        {
            get
            {
                if (_loginForm == null || _loginForm.IsDisposed)
                    _loginForm = new LoginForm();

                return _loginForm;
            }
        }
        public static UpdateDeleteEntryExit UpdateDeleteEntryExit
        {
            get
            {
                if (_updateDeleteEntryExit == null || _updateDeleteEntryExit.IsDisposed)
                    _updateDeleteEntryExit = new UpdateDeleteEntryExit();

                return _updateDeleteEntryExit;
            }
        }
        public static SmartSearch SmartSearch
        {
            get
            {
                if (_smartSearch == null || _smartSearch.IsDisposed)
                    _smartSearch = new SmartSearch();

                return _smartSearch;
            }
        }
        public static ADD_DPs ADD_Dps
        {
            get
            {
                if (_addDps == null || _addDps.IsDisposed)
                    _addDps = new ADD_DPs();

                return _addDps;
            }
        }
        public static NewMainForm MainForm
        {
            get
            {
                if (_newMainForm == null || _newMainForm.IsDisposed)
                    _newMainForm = new NewMainForm();

                return _newMainForm;
            }
        }
        public static EntryDps EntryDps
        {
            get
            {
                if (_entryDps == null || _entryDps.IsDisposed)
                    _entryDps = new EntryDps();
                return _entryDps;
            }
        }
        public static ExitDps ExitDps
        {
            get
            {
                if (_exitDps == null || _exitDps.IsDisposed)
                    _exitDps = new ExitDps();
                return _exitDps;
            }
        }
        public static UpdateDeleteDPs UpdateDeleteDps
        {
            get
            {
                if (_updateDeleteDps == null || _updateDeleteDps.IsDisposed)
                    _updateDeleteDps = new UpdateDeleteDPs();
                return _updateDeleteDps;
            }
        }
        public static EntryExitForm EntryExitForm
        {
            get
            {
                if (_entryExitForm == null || _entryExitForm.IsDisposed)
                    _entryExitForm = new EntryExitForm();
                return _entryExitForm;
            }
        }
    }
}
