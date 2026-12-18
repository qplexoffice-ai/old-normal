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
    public partial class Frmcollectionreport : Form
    {
        public Frmcollectionreport()
        {
            InitializeComponent();
        }
        DBTask _dbtask = new DBTask();
        private void Frmcollectionreport_Load(object sender, EventArgs e)
        {
            GridAccount.Visible = false;
            textBox1.Text = "";
            textBox1.Tag = "";


        }
        public void LoadPartyOnGrid( string NameLike)
        {
            string Sql = "Select * From TblAccountLedger Where ( LName Like '%" + NameLike + "%'   )  and header in('1','2')";
            DataSet Ds = CommonClass._Dbtask.ExecuteQuery(Sql);
            //GridAccount.Location = new Point(TxtAccount.Location.X, TxtAccount.Location.Y + TxtAccount.Size.Height);
            GridAccount.Visible = true;
            GridAccount.Rows.Clear();
            if (Ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    GridAccount.Rows.Add(1);
                    GridAccount.Rows[i].Cells["ClnAccount"].Value =_dbtask.znllString( Ds.Tables[0].Rows[i]["LName"]);
                    GridAccount.Rows[i].Cells["ClnAccount"].Tag =_dbtask.znllString( Ds.Tables[0].Rows[i]["Lid"]);

                    string head = "";
                    head = _dbtask.znllString(Ds.Tables[0].Rows[i]["header"]);
                    if (head=="1")
                    {
                     GridAccount.Rows[i].Cells["ClnHEADER"].Value ="Home";
                    }
                    else
                    {
                        GridAccount.Rows[i].Cells["ClnHEADER"].Value = "Client";
                    }


                  
                    
                    GridAccount.Rows[i].Selected = false;
                }
                GridAccount.Rows[0].Selected = true;
            }
        }
        private void TxtAccount_TextChanged(object Sender, EventArgs e)
        {
            LoadPartyOnGrid(_dbtask.znllString(TxtAccount.textBox1.Text));
        }
        public void LoadPartyFromGridToBox()
        {

            if (GridAccount.SelectedRows.Count > 0)
            {
                int Index = GridAccount.SelectedRows[0].Index;
                if (CommonClass._Dbtask.znlldoubletoobject(GridAccount.Rows[Index].Cells["ClnAccount"].Tag) != 0)
                {
                    textBox1.Tag = CommonClass._Dbtask.znllString(GridAccount.Rows[Index].Cells["ClnAccount"].Tag);
                    textBox1.Text = CommonClass._Dbtask.znllString(GridAccount.Rows[Index].Cells["ClnAccount"].Value);
                    GridAccount.Visible = false;
                }
            }
        }
        public static void ChangeGridSelection(DataGridView Grid, int KeyValue)
        {
            if (Grid.SelectedRows.Count > 0)
            {
                int Index = Grid.SelectedRows[0].Index;
                if (KeyValue == 40)
                {
                    if (Index < Grid.Rows.Count - 1)
                    {
                        Grid.Rows[Index + 1].Selected = true;
                        Grid.Rows[Index].Selected = false;
                        Grid.CurrentCell = Grid.SelectedRows[0].Cells[0];
                    }
                }
                else if (KeyValue == 38)
                {
                    if (Index > 0)
                    {
                        Grid.Rows[Index - 1].Selected = true;
                        Grid.Rows[Index].Selected = false;
                        Grid.CurrentCell = Grid.SelectedRows[0].Cells[0];
                    }
                }
            }
        }
        private void TxtAccount_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                LoadPartyFromGridToBox();

                GridAccount.Visible = false;

            }
            else
            {
                Generalfunction.ChangeGridSelection(GridAccount, e.KeyValue);
            }
        }

        private void TxtAccount_Leave(object sender, EventArgs e)
        {
            GridAccount.Visible = false;

            button1.Focus();

            GridAccount.Visible = false;
        }

        private void cmdclear_Click(object sender, EventArgs e)
        {
            GridAccount.Visible = false;
            textBox1.Text = "";
            textBox1.Tag = "";

            GridAccount.Visible = false;

        }




        private void button1_Click(object sender, EventArgs e)
        {
            string query = "";

            if (_dbtask.znllString(textBox1.Text) != "")
            {
                query = "select * from Tblcollectiondetails where date between '" + dtfrom.Value.ToString("MM-dd-yyyy") + " 00:00:00'    and '" + dtto.Value.ToString("MM-dd-yyyy") + " 23:59:59'  and homeid='" + _dbtask.znllString(textBox1.Tag) + "' or  client='" + _dbtask.znllString(textBox1.Tag) + "'  order by vno asc ";

            }
            else
            {


                query = "select * from Tblcollectiondetails where date between '" + dtfrom.Value.ToString("MM-dd-yyyy") + " 00:00:00'    and '" + dtto.Value.ToString("MM-dd-yyyy") + " 23:59:59'     order by vno asc ";
            }
            ClsReports _rr = new ClsReports();
            FrmReport _report = new FrmReport();
            _report.DTFrom = Convert.ToDateTime(dtfrom.Value);
            _report.DTTo = Convert.ToDateTime(dtto.Value);

            ClsReports.DTFrom = Convert.ToDateTime(dtfrom.Value);
            ClsReports.DTTo = Convert.ToDateTime(dtto.Value);
            _report.Query = query;
            ClsReports.RQuery = "";

            _report.ReportType = "Collection report";



            Clsselectreport.RQuery = query;
            Clsselectreport.RType = "Collection report";
            CommonClass._Clreport.ShowReport(this,true);










            //_report.Show();
           

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadPartyOnGrid(_dbtask.znllString(TxtAccount.textBox1.Text));
        }

        private void textBox1_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                LoadPartyFromGridToBox();

                GridAccount.Visible = false;

            }
            else
            {
                Generalfunction.ChangeGridSelection(GridAccount, e.KeyValue);
            }
        }
    }
}
