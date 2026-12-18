using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication2
{
    public partial class Frmselectdaybook : Form
    {
        public Frmselectdaybook()
        {
            InitializeComponent();
        }
        FrmReport _Report = new FrmReport();
        NextGFuntion _Nextg = new NextGFuntion();
        DateTime D1; DateTime D2; DBTask _dbtask = new DBTask();
        public void ChangeLanguage()
        {
            if (ClsLanguage.IsArabic())
            {
                CommonClass._Language.FormBasedConversion(this);
            }
        }

        private void Frmselectdaybook_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 27)
            {
                this.Close();
            }
        }
        public void ShowReport()
        {
              NextgInitialize();
              Clsselectreport.RTypeSecond = _Report.ReportTypeSecond;
              Clsselectreport.RType = CommonClass._report.ReportType;
              Clsselectreport.RQuery = _Report.Query;
              Clsselectreport.RQueryTemp = _Report.QueryTemp;
              Clsselectreport.RQueryDetail = _Report.QueryDetail;
              Clsselectreport.RDtfrom = _Report.DTFrom;
              Clsselectreport.Rdtto = _Report.DTTo;
              CommonClass._Clreport.ShowReport(this,true);

        }
        public void NextgInitialize()
        {
            _Report.DTFrom = Convert.ToDateTime(Dtfrom.Value);
            _Report.DTTo = Convert.ToDateTime(DtTo.Value);

            CommonClass._report.ReportType = "Daybook";
            if (Radsummery.Checked == true)
            {
                _Report.ReportTypeSecond = "Summury";
            }
            else
            {
                _Report.ReportTypeSecond = "Detail";
            }
            _Report.Query = "select * from tblgeneralledger ";
            
           
        }
        private void CmdShow_Click(object sender, EventArgs e)
        {
            Main();
        }
        private bool ValidationFu()
        {
            return true;
        }
        private bool Main()
        {
            if (ValidationFu())
            {
                try
                {
                    // NextgInitialize();
                    ShowReport();

                    return true;

                }
                catch (Exception Ex)
                {
                    Ex.Message.ToString();
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void DAYSET()
        {


            DateTime Ddformat;
            String VAL1 = ""; String VAL2 = ""; CommonClass._Paramlist.GetParamvalue("Rptfromday");
            VAL1 = CommonClass._Paramlist.GetParamvalue("Rptfromday");
            VAL2 = CommonClass._Paramlist.GetParamvalue("Rpttoday");
            D1 = System.DateTime.Today; D2 = System.DateTime.Today;
            if (VAL1 != "")
            {
                if (VAL1 == "Yesterday")
                {
                    Dtfrom.Value = D1.AddDays(-1);
                    String MMK = Dtfrom.Value.ToString("MM/dd/yyyy hh:mm tt");

                }
                if (VAL1 == "Today")
                {
                    Dtfrom.Value = System.DateTime.Today;
                    String MM = Dtfrom.Value.ToString("MM/dd/yyyy hh:mm tt");
                    //ToString("dddd, dd MMMM yyyy HH:mm:ss");


                }
                if (VAL1 == "Tomorrow")
                {
                    Dtfrom.Value = D1.AddDays(1);
                }

                int fhr = 0; int fmnt = 0; int fsec = 0;
                string Frmtime = "";
                //Frmtime = _dbtask.znllString(CommonClass._Paramlist.GetParamvalue("deffromtime"));
                Frmtime = _dbtask.znllString(_dbtask.ExecuteScalar("select FrTime from TblReportTime"));
                DateTime JJJ = _dbtask.ZnullDatetime(_dbtask.ExecuteScalar("select FrTime from TblReportTime"));
                dttempfrom.Value = JJJ;

                Ddformat = Convert.ToDateTime(Frmtime);//.ToString("hh:mm:ss tt");
                Frmtime = _dbtask.znllString(Ddformat);


                Frmtime = dttempfrom.Value.ToString("MM/dd/yyyy hh:mm tt");

                fhr = Convert.ToInt32(Frmtime.Substring(11, 2));
                fmnt = Convert.ToInt32(Frmtime.Substring(14, 2));


                if (Frmtime.Substring(17, 2) == "PM" || Frmtime.Substring(17, 2) == "AM")
                {

                    if (Frmtime.Substring(17, 2) == "PM")
                    {

                        if (fhr < 12)
                        {
                            fhr = fhr + 12;
                        }
                        else
                        {
                            fhr = fhr;
                        }



                    }
                    fsec = 0;

                }
                else
                {


                    fsec = Convert.ToInt32(Frmtime.Substring(17, 2));
                    if (Frmtime.Substring(20, 2) == "PM")
                    {
                        fhr = fhr + 12;
                    }

                }


                Dtfrom.Value = Dtfrom.Value.AddHours(fhr).AddMinutes(fmnt).AddSeconds(fsec);//_dbtask.ZnullDatetime(Frmtime)()
                //DtFrom.Value = _dbtask.ZnullDatetime(_dbtask.ExecuteScalar("select FrTime from TblReportTime"));

            }

            if (VAL2 != "")
            {
                if (VAL2 == "Yesterday")
                {
                    DtTo.Value = D2.AddDays(-1);
                }
                if (VAL2 == "Today")
                {
                    DtTo.Value = System.DateTime.Today;
                }
                if (VAL2 == "Tomorrow")
                {
                    DtTo.Value = D2.AddDays(1);
                }
                int Thr = 0; int Tmnt = 0; int Tsec = 0;
                string TOtimeee = "";
                //TOtimeee = _dbtask.znllString(CommonClass._Paramlist.GetParamvalue("defTOtime"));

                TOtimeee = _dbtask.znllString(_dbtask.ExecuteScalar("select FrTo from TblReportTime"));
                DateTime TOTEM = _dbtask.ZnullDatetime(_dbtask.ExecuteScalar("select FrTo from TblReportTime"));

                //DateTime JJJ = _dbtask.ZnullDatetime(_dbtask.ExecuteScalar("select FrTime from TblReportTime"));
                dttempto.Value = TOTEM;




                Ddformat = Convert.ToDateTime(TOtimeee);
                TOtimeee = _dbtask.znllString(Ddformat);



                TOtimeee = dttempto.Value.ToString("MM/dd/yyyy hh:mm tt");

                Thr = Convert.ToInt32(TOtimeee.Substring(11, 2));
                Tmnt = Convert.ToInt32(TOtimeee.Substring(14, 2));



                if (TOtimeee.Substring(17, 2) == "PM" || TOtimeee.Substring(17, 2) == "AM")
                {

                    if (TOtimeee.Substring(17, 2) == "PM")
                    {

                        if (Thr < 12)
                        {
                            Thr = Thr + 12;
                        }
                        else
                        {
                            Thr = Thr;
                        }



                    }
                    Tsec = 0;

                }
                else
                {
                    Tsec = Convert.ToInt32(TOtimeee.Substring(17, 2));
                    if (TOtimeee.Substring(20, 2) == "PM")
                    {
                        Thr = Thr;//+ 12;
                    }
                }


                DtTo.Value = DtTo.Value.AddHours(Thr).AddMinutes(Tmnt).AddSeconds(Tsec);


            }



        }
        private void Frmselectdaybook_Load(object sender, EventArgs e)
        {
            //_Nextg.FormBorderStyle(pnltop, pnlleft, pnlright, pnlbottom);
            //_Nextg.FormHeadStyle(pnlHead);
            _Nextg.FormStylesett(this);
            //Dtfrom.Value = CommonClass._Gen.FuFromdateReportdef();
            //DtTo.Value = CommonClass._Gen.FuTodateReportdef();
            //_Nextg.FormImage(pnlImage);


            DAYSET();


            ChangeLanguage();

            CommonClass._Nextg.FormIcon(this);
        }

        private void Frmselectdaybook_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 117)
            {
                Main();
            }
        }

      
    
    }
}
