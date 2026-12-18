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
    public partial class Frmworktype : Form
    {
        public Frmworktype()
        {
            InitializeComponent();
        }
        public long wid;
        string work;
        Generalfunction _genf = new Generalfunction();
        public bool EditMode;
        public bool Isinotherwindow;


        DBTask _dbtask = new DBTask();
        DataSet Ds;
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
        public void Clear()
        {
            try
            {
                TxtId.Text = Generalfunction.getnextid("wid", "Tblwork");
                Txtwork.Text = "";
                

                EditMode = false;
                Isinotherwindow = false;
                Txtwork.Focus();
            }
            catch
            {
            }
        }
        public bool ValidationFu()
        {
            if (Txtwork.Text == "")
            {
                MessageBox.Show("Please Enter Work type", _genf.MsgBxValue, MessageBoxButtons.OK, MessageBoxIcon.Information);
                Txtwork.Focus();
                return false;
            }

            if (Txtwork.Text != "")
            {
             string   worktyp = CommonClass._Dbtask.ExecuteScalar("select work from tblwork where work='" + _dbtask.znllString(Txtwork.Text) + "'");
             if (worktyp != "" && EditMode == false)
                {
                    MessageBox.Show("Work type  Name Is Already Exist", _genf.MsgBxValue, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Txtwork.Focus();
                    return false;
                }

            }
            return true;
        }
        public void Delete()
        {
            CommonClass._Dbtask.ExecuteNonQuery("Delete from Tblwork where wid='" + _dbtask.znllString(TxtId.Text) + "'");
        }
        public void NextgInitialize()
        {
            CommonClass._works.wid = Convert.ToInt64(TxtId.Text);
            CommonClass._works.work = _dbtask.znllString(Txtwork.Text);
            CommonClass._works.Insertwork();
        }

        public void Retrive()
        {
            Ds = CommonClass._Dbtask.ExecuteQuery("select * from tblwork where wid='" + wid + "'");

            for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
            {
                TxtId.Text = wid.ToString();
                Txtwork.Text = _dbtask.znllString( Ds.Tables[0].Rows[0]["work"]);

                EditMode = true;
            }
        }

        private bool Main()
        {
            if (ValidationFu()==true)
            {
                try
                {
                    if (EditMode == true)
                    {
                        Delete();
                    }
                    NextgInitialize();
                    Clear();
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
        private void Frmworktype_Load(object sender, EventArgs e)
        {
            if (Isinotherwindow == false)
            {
                Clear();
            }
            else
            {
                Retrive();
            }
            Txtwork.Focus();
        }

        private void cmdsave_Click(object sender, EventArgs e)
        {
            Main();
        }

        private void Txtwork_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                Main();
            }
        }
    }
}
