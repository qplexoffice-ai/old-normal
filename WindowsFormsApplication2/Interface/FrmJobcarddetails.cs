using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace WindowsFormsApplication2
{
    public partial class FrmJobcarddetails : Form
    {
        public FrmJobcarddetails()
        {
            InitializeComponent();
        }
        Generalfunction _genf = new Generalfunction();
        public bool EditMode;
        DataSet Ds;
        public static string Jids = "";
        Clswork _wrk = new Clswork();
        ClsParamlist _param = new ClsParamlist();
        ClsMenusettings _menuset = new ClsMenusettings();
        DBTask _Dbtask = new DBTask();

        DBTask _dbtask = new DBTask();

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

        public void Main()
        {
                    CommonClass._job.Jid = Convert.ToInt64(TxtId.Text);

                    CommonClass._job.name = _Dbtask.znllString(txtname.Text);
                    CommonClass._job.Work = _Dbtask.znllString(combworktype.SelectedValue);
                    CommonClass._job.iqama = _Dbtask.znllString(txtiqama.Text);

                   CommonClass._job.note = _Dbtask.znllString(txtnote.textBox1.Text);
                   CommonClass._job.country = _Dbtask.znllString(combcountry.SelectedIndex);

                   CommonClass._job.countryname = _Dbtask.znllString(combcountry.Text);
                   
            
                    CommonClass._job.mobile =_Dbtask.znllString(txtmobile.textBox1.Text);
                   CommonClass._job.Whatsapp = _Dbtask.znllString(txtwhatsapp.textBox1.Text);

                   CommonClass._job.email = _Dbtask.znllString(txtemail.Text);

                   CommonClass._job.Inserjobcarddtails();

        }

        public void clear()
        {
            TxtId.Text = Generalfunction.getnextid("Jid", "Tbljobcarddetails");

                txtname.Text="";
                EditMode = false;
                txtiqama.Text="";
                txtnote.textBox1.Text="";
                txtmobile.textBox1.Text="";
                txtwhatsapp.textBox1.Text="";
                txtemail.Text = "";

                _wrk.Fillwork(combworktype);
              
               
            
            //pnlfind.Visible = false;
        }

        public bool validation()
        {
            if(_Dbtask.znllString(TxtId.Text)=="")
            {
                MessageBox.Show("Invalid entry,Refresh");
                CMDCLEAR.Focus();
                return false;

            }
            if(_Dbtask.znllString(txtname.Text)=="")
            {
                MessageBox.Show("Enter name");
                txtname.Focus();
                return false;

            }
            if (_Dbtask.znllString(txtiqama.Text) == "")
            {
                MessageBox.Show("Enter Iqama number");
                txtiqama.Focus();
                return false;

            }
            if (_Dbtask.znllString(txtmobile.textBox1.Text) == "")
            {
                MessageBox.Show("Enter Contact number");
                txtmobile.textBox1.Focus();
                return false;

            }
            if (Convert.ToInt32(combworktype.SelectedIndex) <0)
            {
                MessageBox.Show("select work category");
                combworktype.Focus();
                return false;

            }
            if (Convert.ToInt32(combcountry.SelectedIndex) < 0)
            {
                MessageBox.Show("select Nation");
                combcountry.Focus();
                return false;

            }



            return true;


        }

        public void Retrive(string iD)
        {
            Ds = CommonClass._Dbtask.ExecuteQuery("select * from Tbljobcarddetails where JID='" + iD + "'");
            _wrk.Fillwork(combworktype);
            if (Ds.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    string wrktyp = "";
                    TxtId.Text = _dbtask.znllString(Ds.Tables[0].Rows[0]["Jid"]);
                    txtname.Text = _dbtask.znllString(Ds.Tables[0].Rows[0]["name"]);
                    wrktyp = _dbtask.znllString(Ds.Tables[0].Rows[0]["work"]);
                    combworktype.SelectedValue = Convert.ToInt32(wrktyp);

                    combworktype.Text = _dbtask.znllString(_Dbtask.ExecuteScalar("select Work from tblwork where Wid='" + wrktyp + "'"));
                   
                    txtiqama.Text = _dbtask.znllString(Ds.Tables[0].Rows[0]["iqama"]);
                    txtnote.textBox1.Text = _dbtask.znllString(Ds.Tables[0].Rows[0]["note"]);
                    combcountry.SelectedIndex = Convert.ToInt32(Ds.Tables[0].Rows[0]["country"]);
                    txtmobile.textBox1.Text = _dbtask.znllString(Ds.Tables[0].Rows[0]["mobile"]);
                    txtwhatsapp.textBox1.Text = _dbtask.znllString(Ds.Tables[0].Rows[0]["Whatsapp"]);
                    txtemail.Text = _dbtask.znllString(Ds.Tables[0].Rows[0]["email"]);

                    EditMode = true;
                }
            }
            else
            {
              
                clear();

                string maxid="";
                maxid= _dbtask.znllString( CommonClass._Dbtask.ExecuteScalar("select max(jid)+1 from Tbljobcarddetails"));
                if ( Convert.ToInt32(iD) <= Convert.ToInt32( maxid) )
                {
                EditMode = true;
                TxtId.Text = iD;
                }

            }
        }

        public void Delete()
        {
            CommonClass._Dbtask.ExecuteNonQuery("Delete from Tbljobcarddetails where jid='" + _dbtask.znllString(TxtId.Text) + "'");
        }
        private void FrmJobcarddetails_Load(object sender, EventArgs e)
        {

            if (EditMode == false)
            {
                clear();
            }
            else
            {
                Retrive(_dbtask.znllString(TxtId.Text));
            }
           


           
        }
        private bool save()
        {
            if (validation() == true)
            {
                try
                {
                    if (EditMode == true)
                    {
                        Delete();
                    }
                    Main();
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
        private void cmdsave_Click(object sender, EventArgs e)
        {
            save();
        }

        private void CMDCLEAR_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void txtmobile_Leave(object sender, EventArgs e)
        {
            if(_dbtask.znllString(txtmobile.textBox1.Text)!="")
            {
              
                if(_dbtask.znllString(txtwhatsapp.textBox1.Text)!="")
                {
                
                txtwhatsapp.textBox1.Text=_dbtask.znllString(txtwhatsapp.textBox1.Text);
                }
                else
                {
                    txtwhatsapp.textBox1.Text = _dbtask.znllString(txtmobile.textBox1.Text);
                }
            }
        }

        private void FrmJobcarddetails_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void FrmJobcarddetails_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyData == Keys.F10)
            //{
            //    pnlfind.Visible = true;
            //    TXTFIND.textBox1.Text = "";
            //    TXTFIND.textBox1.Focus();
            //}
        }

        private void TXTFIND_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

            if (_dbtask.znllString(TXTFIND.textBox1.Text)!="")
            {
            if(e.KeyValue==13)
            {
                Retrive(_dbtask.znllString(TXTFIND.textBox1.Text));
                TXTFIND.textBox1.Text = "";
            }
            }

        }

        private void cmdback_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(TxtId.Text) > 0 && (Convert.ToInt32(TxtId.Text)-1) > 0)
            {
                Retrive(_dbtask.znllString((Convert.ToInt32(TxtId.Text) - 1)));
            }
        }

        private void cmdfront_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(TxtId.Text) > 0 )
            {
                Retrive(_dbtask.znllString((Convert.ToInt32(TxtId.Text) + 1)));
            }
        }

        private void cmdshow_Click(object sender, EventArgs e)
        {
            Frmjobreport _REPO = new Frmjobreport();
            _REPO.ShowDialog();
        }

        private void FrmJobcarddetails_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            //if (e.KeyData == Keys.F10)
            //{
            //    pnlfind.Visible = true;
            //    TXTFIND.textBox1.Text = "";
            //    TXTFIND.textBox1.Focus();
            //}
        }


        







    }
}
