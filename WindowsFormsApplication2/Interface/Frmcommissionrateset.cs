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
    public partial class Frmcommissionrateset : Form
    {
        public Frmcommissionrateset()
        {
            InitializeComponent();
        }
        DBTask _Dbtask = new DBTask();
        Clscommisionrateset _rate = new Clscommisionrateset();
        public bool EditMode;
        public bool Isinotherwindow;
        DataSet Ds;
        public long Rid;
        public int selectedRow;
        public int rowindex;
        public int columnindex;
        public string Columnname;
        //public bool EditMode = false;
        //DBTask _Dbtask = new DBTask();


        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, System.Windows.Forms.Keys keyData)
        {

            if (this.ActiveControl != null)
            {
                if (msg.WParam.ToInt32() == (int)Keys.Enter)
                {

                    SendKeys.Send("{Tab}");
                    return true;

                }
            }
            return base.ProcessCmdKey(ref msg, keyData);

        }

        private void Frmcommissionrateset_Load(object sender, EventArgs e)
        {
            if (Isinotherwindow == false)
            {
                clear();
            }
            else
            {
                RETREVE(_Dbtask.znllString( Rid));
            }
            //txtfrom.textBox1.Focus();
          
        }
        public bool ValidationFu()
        {
            if (_Dbtask.znlldoubletoobject( txtfrom.textBox1.Text)<=0 )
            {
                MessageBox.Show("Please Enter From amount", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtfrom.textBox1.Focus();
                return false;
            }
            if (_Dbtask.znlldoubletoobject(txtto.textBox1.Text) <= 0)
            {
                MessageBox.Show("Please Enter To amount", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtto.textBox1.Focus();
                return false;
            }
            if (_Dbtask.znlldoubletoobject(txtrate.textBox1.Text) <= 0)
            {
                MessageBox.Show("Please Enter Rate", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtrate.textBox1.Focus();
                return false;
            }
            return true;
        }

        private bool SAVE()
        {
            //if (ValidationFu() == true)
            //{
            if (rowvalidate() == true)
            {
                try
                {
                    if (EditMode == true)
                    {
                        Delete();
                    }
                    maingrid();
                    //main();
                    clear();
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


        public bool rowvalidate()
        {
            try
            {
                for (int i = 0; i < Gridmain.Rows.Count; i++)
                {
                    if (_Dbtask.znlldoubletoobject(Gridmain.Rows[i].Cells["Clnrate"].Value) >0   )
                    {

                        if (_Dbtask.znlldoubletoobject(Gridmain.Rows[i].Cells["Clnfrom"].Value) > 0 && _Dbtask.znlldoubletoobject(Gridmain.Rows[i].Cells["Clnto"].Value) > 0)
                        {
                            Gridmain.Rows[i].Tag = 1;
                        }
                        else
                        {
                            Gridmain.Rows[i].Tag = -1;
                        }

                    }
                    else
                    {
                        Gridmain.Rows[i].Tag = -1;
                    }
                }
            }
            catch
            {
            }
            return true;

        }


        public void maingrid()
            {
            _rate.id = Convert.ToInt64(TxtId.Text);
            _rate.Date = _Dbtask.ZnullDatetime(dtdate.Value);
            for (int i = 0; i < Gridmain.Rows.Count; i++)
            {
                if (_Dbtask.znllString(Gridmain.Rows[i].Tag) != "")
                {
                    if (_Dbtask.znllString(Gridmain.Rows[i].Tag) == "1")
                    {
                        _rate.slno = Convert.ToInt64(Gridmain.Rows[i].Cells["Clnslno"].Value);
                        _rate.fromamt = _Dbtask.znlldoubletoobject(Gridmain.Rows[i].Cells["Clnfrom"].Value);
                        _rate.Toamt = _Dbtask.znlldoubletoobject(Gridmain.Rows[i].Cells["Clnto"].Value);
                        _rate.Rate = _Dbtask.znlldoubletoobject(Gridmain.Rows[i].Cells["Clnrate"].Value);
                        _rate.insertcommissionrateset();




                        
                    }
                }
            }

           
          
            clear();

        }


        public void main()
        {
            _rate.id = Convert.ToInt64(TxtId.Text);
            _rate.fromamt = _Dbtask.znlldoubletoobject(txtfrom.textBox1.Text);
            _rate.Toamt = _Dbtask.znlldoubletoobject(txtto.textBox1.Text);
            _rate.Rate = _Dbtask.znlldoubletoobject(txtrate.textBox1.Text);
            _rate.insertcommissionrateset();
            clear();
        
        }
        public void clear()
        {
            TxtId.Text  = Generalfunction.getnextid("id", "Tblcommissionrateset");
            txtfrom.textBox1.Text = "";
            txtto.textBox1.Text = "";
            txtrate.textBox1.Text = "";
            Gridmain.Rows.Clear();
        
        
        }
        public void RETREVE(string id)
        {
            Ds = CommonClass._Dbtask.ExecuteQuery("select * from Tblcommissionrateset where id='" + id + "'  order by slno asc");


            if (Ds.Tables[0].Rows.Count > 0)
            {

                Gridmain.Rows.Clear();

                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    TxtId.Text = CommonClass._Dbtask.znllString(id);
                    dtdate.Value = _Dbtask.ZnullDatetime(Ds.Tables[0].Rows[i]["Date"]);
                    Gridmain.Rows.Add(1);
                        Gridmain.Rows[i].Cells["Clnslno"].Value = Convert.ToInt32(Ds.Tables[0].Rows[i]["slno"]);

                    Gridmain.Rows[i].Cells["Clnfrom"].Value = _Dbtask.SetintoDecimalpoint(_Dbtask.znlldoubletoobject(Ds.Tables[0].Rows[i]["fromamt"]));

                    Gridmain.Rows[i].Cells["Clnto"].Value = _Dbtask.SetintoDecimalpoint(_Dbtask.znlldoubletoobject(Ds.Tables[0].Rows[i]["Toamt"]));
                    Gridmain.Rows[i].Cells["Clnrate"].Value = _Dbtask.SetintoDecimalpoint(_Dbtask.znlldoubletoobject(Ds.Tables[0].Rows[i]["Rate"]));


                    //txtfrom.textBox1.Text = _Dbtask.SetintoDecimalpoint(CommonClass._Dbtask.znlldoubletoobject(Ds.Tables[0].Rows[0]["fromamt"]));
                    //txtto.textBox1.Text = _Dbtask.SetintoDecimalpoint(CommonClass._Dbtask.znlldoubletoobject(Ds.Tables[0].Rows[0]["Toamt"]));
                    //txtrate.textBox1.Text = _Dbtask.SetintoDecimalpoint(CommonClass._Dbtask.znlldoubletoobject(Ds.Tables[0].Rows[0]["Rate"]));

                    EditMode = true;
                }
            }
            else
            {
                clear();
            }
        }
        public void Delete()
        {
            CommonClass._Dbtask.ExecuteNonQuery("Delete from Tblcommissionrateset where id='" + _Dbtask.znllString(TxtId.Text) + "'");
        }
        private void CmdSave_Click(object sender, EventArgs e)
        {
            SAVE();
        }

        private void CmdClear_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void Gridmain_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            TextBox txt = e.Control as TextBox;
            if (txt != null)
            {
                txt.KeyPress -= new KeyPressEventHandler(OnlyNumbers_KeyPress);
                txt.KeyPress += new KeyPressEventHandler(OnlyNumbers_KeyPress);
            }
        }
        private void OnlyNumbers_KeyPress(object sender, KeyPressEventArgs e)
        {


            TextBox txt = sender as TextBox;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Ensure only one decimal point is allowed
            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
            }


            //// Allow only numbers and control keys (backspace, enter)
            //e.Handled = !decimal.TryParse(e.Text, out _);
            ////if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            ////{
            ////    e.Handled = true;
            ////}
        }
        private void Gridmain_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                rowindex = Gridmain.CurrentCell.RowIndex;
                columnindex = Gridmain.CurrentCell.ColumnIndex;
                Columnname = Gridmain.Columns[columnindex].Name.ToString();
                Gridmain.Rows[rowindex].Cells["Clnslno"].Value = rowindex + 1;
                if (Gridmain.Rows[rowindex].Cells[columnindex].ReadOnly == true)
                {
                    SendKeys.Send("{Tab}");
                        }
                if (Columnname == "Clnrate" || Columnname == "Clnfrom" || Columnname == "Clnto")
                {
                    Gridmain.BeginEdit(true);
                }

            }
            catch
            {
            }
        }

        private void cmdback_Click(object sender, EventArgs e)
        {
            RETREVE(_Dbtask.znllString((Convert.ToInt32(TxtId.Text) - 1)));
        }

        private void cmdfront_Click(object sender, EventArgs e)
        {
            RETREVE(_Dbtask.znllString((Convert.ToInt32(TxtId.Text) + 1)));
        }
    }
}
