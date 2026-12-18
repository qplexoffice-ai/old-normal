using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication2
{
    public partial class Frmholdsale : Form
    {
        public Frmholdsale()
        {
            InitializeComponent();
        }
        DataSet Do;
        DBTask _Dbtask = new DBTask();
        DateTime TodayDate;
        public static string strVno;
        public static string strvtype;
        string selectvno = "";
        private void Frmholdsale_Load(object sender, EventArgs e)
        {
            int width = Screen.PrimaryScreen.Bounds.Width;


            this.Size = new System.Drawing.Size(width - 90, 150);
            this.Location = new Point(0, 10);
            loadSalesorder();
        }
        public void loadSalesorder()
        {
            TodayDate = CommonClass._Sales.dtdate.Value;
            int k = 0;
            GridItem.AllowUserToAddRows = true;
            string usernamee = "";
            usernamee = ClsUserDetails.MUserName;

            Do = _Dbtask.ExecuteQuery("select * from tblbusinessissue Where issuetype='SO'  AND  UID = '" + usernamee + "'  and hold='1'    and issuedate between '" + TodayDate.ToString("MM/dd/yyyy  00:00:00") + "' and  '" + TodayDate.ToString("MM/dd/yyyy  23:59:59") + "'  order by issuecode asc ");

            try
            {
                GridItem.Rows.Clear();
                GridItem.Columns.Clear();
                for (int cell = 0; cell < 4; cell++)
                {
                    GridItem.Columns.Add("cln" + cell, "");
                    GridItem.Rows[0].Cells["cln" + cell] = new DataGridViewButtonCell();
                    GridItem.Columns[cell].Width = 300;
                }

                for (int i = 0; i < Do.Tables[0].Rows.Count;)
                {

                    if (i < Do.Tables[0].Rows.Count)
                    {
                        GridItem.Rows.Add(1);
                        GridItem.Rows[k].Height = 150;

                        for (int j = 0; j < 4; j++)
                        {

                            if (i >= Do.Tables[0].Rows.Count)
                            {
                                break;
                            }
                            if (i <= Do.Tables[0].Rows.Count)
                            {

                                string vno = ""; double billamt = 0; string cus = "";
                                vno = _Dbtask.znllString(Do.Tables[0].Rows[i]["issuecode"]);
                                billamt = _Dbtask.znlldoubletoobject(Do.Tables[0].Rows[i]["amt"]);
                                cus = _Dbtask.znllString(Do.Tables[0].Rows[i]["tename"]);

                                GridItem.Rows[k].Cells[j].Tag = vno;
                                DataGridViewButtonCell Cellcat = GridItem.Rows[k].Cells[j] as DataGridViewButtonCell;

                                GridItem.Rows[k].Cells[j].Style.BackColor = System.Drawing.Color.Navy;
                                //Cellcat.FlatStyle = FlatStyle.Flat;
                                GridItem.Rows[k].Cells[j].Tag = vno;
                                //GridItem.Rows[k].Cells[j].Value = vno +" ,"+ "Amt="+billamt +"," +cus ;
                                GridItem.Columns[k].Width = 300;

                                GridItem.Rows[k].Height = 40;

                                GridItem.Rows[k].Cells[j].Style.Font = new Font("DokChampa", 10, FontStyle.Bold);
                                GridItem.Rows[k].Cells[j].Value = "Amt=" + _Dbtask.SetintoDecimalpoint(billamt) + "," + cus;


                                i++;
                            }





                        }

                        k++;




                    }
                }




            }
            catch
            {

            }



        }

        private void GridItem_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            try
            {




                if (_Dbtask.znllString(GridItem.CurrentCell.Tag) != "")
                {
                    selectvno = _Dbtask.znllString(GridItem.CurrentCell.Tag);
                    strVno = selectvno;
                    strvtype = "SO";
                    Frmsalesreportlatest.ActiveDrafts = true;
                    //FuFillingothervoucher(Frmsalesreportlatest.strvtype, Frmsalesreportlatest.strVno);

                    this.Close();
                }

            }
            catch
            {
            }
        }
    }
}
