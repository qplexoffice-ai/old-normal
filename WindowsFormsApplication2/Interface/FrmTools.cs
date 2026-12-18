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
    public partial class FrmTools : Form
    {
        public FrmTools()
        {
            InitializeComponent();
        }
        ClsGeneralLedger _GeneralLedger = new ClsGeneralLedger();
        ClsBusinessIssue _Businessissue = new ClsBusinessIssue();
        DBTask _dbtask = new DBTask();
        DataSet Ds;
        DataSet Ds1;
        Translator _t = new Translator();
        ClsItemMaster _item = new ClsItemMaster();

        string Stbcode;
        string Temp;
        string SelectType;
        string SelectAccount;
        int Count;
        private void cmdsave_Click(object sender, EventArgs e)
        {
           
            string Startingindex=txtstartingindex.Text;
            Ds = _dbtask.ExecuteQuery("select * from tblbusinessissue order by cast(vno as float) asc");
            for(int i=0;i<Ds.Tables[0].Rows.Count;i++)
            {
                Startingindex = (Convert.ToInt16(Startingindex) + 1).ToString();

                string Vno = Ds.Tables[0].Rows[i]["vno"].ToString();
                string Pvno = Ds.Tables[0].Rows[i]["pvno"].ToString();
                
                string IssueCode = _dbtask.ExecuteScalar("select distinct issuecode from tblbusinessissue where vno='"+Vno+"'");
                _dbtask.ExecuteNonQuery(" update tblgeneralledger set vno='" + Startingindex + "' where vtype='SI' and vno='" + Vno + "' and Refno='2' ");
                _dbtask.ExecuteNonQuery(" update tblbusinessissue set vno='" + Startingindex + "',pvno='' where issuecode='" + IssueCode + "' and vno='" + Vno + "' and pvno='"+Pvno+"' and issuetype='SI' and Ledcodecr='2'");
            }
            MessageBox.Show("Completd", CommonClass._GenF.MsgBxValue, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void FrmTools_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 27)
            {
                this.Close();
            }
        }

        private void CmdClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Cmdupdate_Click(object sender, EventArgs e)
        {
            UpdateDefaultTax();
        }
        public void ChangeLanguage()
        {
            if (ClsLanguage.IsArabic())
            {
                CommonClass._Language.FormBasedConversion(this);
                //CommonClass._Language.PanelBasedConversion(panel1);
                //CommonClass._Language.PanelBasedConversion(panel2);
                //CommonClass._Language.GridHeaderConversion(gridmain);
                CommonClass._Language.GroupBoxConvertion(grpreindexing);
                CommonClass._Language.GroupBoxConvertion(GrpTaxsettings);
            }
        }
        private void FrmTools_Load(object sender, EventArgs e)
        {
            CommonClass._ItemCategory.FillCombo(comcategory, false);
            Chkallcategory.Visible = true;
            Chkallcategory.Checked = true;
            ChangeLanguage();
        }

        public void UpdateDefaultTax()
        {
            double Old;
            double NewValue;
            if (txtexstingvat.Text != "" && txtupdatevat.Text != "")
            {
                Old = _dbtask.znullDouble(txtexstingvat.Text);
                NewValue = _dbtask.znullDouble(txtupdatevat.Text);
                CommonClass._Item.ExNonQuery("update tblitemmaster set vat ='" + NewValue + "' where vat='" + Old + "'");
                MessageBox.Show("Update");
            }

            if (txtexstingcst.Text != "" && txtupdatecst.Text != "")
            {
                Old = _dbtask.znullDouble(txtexstingcst.Text);
                NewValue = _dbtask.znullDouble(txtupdatecst.Text);
                CommonClass._Item.ExNonQuery("update tblitemmaster set cst ='" + Old + "' where cst='" + NewValue + "'");
            }

            if (txtexstingptax.Text != "" && txtupdateptax.Text != "")
            {
                Old = _dbtask.znullDouble(txtexstingptax.Text);
                NewValue = _dbtask.znullDouble(txtupdateptax.Text);
                CommonClass._Item.ExNonQuery("update tblitemmaster set purtax ='" + Old + "' where purtax='" + NewValue + "'");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Ds = _dbtask.ExecuteQuery("select * from tblitemmaster");
            for(int i=0;i<Ds.Tables[0].Rows.Count;i++)
            {
                string Itemcode = Ds.Tables[0].Rows[i]["itemcode"].ToString();
                string Itemname = Ds.Tables[0].Rows[i]["itemname"].ToString();
                string Itemid=Ds.Tables[0].Rows[i]["itemid"].ToString();
                Ds1 = _dbtask.ExecuteQuery("select * from tblitemmaster where itemcode='" + Itemcode + "'");

                if (Ds1.Tables[0].Rows.Count > 1)
                {
                    _dbtask.ExecuteNonQuery("update tblitemmaster set itemcode='" + Itemcode + "1' , itemname='" + Itemname + "1' where itemid='" + Itemid + "'");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            gridmain.Columns.Clear();
            Ds=CommonClass._Dbtask.ExecuteQuery("select bcode,itemid from tblbatch where bcode in( "+
                " select bcode from tblbatch group by bcode having count(bcode)>1) order by bcode asc" );

             gridmain.Columns.Add("clnitemid","itemid");
             gridmain.Columns.Add("clnitem","Item");
             gridmain.Columns.Add("clnbcode","Bcode");

            for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
            {
                string Bcode;
                string Itemid;
                
                Bcode = Ds.Tables[0].Rows[i]["bcode"].ToString();
                Itemid= Ds.Tables[0].Rows[i]["itemid"].ToString();

                if (Bcode == "7616100527212")
                {
                
                }

                Ds1 = _dbtask.ExecuteQuery("select * from tblbatch where itemid !='"+Itemid+"' and bcode= '"+Bcode+"'");

                if (Ds1.Tables[0].Rows.Count > 0)
                {
                    Count = gridmain.Rows.Add(1);
                    gridmain.Rows[Count].Cells["clnitemid"].Value = Itemid;
                    gridmain.Rows[Count].Cells["clnitem"].Value = CommonClass._Itemmaster.SpecificField(Itemid, "itemname");
                    gridmain.Rows[Count].Cells["clnbcode"].Value = Bcode;

                    if (ChkdeleteMultibarcode.Checked == true && Stbcode != Bcode)
                    {
                        Stbcode = Bcode;
                        _dbtask.ExecuteNonQuery("delete from tblbatch where itemid !='" + Itemid + "' and bcode= '" + Bcode + "'");
                    }

                }

            }
        }

        private void cmdupdatenew_Click(object sender, EventArgs e)
        {
            CommonClass._Paramlist.UpdateParamlist("MaxBcode", "", txtupdatebarcode.Text);
            MessageBox.Show("Update success");
        }

        private void cmdremovenottax_Click(object sender, EventArgs e)
        {
            try
            {
                _dbtask.ExecuteNonQuery("delete from tbltransactionreceipt where taxid=0");
                _dbtask.ExecuteNonQuery("delete from tblreceiptdetails where Taxrate=0");

                _dbtask.ExecuteNonQuery("delete from tblbusinessissue where taxid=0");
                _dbtask.ExecuteNonQuery("delete from tblissuedetails where Taxrate=0");

                Ds = _dbtask.ExecuteQuery("select * from tbltransactionreceipt where taxid=0");

                for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                {
                    Temp = Ds.Tables[0].Rows[i]["vno"].ToString();
                    _dbtask.ExecuteNonQuery("delete from tblinventory where ledcode=3 and vno='" + Temp + "' and purchase !=0");
                    _dbtask.ExecuteNonQuery("delete from tblgeneralledger where ledcode=3 and vno='" + Temp + "' and vtype='PI'");
                }
                _dbtask.ExecuteNonQuery("delete from tblinventory where ledcode=31");
                _dbtask.ExecuteNonQuery("delete from tblgeneralledger where ledcode=31");
                _dbtask.ExecuteNonQuery("update   tblparamlist set paramvalue=1 where paramname='SDelete'");

                MessageBox.Show("Completed");
            }
            catch
            {
            }
        }

        private void Cmdupdatesrateperc_Click(object sender, EventArgs e)
        {
            string Bcode;
            string Itemid;
            string Prate;
            string Srate;
            double Neprate;
            double Percprofit;

            Percprofit = _dbtask.znullDouble(Txtupdatesalerateperc.Text);
            if (Chkallcategory.Checked == false)
            {
                Ds = _dbtask.ExecuteQuery("select * from tblbatch where itemid in (select itemid from tblitemmaster where categoryid="+comcategory.SelectedValue+")");
            }
            else
            {
                Ds = _dbtask.ExecuteQuery("select * from tblbatch");
            }
                for(int i=0;i<Ds.Tables[0].Rows.Count;i++)
                {
                    Bcode =_dbtask.znllString(Ds.Tables[0].Rows[i]["Bcode"]);
                    Itemid = _dbtask.znllString(Ds.Tables[0].Rows[i]["itemid"]);
                    Prate = _dbtask.znllString(Ds.Tables[0].Rows[i]["prate"]);
                    Srate = _dbtask.znllString(Ds.Tables[0].Rows[i]["srate"]);
                    Srate =Convert.ToString (_dbtask.znullDouble( Prate) * Percprofit / 100);
                    Neprate = _dbtask.znullDouble(Prate) + _dbtask.znullDouble(Srate);
                    _dbtask.ExecuteScalar("update tblbatch set srate=" + Neprate + " where itemid='" + Itemid + "' and bcode='" + Bcode + "'");
                }
                MessageBox.Show("Successful");
        }

        private void Chkallcategory_CheckedChanged(object sender, EventArgs e)
        {
            if (Chkallcategory.Checked == true)
            {
                comcategory.Enabled = false;
            }
            else
            {
                comcategory.Enabled = true;
            }
        }

        private void CMDdeletetable_Click(object sender, EventArgs e)
        {
            _dbtask.ExecuteNonQuery("DROP TABLE TblTransferDetails ");
            _dbtask.ExecuteNonQuery("DROP PROCEDURE dbo.InsertTransferDetails ");
            MessageBox.Show("Completed. ");
            this.Close();
            Application.Exit();
        }

        private void CMDdoubleentry_Click(object sender, EventArgs e)
        {

            DataSet ddb; int nowmxvno = 0; DataSet dis; string oldvno = "";
            ddb = _dbtask.ExecuteQuery("SELECT vno, COUNT(vno) FROM tblbusinessissue " +
              " GROUP BY vno HAVING COUNT(vno) > 1 order by cast (vno as int ) desc");
            nowmxvno =Convert.ToInt32( _dbtask.ExecuteScalar("select max( cast (vno as int )) from tblbusinessissue where issuetype='si'"));
            
            if (ddb.Tables[0].Rows.Count>0)
            {
            
            for (int i = 0; i < ddb.Tables[0].Rows.Count; i++)
            {

                dis = _dbtask.ExecuteQuery("");

            }
            }




        }
        public void insertitem(string newid, string oldid,string IVAL)
        {

            try
            {
                string id = oldid;

                _item.SecndUnit = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "Unit2"));
                _item.UnitAmunt1 = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "UnitAmount1"));
                _item.UnitAmunt2 = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "UnitAmount2"));
                //l
                _item.ItemIdLng = Convert.ToInt64(newid);
                _item.ItemCodeStr = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "ItemCode")) + IVAL;
                _item.ItemNameStr = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "itemname")) + IVAL;

                //l
                _item.ItemnoteStr = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "Itemnote"));

                string CAT = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "CategoryId"));
                _item.CategoryIdLng = Convert.ToInt64(CAT);
                _item.DescriptionStr = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "Description"));
                _item.MRPDb = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "MRP"));


                _item.SRateDb = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "SRate"));
                _item.PRateDb = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "Prate"));
                _item.ManufacturerLng = Convert.ToInt64(CommonClass._Itemmaster.SpecificField(id, "Manufacturer"));
                //l

                _item.StatusInt = Convert.ToInt32(CommonClass._Itemmaster.SpecificField(id, "Status"));
                _item.AgentCommisionDb = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "AgentCommision"));
                _item.CoolyDb = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "cooly"));


                _item.MinStockDb = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "Minstock"));
                _item.Rack = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "rack"));
                _item.ReorderStockDb = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "reorder"));

                //l
                _item.MaximumDb = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "maximum"));
                _item.TaxSlabIdLng = Convert.ToInt64(CommonClass._Itemmaster.SpecificField(id, "slabid"));
                _item.Balance = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "Balance"));

                //l
                _item.Unit = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "Unit"));
                _item.VAT = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "VAT"));
                _item.CST = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "CST"));

                //l
                _item.Purtax = _dbtask.znlldoubletoobject(CommonClass._Itemmaster.SpecificField(id, "Purtax"));
                _item.Incs = Convert.ToInt32(CommonClass._Itemmaster.SpecificField(id, "incs"));
                _item.Incp = Convert.ToInt32(CommonClass._Itemmaster.SpecificField(id, "incp"));

                //l
                _item.ItemClass = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "itemclass"));
                _item.Sizelessname = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "Sizelessname "));
                _item.PLU = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "plu"));

                //l
                _item.Ledid = 0;
                _item.Localaungage = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "llang"));
                _item.Bunit = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "Bunit"));
                _item.Usingmechine = Convert.ToInt32(CommonClass._Itemmaster.SpecificField(id, "Usingmechine"));
                _item.rackname = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id, "rackname"));

                _item.InsertItems();

            }
            catch
            {
            }
        
        
        
        }


        public void batchfilterandset(string id)
        {

            DataSet Df;
            Df = _dbtask.ExecuteQuery("select * from tblbatch where itemid='" + id + "'");

            if (Df.Tables[0].Rows.Count > 0)
            {

                for (int i = 1; i < Df.Tables[0].Rows.Count; i++)
                {
                    string batch = "";
                    batch = _dbtask.znllString(Df.Tables[0].Rows[i]["bcode"]);
                   string oldname = "";
                   oldname = _dbtask.znllString(CommonClass._Itemmaster.SpecificField(id,"itemname"));
    
                    string newid = "";
                   newid = _dbtask.ExecuteScalar("select max(itemid)+1 from tblitemmaster");

                   insertitem(newid, id, _dbtask.znllString(i));

                   _dbtask.ExecuteNonQuery("update  tblissuedetails   set pcode='" + newid + "'     where batchid='" + batch + "' ");

                   _dbtask.ExecuteNonQuery("update  tblinventory   set pcode='" + newid + "'     where batchcode='" + batch + "' ");

                   _dbtask.ExecuteNonQuery("update  tblbatch   set itemid='" + newid + "'     where bcode='" + batch + "' ");

                   _dbtask.ExecuteNonQuery("update  tblissuedetails   set pcode='" + newid + "'     where batchid='" + batch + "' ");


                
                
                }
            }



        }




        public void Readyoneitemonebarcode()
        {
            DataSet DR;
            DR = _dbtask.ExecuteQuery("SELECT  itemid, COUNT(*) FROM tblbatch  "+
              " GROUP BY itemid HAVING COUNT(*) > 1");

            if (DR.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < DR.Tables[0].Rows.Count; i++)
                {
                    string id="";
                    id = _dbtask.znllString(DR.Tables[0].Rows[i]["ITEMID"]);

                    batchfilterandset(id);


                }
            }






        }


        private void CMDtoolredybatchitemid_Click(object sender, EventArgs e)
        {
            Readyoneitemonebarcode();


            MessageBox.Show("COMPLEATED.");
        }

        private void cmdllangautosetallitem_Click(object sender, EventArgs e)
        {
            string googlename = "";
            string itemid = "";
            string itemname = "";

            Ds = _dbtask.ExecuteQuery("select * from tblitemmaster  where llang='' ");
            for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
            {

                itemid = _dbtask.znllString(Ds.Tables[0].Rows[i]["Itemid"]);
                itemname = _dbtask.znllString(Ds.Tables[0].Rows[i]["Itemname"]);
                string f = Regex.Replace(itemname, "(?<=')(.*?)'(?=.*')", "$1");

                string newString = f.Replace("'", "");


                googlename = _t.Translate(newString.Trim(), "English", "Arabic");
                if (googlename.Length > 45)
                {
                    googlename = googlename.Substring(0, 44);
                }


                _dbtask.ExecuteNonQuery("update tblitemmaster set llang='" + googlename + "'   where itemid='" + itemid + "' ");


            }
            MessageBox.Show("Success");
        }
        


    }
}
