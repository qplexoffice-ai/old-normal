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
    public partial class Frmsalesreportlatest : Form
    {
        public Frmsalesreportlatest()
        {
            InitializeComponent();
        }
        int Count;
        int Selrow;
        public DataSet Ds;
        public string Sql;
        public string ReportHeading;
        public static string Frmfrom;
       public static string  strVno;
       public static string strvtype;
       public static bool ActiveDrafts;
        private void Frmsalesreportlatest_Load(object sender, EventArgs e)
        {
            ActiveDrafts = false;
            Lblreport.Text = ReportHeading;
            Fureport("SO");
            CommonClass._Nextg.FormIcon(this);
        }

        public void Fureport(string Rpt)
        {

            Sql = "SELECT     TblBusinessIssue.VNo, TblBusinessIssue.uid as 'User', TblBusinessIssue.IssueDate as Date, TblBusinessIssue.Tename as Party,TblBusinessIssue.dlt, TblBusinessIssue.IssueCode,(select sum(Qty) from TblIssuedetails where vtype='" + Rpt + "' and  ledcode=TblBusinessIssue.ledcodecr and issuecode= TblBusinessIssue.IssueCode)AS 'Qty', SUM(TblIssuedetails.FreeQty) AS FreeQty,TblBusinessIssue.taxamt*100/100 as 'Taxamt',TblBusinessIssue.amt*100/100+TblBusinessIssue.discamt  as Amount,TblBusinessIssue.discamt as Discount,  TblBusinessIssue.amt*100/100  as NetAmount,TblBusinessIssue.Adamount  as Cash   ,tblbusinessissue.ledcodecr  as 'MainAccount' FROM         TblBusinessIssue INNER JOIN  TblIssuedetails ON TblBusinessIssue.IssueCode = TblIssuedetails.IssueCode  and   TblBusinessIssue.LedcodeCr = TblIssuedetails.Ledcode  and   TblBusinessIssue.issuetype = TblIssuedetails.vtype and  TblBusinessIssue.dlt=0    GROUP BY TblBusinessIssue.Adamount,TblBusinessIssue.MPayment,TblBusinessIssue.taxid,TblBusinessIssue.sr,TblBusinessIssue.IssueCode,TblBusinessIssue.VNo,TblBusinessIssue.Uid" +
            ",TblBusinessIssue.IssueDate, TblBusinessIssue.Tename,TblBusinessIssue.dlt,TblBusinessIssue.IssueType ,TblBusinessIssue.amt,TblBusinessIssue.discamt,TblBusinessIssue.taxamt,TblBusinessIssue.ledcodeCr,TblBusinessIssue.ledcodedr,TblBusinessIssue.empid,TblBusinessIssue.agent,tblissuedetails.vtype        having  TblBusinessIssue.issuetype='" + Rpt + "' order by TblBusinessIssue.IssueDate asc";
            Ds=CommonClass._Dbtask.ExecuteQuery(Sql);
            gridmain.DataSource = Ds.Tables[0];

            Ds.Tables[0].Rows.Add();
            Count = Ds.Tables[0].Rows.Count - 1;
            DataTable table;
            table = Ds.Tables[0];


            object sumObject;
           

            sumObject = table.Compute("Sum(netamount)", "");
            Ds.Tables[0].Rows[Count]["netamount"] =CommonClass._Dbtask.znlldoubletoobject(sumObject);

            // double sumnet = _Dbtask.znlldoubletoobject(sumObject);

            sumObject = table.Compute("Sum(discount)", "");
            Ds.Tables[0].Rows[Count]["discount"] = CommonClass._Dbtask.znlldoubletoobject(sumObject);

            //double sumdis =_Dbtask.znlldoubletoobject(sumObject);
            //Totamt = sumnet + sumdis;  


            sumObject = table.Compute("Sum(qty)", "");
            Ds.Tables[0].Rows[Count]["qty"] = CommonClass._Dbtask.znlldoubletoobject(sumObject);

            sumObject = table.Compute("Sum(freeqty)", "");
            Ds.Tables[0].Rows[Count]["freeqty"] = CommonClass._Dbtask.znlldoubletoobject(sumObject);

            sumObject = table.Compute("Sum(taxamt)", "");
            Ds.Tables[0].Rows[Count]["taxamt"] = CommonClass._Dbtask.znlldoubletoobject(sumObject);


            //sumObject = table.Compute("Sum(taxamt)", "");
            //Ds.Tables[0].Rows[Count]["taxamt"] = CommonClass._Dbtask.znlldoubletoobject(sumObject);


            gridmain.DataSource = Ds.Tables[0];

            gridmain.Columns["issuecode"].Visible = false;
            gridmain.Columns["mainaccount"].Visible = false;
            gridmain.Columns["dlt"].Visible = false;

            gridmain.Columns["cash"].Visible = false;
            gridmain.Columns["vno"].Width = 50;
            gridmain.Columns["date"].Width = 100;
            gridmain.Columns["party"].Width = 300;
            gridmain.Columns["date"].Width = 250;


            CommonClass._Clreport.Qtycolumnsettings(gridmain, "discount", 80);
            CommonClass._Clreport.Qtycolumnsettings(gridmain, "taxamt", 70);
            CommonClass._Clreport.Qtycolumnsettings(gridmain, "qty", 70);
            CommonClass._Clreport.Qtycolumnsettings(gridmain, "freeqty", 70);
            CommonClass._Clreport.Qtycolumnsettings(gridmain, "amount", 150);
            CommonClass._Clreport.Qtycolumnsettings(gridmain, "netamount", 150);
            CommonClass._Clreport.Qtycolumnsettings(gridmain, "cash", 150);

            CommonClass._Clreport.TottalRowStyle(gridmain, Count);


            



        }

        private void gridmain_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                

                if (gridmain.SelectedRows.Count > 0)
                {
                    Selrow = gridmain.SelectedRows[0].Index;
                    if(CommonClass._Dbtask.znllString(gridmain.Rows[Selrow].Cells[0].Value)!="")
                    {
                        strVno = CommonClass._Dbtask.znllString(gridmain.Rows[Selrow].Cells["vno"].Value);
                        strvtype = "SO";
                        ActiveDrafts = true;
                        this.Close();
                    }
                }
            }
            catch
            {
            }
        }

        private void CmdremoveSO_Click(object sender, EventArgs e)
        {

            bool dlt = false; string sovnos = "";
            try
            {
                int selectedIndex = gridmain.CurrentCell.RowIndex;
                if (selectedIndex > -1)
                {
                    dlt = true;int val=0;
                   if(dlt==true)
                   {
                      val=1;
                   }
                    //gridmain.Rows[Selrow].Cells["Amount"].Tag= dlt.ToString();
                   sovnos = CommonClass._Dbtask.znllString(gridmain.Rows[selectedIndex].Cells["vno"].Value);

                    CommonClass._Businessissue.updatedltvalue(sovnos, val);
                   gridmain.Rows.RemoveAt(selectedIndex);
                    
                }
            }
            catch 
            {
               
            }
        }
        
    }
}
