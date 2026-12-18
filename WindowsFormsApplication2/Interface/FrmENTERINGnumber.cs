using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
namespace WindowsFormsApplication2
{
    public partial class FrmENTERINGnumber : Form
    {
        public FrmENTERINGnumber()
        {
            InitializeComponent();
        }
        public string Typetext;

        public static bool type;

        private void FrmENTERINGnumber_Load(object sender, EventArgs e)
        {
          if( TXTtyped.Text == "")
           {
               TXTtyped.Text = "";
           }

        
            TXTtyped.Focus();
            TXTtyped.Select();
            TXTtyped.Focus();
            type = true;

            if(frmsalesinvoice.popuplocation=="0")
            {
                this.StartPosition = FormStartPosition.Manual;
                this.Location = new System.Drawing.Point(20, 10);

            }

            else
            {
                this.StartPosition = FormStartPosition.Manual;
                this.Location = new System.Drawing.Point(800, 300);
            }

          
        }

        public void NUMBERENETR(Button Cmd)
        {

            if (TXTtyped.SelectionLength > 0)
                {
                    TXTtyped.Text = "";
                }
            if (CommonClass._Dbtask.znullDouble(TXTtyped.Text) == 0 && TXTtyped.Text != ".")
                {
                    TXTtyped.Text = Cmd.Text;
                }
                else
                {
                    TXTtyped.Text = TXTtyped.Text + Cmd.Text;
                }


            TXTtyped.Focus();
            TXTtyped.SelectionStart = TXTtyped.Text.Length;
            TXTtyped.SelectionLength = 0;
            
        }

        private void Cmdone_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdone);
        }

        private void Cmdtwo_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdtwo);
        }

        private void Cmdthree_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdthree);
        }

        private void Cmdfour_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdfour);
        }

        private void Cmdfive_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdfive);
        }

        private void Cmdsix_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdsix);
        }

        private void Cmdseven_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdseven);
        }

        private void Cmdeight_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdeight);
        }

        private void Cmdnine_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdnine);
        }

        private void Cmdzero_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdzero);
        }

        private void Cmdpoint_Click(object sender, EventArgs e)
        {
            NUMBERENETR(Cmdpoint);
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CmdClear_Click(object sender, EventArgs e)
        {
            clear();
        }
        public void clear()
        {


            TXTtyped.Text = "";
            TXTtyped.Focus();

            
        }

        private void cmdenetr_Click(object sender, EventArgs e)
        {
            Typetext = CommonClass._Dbtask.znllString(TXTtyped.Text);
            type = false;
            
            this.Close();
        }

        private void TXTtyped_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if(e.KeyValue==13)
            {
                Typetext = CommonClass._Dbtask.znllString(TXTtyped.Text);

                type = false;
                this.Close();
            }

            if (e.KeyValue == 27)
            {
                type = false;
                this.Close();
            }
        }

        private void TXTtyped_TextChanged(object sender, EventArgs e)
        {

            string result = Regex.Replace(CommonClass._Dbtask.znllString(TXTtyped.Text), "[A-Za-z]", "");

            TXTtyped.Text = result;

            TXTtyped.SelectionStart = TXTtyped.Text.Length;
            TXTtyped.SelectionLength = 0;


        }

        private void cmdbackspace_Click(object sender, EventArgs e)
        {
            string texted = "";
            texted = CommonClass._Dbtask.znllString(TXTtyped.Text);

            if (texted.Length > 0)
            {
                TXTtyped.Text =CommonClass._Dbtask.znllString( texted.Substring(0, (texted.Length - 1)));
            }
        }



    }
}
