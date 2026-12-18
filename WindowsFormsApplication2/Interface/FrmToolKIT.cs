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
    public partial class FrmToolKIT : Form
    {
        public FrmToolKIT()
        {
            InitializeComponent();
        }
        DBTask _Dbtask = new DBTask();
        Generalfunction _Gen = new Generalfunction();
        public DataSet Ds;
        ClsCompanyCreate _ComCreate = new ClsCompanyCreate();
        NextGFuntion _Nextg = new NextGFuntion();
        private void FrmToolKIT_Load(object sender, EventArgs e)
        {

        }

        public void CompanyList()
        {
            Ds = _ComCreate.LoadCompany();
            comfromdb.Items.Clear();
            
            for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
            {
                try
                {
                    string TempLoadingCompany = Ds.Tables[0].Rows[i]["name"].ToString();
                    Generalfunction.TempCompanyname = TempLoadingCompany;
                    string Temp = _Dbtask.ExecuteScalar("select paramvalue from tblparamlist where paramname='SDelete'");

                   
                    comfromdb.Items.Add(TempLoadingCompany);
                   
                }
                catch
                {
                }
            }
        }

    }
}
