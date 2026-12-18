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
    public partial class Frmcategorywisereport1 : Form
    {
        public Frmcategorywisereport1()
        {
            InitializeComponent();
        }
        DBTask _dbtask = new DBTask(); public string Reporttype;
        clsitemCategory _ItemCategory = new clsitemCategory();

        public int SeleRow;
        public DataSet Ds;
        public int Count;
        public int selectedRow;



        private void cmdcateogysum_Click(object sender, EventArgs e)
        {
            CommonClass._report.DTFrom = Convert.ToDateTime(DtFrom.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            CommonClass._report.DTTo = Convert.ToDateTime(DtTo.Value.ToString("dd/MMM/yyyy hh:mm tt"));

            if (chkcatall.Checked == true)
            {
                Clsselectreport.RQuery = "";
            }
            else
            {
                Clsselectreport.RQuery = "where CATEGORYID= '" + _dbtask.znllString(Txtitemcategory.Tag) + "'";
            }
            CommonClass._report.DTFrom = Convert.ToDateTime(DtFrom.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            CommonClass._report.DTTo = Convert.ToDateTime(DtTo.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            Reporttype = "Category wise Summery";
            Clsselectreport.RType = Reporttype;
            // Clsselectreport.RQuery = CommonClass._report.Query + "" + Where;
            Clsselectreport.RQueryTemp = CommonClass._report.QueryTemp;
            Clsselectreport.RQueryDetail = CommonClass._report.QueryDetail;
            Clsselectreport.RDtfrom = CommonClass._report.DTFrom;
            Clsselectreport.Rdtto = CommonClass._report.DTTo;

            CommonClass._Clreport.ShowReport(this, false);
        }

        private void cmdsecndcategory_Click(object sender, EventArgs e)
        {
            CommonClass._report.DTFrom = Convert.ToDateTime(DtFrom.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            CommonClass._report.DTTo = Convert.ToDateTime(DtTo.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            if (chkcatall.Checked == true)
            {
                Clsselectreport.RQuery = "";
            }
            else
            {
                Clsselectreport.RQuery = "where CATEGORYID= '" + _dbtask.znllString(Txtitemcategory.Tag) + "'";
            }

            CommonClass._report.DTFrom = Convert.ToDateTime(DtFrom.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            CommonClass._report.DTTo = Convert.ToDateTime(DtTo.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            Reporttype = "Category item Summery";
            Clsselectreport.RType = Reporttype;
            //Clsselectreport.RQuery = CommonClass._report.Query + "" + Where;
            Clsselectreport.RQueryTemp = CommonClass._report.QueryTemp;
            Clsselectreport.RQueryDetail = CommonClass._report.QueryDetail;
            Clsselectreport.RDtfrom = CommonClass._report.DTFrom;
            Clsselectreport.Rdtto = CommonClass._report.DTTo;

            CommonClass._Clreport.ShowReport(this, false);
        }

        private void Frmcategorywisereport1_Load(object sender, EventArgs e)
        {
            _ItemCategory.FillCombo(comcategory, false);

            Txtitemcategory.Tag = "";
            Txtitemcategory.Text = "";
        }
        public void CategoryShow()
        {

            Ds = CommonClass._ItemCategory.Showitemcategory("where Category like '%" + Txtitemcategory.Text + "%'");
            Gridmainlist.Rows.Clear();
            Gridmainlist.Visible = true;
            for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
            {
                Gridmainlist.Rows.Add(1);
                Gridmainlist.Rows[i].Cells["clnname"].Value = Ds.Tables[0].Rows[i]["Category"];
                Gridmainlist.Rows[i].Cells["clnname"].Tag = Ds.Tables[0].Rows[i]["Categoryid"];
            }


        }
        private void Txtitemcategory_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            try
            {
                if (Gridmainlist.SelectedRows.Count > 0)
                {
                    selectedRow = Gridmainlist.SelectedRows[0].Index;
                    if (e.KeyValue == 40 && Gridmainlist.Rows[selectedRow].Cells[0].Value != null)
                    {

                        if (Gridmainlist.Rows[selectedRow + 1].Cells[0].Value != null)
                        {
                            Gridmainlist.Rows[selectedRow + 1].Selected = true;
                            Gridmainlist.Rows[selectedRow].Selected = false;
                            Gridmainlist.CurrentCell = Gridmainlist.SelectedRows[0].Cells[0];
                        }
                    }

                    if (e.KeyValue == 38 && selectedRow != 0)
                    {
                        Gridmainlist.Rows[selectedRow - 1].Selected = true;
                        Gridmainlist.Rows[selectedRow].Selected = false;
                        Gridmainlist.CurrentCell = Gridmainlist.SelectedRows[0].Cells[0];
                    }

                    if (e.KeyValue == 13)
                    {
                        if (Gridmainlist.SelectedRows.Count > 0 && Gridmainlist.Visible == true)
                        {

                            Txtitemcategory.Text = Gridmainlist.Rows[selectedRow].Cells["clnname"].Value.ToString();
                            Txtitemcategory.Tag = Gridmainlist.Rows[selectedRow].Cells["clnname"].Tag;

                        }
                        if (Txtitemcategory.Text == "")
                        {
                            Txtitemcategory.Text = "None";
                            Txtitemcategory.Tag = 0;
                        }
                        Gridmainlist.Visible = false;



                    }
                    if (e.KeyValue == 27)
                    {
                        Gridmainlist.Visible = false;

                    }
                }
            }
            catch
            {
            }
        }

        private void Txtitemcategory_TextChanged(object sender, EventArgs e)
        {
            CategoryShow();
        }

        private void cmdmachine_Click(object sender, EventArgs e)
        {
            CommonClass._report.DTFrom = Convert.ToDateTime(DtFrom.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            CommonClass._report.DTTo = Convert.ToDateTime(DtTo.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            
                Clsselectreport.RQuery = "";
            
            CommonClass._report.DTFrom = Convert.ToDateTime(DtFrom.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            CommonClass._report.DTTo = Convert.ToDateTime(DtTo.Value.ToString("dd/MMM/yyyy hh:mm tt"));
            Reporttype = "Category machine";
            Clsselectreport.RType = Reporttype;
            //Clsselectreport.RQuery = CommonClass._report.Query + "" + Where;
            Clsselectreport.RQueryTemp = CommonClass._report.QueryTemp;
            Clsselectreport.RQueryDetail = CommonClass._report.QueryDetail;
            Clsselectreport.RDtfrom = CommonClass._report.DTFrom;
            Clsselectreport.Rdtto = CommonClass._report.DTTo;

            CommonClass._Clreport.ShowReport(this, false);
        }
    }
}
