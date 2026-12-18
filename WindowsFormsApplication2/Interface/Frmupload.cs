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
    public partial class Frmupload : Form
    {
        public Frmupload()
        {
            InitializeComponent();
        }
        DBTask _Dbtask = new DBTask();
        DataSet Ds = new DataSet();
        DataSet Dm = new DataSet();
        string query = "";
        string vtype = "";
        Clssecondphase _phase = new Clssecondphase();

        ClsPHASEtwocompanyprofile _PhaseTwocompanyprof = new ClsPHASEtwocompanyprofile();
        Clsuploadstatustable _up = new Clsuploadstatustable();
        private void Frmupload_Load(object sender, EventArgs e)
        {


            ClsPHASEtwocompanyprofile.PHcrn = _PhaseTwocompanyprof.GetspecifField("CRN");
            ClsPHASEtwocompanyprofile.PHschemeID = _PhaseTwocompanyprof.GetspecifField("CRN");
            ClsPHASEtwocompanyprofile.PHStreetName = _PhaseTwocompanyprof.GetspecifField("PostelCode");
            ClsPHASEtwocompanyprofile.PHBuildingNumber = _PhaseTwocompanyprof.GetspecifField("BuildingNo");
            ClsPHASEtwocompanyprofile.PHCityName = _PhaseTwocompanyprof.GetspecifField("City");
            ClsPHASEtwocompanyprofile.PHPostalZone = _PhaseTwocompanyprof.GetspecifField("PostelCode");
            ClsPHASEtwocompanyprofile.PHCitySubdivisionName = _PhaseTwocompanyprof.GetspecifField("SubDivision");
            ClsPHASEtwocompanyprofile.PHIdentificationCode = "";
            ClsPHASEtwocompanyprofile.PHRegistrationName = _PhaseTwocompanyprof.GetspecifField("firmname");
            ClsPHASEtwocompanyprofile.PHCompanyID = _PhaseTwocompanyprof.GetspecifField("vatnumber");






            gridmain.Rows.Clear();
            cmdupload.Enabled = true;
            comform.SelectedIndex = 0;
        }
        public void load()
        {

            gridmain.Rows.Clear();

            gridmain.RowTemplate.Height = 30;
            int Count = 0;


            if (comform.SelectedIndex == 0)
            {
                vtype = "si";
            }
            if (comform.SelectedIndex == 1)
            {
                vtype = "sr";
            }
            if (comform.SelectedIndex == 2)
            {
                vtype = "pr";
            }
            Ds = _Dbtask.ExecuteQuery(query);
            if (Ds.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    string datees = ""; string vtypee = ""; string computer = ""; string username = "";
                    string vnos = ""; string formss = ""; string meaaasge = ""; double amt = 0;
                    string statuss = "";


                    Count = gridmain.Rows.Add(1);

                    if (vtype == "si" || vtype == "pr")
                    {
                        datees = _Dbtask.znllString(Ds.Tables[0].Rows[i]["issuedate"]);
                        vtypee = _Dbtask.znllString(Ds.Tables[0].Rows[i]["issueTYPE"]);

                        computer = ClsUserDetails.ComputerName;
                        username = _Dbtask.znllString(Ds.Tables[0].Rows[i]["Uid"]);
                        vnos = _Dbtask.znllString(Ds.Tables[0].Rows[i]["ISSUECODE"]);
                        formss = _Dbtask.znllString(comform.Text);
                        amt = _Dbtask.znlldoubletoobject(Ds.Tables[0].Rows[i]["AMT"]);
                        meaaasge = "VNO:" + vnos + "Billamt: " + _Dbtask.znllString(amt);
                        statuss = "Pending";

                    }

                    if (vtype == "sr")
                    {
                        datees = _Dbtask.znllString(Ds.Tables[0].Rows[i]["recptdate"]);
                        vtypee = _Dbtask.znllString(Ds.Tables[0].Rows[i]["recptTYPE"]);

                        computer = ClsUserDetails.ComputerName;
                        string uid = "";
                        username = _Dbtask.znllString(Ds.Tables[0].Rows[i]["Uid"]);
                        //username = CommonClass._UserDetails.getusername(uid);

                        vnos = _Dbtask.znllString(Ds.Tables[0].Rows[i]["reptCODE"]);
                        formss = _Dbtask.znllString(comform.Text);
                        amt = _Dbtask.znlldoubletoobject(Ds.Tables[0].Rows[i]["AMT"]);
                        meaaasge = "VNO:" + vnos + "Billamt: " + _Dbtask.znllString(amt);
                        statuss = "Pending";

                    }



                    gridmain.Rows[Count].Cells["Clndate"].Value = datees;
                    gridmain.Rows[Count].Cells["ClnPC"].Value = computer;
                    gridmain.Rows[Count].Cells["Clnuser"].Value = username;
                    gridmain.Rows[Count].Cells["Clnform"].Value = formss;
                    gridmain.Rows[Count].Cells["Clnvtype"].Value = vtypee;
                    gridmain.Rows[Count].Cells["Clnvno"].Value = vnos;
                    gridmain.Rows[Count].Cells["Clnmessage"].Value = meaaasge;
                    gridmain.Rows[Count].Cells["ClnDatas"].Value = meaaasge;
                    gridmain.Rows[Count].Cells["Clnstatus"].Value = statuss;

                    gridmain.Rows[Count].Cells["Clnselect"].Value = true;
                    gridmain.Rows[Count].Cells["Clnselect"].Tag = "1";



                }
            }





        }


        public void save()
        {
            rowvalidation();
            initialization();
            gridmain.Rows.Clear();


        }
        public void retreive()
        {
            if (comform.SelectedIndex == 0)
            {
                Dm = _Dbtask.ExecuteQuery("select * from TblUploadstatustable where vtype  in ('SI')");
            }
            if (comform.SelectedIndex == 1)
            {
                Dm = _Dbtask.ExecuteQuery("select * from TblUploadstatustable where vtype  in ('SR')");
            }
            if (comform.SelectedIndex == 2)
            {
                Dm = _Dbtask.ExecuteQuery("select * from TblUploadstatustable where vtype  in ('PR')");
            }

            if (Dm.Tables[0].Rows.Count != 0)
            {
                gridmain.Rows.Clear();

                for (int i = 0; i < Dm.Tables[0].Rows.Count; i++)
                {
                    gridmain.Rows.Add(1);

                    gridmain.Rows[i].Cells["Clndate"].Value = _Dbtask.znllString(Dm.Tables[0].Rows[i]["date"]);
                    gridmain.Rows[i].Cells["ClnPC"].Value = _Dbtask.znllString(Dm.Tables[0].Rows[i]["PC"]);
                    gridmain.Rows[i].Cells["Clnuser"].Value = _Dbtask.znllString(Dm.Tables[0].Rows[i]["userr"]);
                    gridmain.Rows[i].Cells["Clnform"].Value = _Dbtask.znllString(Dm.Tables[0].Rows[i]["Forms"]);
                    gridmain.Rows[i].Cells["Clnvtype"].Value = _Dbtask.znllString(Dm.Tables[0].Rows[i]["vtype"]);
                    gridmain.Rows[i].Cells["Clnvno"].Value = _Dbtask.znllString(Dm.Tables[0].Rows[i]["vno"]);
                    gridmain.Rows[i].Cells["Clnmessage"].Value = _Dbtask.znllString(Dm.Tables[0].Rows[i]["messages"]);
                    gridmain.Rows[i].Cells["ClnDatas"].Value = _Dbtask.znllString(Dm.Tables[0].Rows[i]["Datas"]);
                    gridmain.Rows[i].Cells["Clnstatus"].Value = _Dbtask.znllString(Dm.Tables[0].Rows[i]["status"]);

                    gridmain.Rows[i].Cells["Clnselect"].Value = true;
                    gridmain.Rows[i].Cells["Clnselect"].Tag = "1";

                }

            }
            cmdupload.Enabled = false;

        }

        private void cmdshow_Click(object sender, EventArgs e)
        {
            if (chkallform.Checked == false)
            {

                if (comform.SelectedIndex == 0)
                {
                    query = "select * from tblbusinessissue where issuetype in('SI')   AND SUBMIT IN('NO','')         AND issuedate between '" + Dtfrom.Value.ToString("MM/dd/yyyy") + " 00:00:00' and '" + dtto.Value.ToString("MM/dd/yyyy") + " 23:59:59'";
                }
                if (comform.SelectedIndex == 1)
                {
                    query = "select * from tbltransactionreceipt where RECPTtype='SR'   AND SUBMIT IN('NO','')        AND RECPTdate between '" + Dtfrom.Value.ToString("MM/dd/yyyy") + " 00:00:00' and '" + dtto.Value.ToString("MM/dd/yyyy") + " 23:59:59'";
                }
                if (comform.SelectedIndex == 2)
                {
                    query = "select * from tblbusinessissue where issuetype='PR'    AND SUBMIT IN('NO','')        AND issuedate between '" + Dtfrom.Value.ToString("MM/dd/yyyy") + " 00:00:00' and '" + dtto.Value.ToString("MM/dd/yyyy") + " 23:59:59'";
                }


                load();



            }
        }
        public void rowvalidation()
        {
            try
            {
                for (int i = 0; i < gridmain.Rows.Count; i++)
                {
                    if (gridmain.Rows[i].Cells["Clnvno"].Value == null || _Dbtask.znllString(gridmain.Rows[i].Cells["Clnvno"].Value) == "")
                    {
                        gridmain.Rows[i].Tag = -1;
                    }
                    else
                    {
                        if (_Dbtask.znllString(gridmain.Rows[i].Cells["Clnselect"].Tag) == "1")
                        {
                            gridmain.Rows[i].Tag = 1;
                        }

                    }
                }

            }
            catch
            {

            }
        }
        public void initialization()
        {
            int failedd = 0;
            try
            {
              

                for (int i = 0; i < gridmain.Rows.Count; i++)
                {


                    if (gridmain.Rows[i].Tag != null)
                    {
                        if (gridmain.Rows[i].Tag.ToString() == "1")
                        {

                            if (_Dbtask.znllString(gridmain.Rows[i].Cells["Clnselect"].Tag) == "1")
                            {

                                DateTime datees; string vtypee = ""; string computer = ""; string username = "";
                                string vnos = ""; string formss = ""; string meaaasge = ""; //double amt = 0;
                                string statuss = ""; string datas = "";
                                 string lid = ""; string modeofpay = "";
                                string billdisc = ""; string amt = "";

                                string paytype = "";
                                datees = _Dbtask.ZnullDatetime(gridmain.Rows[i].Cells["Clndate"].Value);
                                computer = _Dbtask.znllString(gridmain.Rows[i].Cells["ClnPC"].Value);
                                username = _Dbtask.znllString(gridmain.Rows[i].Cells["Clnuser"].Value);
                                formss = _Dbtask.znllString(gridmain.Rows[i].Cells["Clnform"].Value);
                                vtypee = _Dbtask.znllString(gridmain.Rows[i].Cells["Clnvtype"].Value);
                                vnos = _Dbtask.znllString(gridmain.Rows[i].Cells["Clnvno"].Value);
                                meaaasge = _Dbtask.znllString(gridmain.Rows[i].Cells["Clnmessage"].Value);
                                datas = _Dbtask.znllString(gridmain.Rows[i].Cells["ClnDatas"].Value);
                                statuss = _Dbtask.znllString(gridmain.Rows[i].Cells["Clnstatus"].Value);

                                if (vtypee == "PR" || vtypee == "SI")
                                {
                                    lid = _Dbtask.znllString(CommonClass._Businessissue.getfeildsbyvtype(vnos, "ledcodedr", vtypee));
                                    modeofpay = _Dbtask.znllString(CommonClass._Businessissue.getfeildsbyvtype(vnos, "mpayment", vtypee));
                                    billdisc = _Dbtask.znllString(CommonClass._Businessissue.getfeildsbyvtype(vnos, "discamt", vtypee));
                                    amt = _Dbtask.znllString(CommonClass._Businessissue.getfeildsbyvtype(vnos, "amt", vtypee));
                                }
                                if (vtypee == "SR")
                                {
                                    lid = _Dbtask.znllString(CommonClass._Transactionreceipt.getfeildsbyvtype(vnos, "ledcodecr", vtypee));
                                    modeofpay = _Dbtask.znllString(CommonClass._Transactionreceipt.getfeildsbyvtype(vnos, "mpayment", vtypee));
                                    billdisc = _Dbtask.znllString(CommonClass._Transactionreceipt.getfeildsbyvtype(vnos, "discamt", vtypee));
                                    amt = _Dbtask.znllString(CommonClass._Transactionreceipt.getfeildsbyvtype(vnos, "amt", vtypee));

                                }


                                 if (modeofpay == "0")
                                {
                                    paytype = "cash";
                                }
                                if (modeofpay == "1")
                                {
                                    paytype = "credit";
                                }
                                else
                                {
                                    paytype = "card";
                                }


                                meaaasge = _Dbtask.znllString(gridmain.Rows[i].Cells["Clnmessage"].Value);
                                datas = _Dbtask.znllString(gridmain.Rows[i].Cells["ClnDatas"].Value);
                                statuss = _Dbtask.znllString(gridmain.Rows[i].Cells["Clnstatus"].Value);
                               
                                
                                _phase.UPLOADBULKDATA(vnos, vtypee, datees, 0, lid, paytype, vnos, billdisc, amt);


                                if (Clssecondphase.StrInvstatus == "REPORTED" || Clssecondphase.StrInvstatus.ToLower() == "cleared")
                                {

                                    string statusst = "";
                                    statusst = Clssecondphase.StrInvstatus.ToLower();


                                    if (vtypee == "PR" || vtypee == "SI")
                                    {
                                        _Dbtask.ExecuteNonQuery("update tblbusinessissue set submit='YES',zmsg='"+_Dbtask.znllString(statusst) +"' WHERE issuecode='" + vnos + "'  and issuetype='" + vtypee + "'");
                                    }
                                    if (vtypee == "SR")
                                    {
                                        _Dbtask.ExecuteNonQuery("update tblTRANSACTIONRECEIPT set submit='YES',zmsg='" + _Dbtask.znllString(statusst) + "'     WHERE REPTCODE='" + vnos + "'  and RECPTtype='" + vtypee + "'");
                                    }


                                    _up.PC = computer;
                                    _up.userr = username;
                                    _up.date = datees;
                                    _up.Forms = formss;
                                    _up.vtype = vtypee;
                                    _up.vno = vnos;
                                    _up.messages = meaaasge;
                                    _up.Datas = datas;
                                    _up.status = "Success";
                                    _up.insertUploadstatustable();
                                }
                                else
                                {
                                    failedd = failedd + 1;
                                 
                                }


                            }

                        }
                    }
                }


                MessageBox.Show("Data Saved."+"Number of bill failed  = '"+failedd+"'");
            }
            catch
            {

            }


        }

        private void gridmain_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedRow = 0;




            selectedRow = gridmain.CurrentCell.RowIndex;



            if (_Dbtask.znllString(gridmain.Rows[selectedRow].Cells["Clnselect"].Tag) == "1")
            {
                gridmain.Rows[selectedRow].Cells["Clnselect"].Value = false;
                gridmain.Rows[selectedRow].Cells["Clnselect"].Tag = "-1";
            }
            else
            {
                gridmain.Rows[selectedRow].Cells["Clnselect"].Value = true;
                gridmain.Rows[selectedRow].Cells["Clnselect"].Tag = "1";


            }
        }

        private void cmdsave_Click(object sender, EventArgs e)
        {
            save();
        }

        private void cmdretreive_Click(object sender, EventArgs e)
        {
            retreive();
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void cmdupload_Click(object sender, EventArgs e)
        {
            save();
        }
    }
}
