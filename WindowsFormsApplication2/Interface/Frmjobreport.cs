using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Drawing;



namespace WindowsFormsApplication2
{
    public partial class Frmjobreport : Form
    {
        public Frmjobreport()
        {
            InitializeComponent();
        }

        
        public void clear()
        {
            chkalljob.Checked = true;
            CommonClass._works.Fillwork(combworktype); 
        }
        private void Frmjobreport_Load(object sender, EventArgs e)
        {
            clear();
        }

        private void chkalljob_CheckedChanged(object sender, EventArgs e)
        {
            if (chkalljob.Checked == true)
            {
                FrmReport.alljob = true;
            }
            else
            {
                FrmReport.alljob = false;
            }
        }


        public void show()
        {
            try
            {
                string queryr = "";

                if (chkalljob.Checked ==true)
                {
                    queryr = "(TBLWORK.WID) WHERE ";
                }
                
                if(chkalljob.Checked==false)
                {
                queryr = "( select tblwork.wid where wid ='" + CommonClass._Dbtask.znllString(combworktype.SelectedValue) + "') AND";
                }
                    Clsselectreport.RType = "JOB";
                    
            Clsselectreport.RQuery = queryr;
            CommonClass._Clreport.ShowReport(this, false);
            
            }
            catch
            {
            }
        }

        private void cmdshow_Click(object sender, EventArgs e)
        {
            show();
        }

    }
}
