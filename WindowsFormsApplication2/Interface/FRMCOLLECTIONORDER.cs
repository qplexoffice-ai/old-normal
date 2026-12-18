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
    public partial class FRMCOLLECTIONORDER : Form
    {
        public FRMCOLLECTIONORDER()
        {
            InitializeComponent();
        }
        Clscollectionprint _print = new Clscollectionprint();
        ClsOdercollection _oder = new ClsOdercollection();
        DBTask _dbtask = new DBTask();
        Clscollectiondetails _collctn = new Clscollectiondetails();
        DataSet Ds;
        DataSet DD; public bool Isinotherwindow = false;
        Clscommisionrateset _rate = new Clscommisionrateset();
        ClSCURRENCY _CRRNC = new ClSCURRENCY();   
        ClsAccountLedger _ledger = new ClsAccountLedger();
        public int selectedRow;
        public int rowindex;
        public int columnindex;
        public string Columnname;
        public bool EditMode = false;
        DBTask _Dbtask = new DBTask();
     public   double SoudhiToINR = 0;
     public double Nindian = 0;  
        public double Nksaamt=0;
        public double Nconvert = 0;

        public double Nmaxamt = 0;
        public double Nprofit = 0;
        double INR = 0; double SARUSD = 0;
        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, System.Windows.Forms.Keys keyData)
        {

            if (this.ActiveControl != null)//TxtProduct,Txtqty,TxtAmt,panel2/*
            {


                if (this.ActiveControl.Name != "gri" || this.ActiveControl.Name != "pnlbill")
                {
                    if (msg.WParam.ToInt32() == (int)Keys.Enter)
                    {
                        SendKeys.Send("{Tab}");
                        return true;
                    }
                    if (uscLedgershow1.Visible == true)
                    {
                        if (msg.WParam.ToInt32() == (int)Keys.Down)
                        {
                            return true;
                        }
                        if (msg.WParam.ToInt32() == (int)Keys.Up)
                        {
                            return true;

                        }
                    }
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);

        }



        private void FRMCOLLECTIONORDER_Load(object sender, EventArgs e)
        {

          
           // double USD = 0;
           //INR = _CRRNC.ConvertCurrency();
           //SARUSD = _CRRNC.GETSAR();
           //SoudhiToINR = _dbtask.znlldoubletoobject(_dbtask.SetintoDecimalpoint((INR / SARUSD)));

            if (Isinotherwindow == false)
            {
                SoudhiToINR = _dbtask.znlldoubletoobject((CommonClass._Paramlist.GetParamvalue("TodaySAR")));
                txttodaysar.textBox1.Text = "";

               txttodaysar.textBox1.Text = _dbtask.znllString(SoudhiToINR);



                clear();
                SoudhiToINR = _dbtask.znlldoubletoobject((CommonClass._Paramlist.GetParamvalue("TodaySAR")));

            }
            else
            {
                if (txtvno.Text != "")
                {

                    string Issuecode = _dbtask.znllString(txtvno.Text);

                    Getprevious(Issuecode);

                    uscLedgershow1.Visible = false;
                    
                }
            }
            
            
           


        }



        public void MAIN()
            {
            if(Checking()==true)
            {
                if(Rowvalidation()==true)
                {
                    if(EditMode==true)
                    {
                        Delete();
                    }

                    insertdetails();
                    if(ChkPrintWileSaving.Checked==true)
                    {
                        print();
                    }
                    clear();
                }
            }
        }

        public void Delete()
        {
            _dbtask.ExecuteNonQuery("delete from Tblodercollection where vno='"+_dbtask.znllString(txtvno.Text)+"' ");



            _dbtask.ExecuteNonQuery("delete from Tblcollectiondetails where vno='" + _dbtask.znllString(txtvno.Text) + "' ");

        }

        public void clear()
        {
            EditMode = false;
            CommonClass._Gen.FillActivePrinter(ComPrintSheme);
            txtvno.Text = Generalfunction.getnextid("vno", "Tblodercollection");
            txtKSA.textBox1.Text = "";
            tXTindian.textBox1.Text = "";
            totprofit.textBox1.Text = "";
            gridmain.Rows.Clear();
            LBLTODAYSAR.Text = "";
            LBLTODAYSAR.Text = "Today SAR : " + _dbtask.znllString(SoudhiToINR);
            txtfind.textBox1.Text = "";
            uscLedgershow1.Visible = false;
           

        }


        public void Getprevious(string vno)
        {

            uscLedgershow1.Visible = false;
            try
            {
                Ds = _Dbtask.ExecuteQuery("SELECT * from Tblodercollection where vno = '" + vno + "'");

                if (Ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                    {
                        txtvno.Text = _dbtask.znllString(Ds.Tables[0].Rows[i]["vno"]);
                        dtdate.Value = _dbtask.ZnullDatetime(Ds.Tables[0].Rows[i]["Date"]);
                        LBLTODAYSAR.Text = "";
                        LBLTODAYSAR.Text = _dbtask.znllString(Ds.Tables[0].Rows[i]["SARrate"]);
                        EditMode = true;

                        DD = _Dbtask.ExecuteQuery("SELECT * from Tblcollectiondetails where vno = '" + vno + "' order by slno asc");

                        if (DD.Tables[0].Rows.Count > 0)
                        {
                            for (int j = 0; j < DD.Tables[0].Rows.Count; j++)
                            {
                                gridmain.Rows.Add(1);
                                    string Client = ""; string FAX = ""; double SKSAamt = 0; double SConvertamt = 0;  string Homeid = "";
                                double SINR = 0; double SINRamt = 0;
                                Homeid = _dbtask.znllString(DD.Tables[0].Rows[j]["Homeid"]);
                                Client = _dbtask.znllString(DD.Tables[0].Rows[j]["Client"]);
                                FAX = _dbtask.znllString(DD.Tables[0].Rows[j]["FAX"]);

                                SKSAamt = _dbtask.znlldoubletoobject(DD.Tables[0].Rows[j]["SKSAamt"]);
                                SConvertamt = _dbtask.znlldoubletoobject(DD.Tables[0].Rows[j]["SConvertamt"]);
                                SINR = _dbtask.znlldoubletoobject(DD.Tables[0].Rows[j]["SINRvalue"]);
                                SoudhiToINR =_dbtask.znlldoubletoobject( SINR);
                                SINRamt = _dbtask.znlldoubletoobject(DD.Tables[0].Rows[j]["SINRamt"]);

                                gridmain.Rows[j].Cells["Clnslno"].Value = Convert.ToInt32(DD.Tables[0].Rows[j]["slno"]);
                                gridmain.Rows[j].Cells["Clnhome"].Tag = Homeid;

                                gridmain.Rows[j].Cells["Clnhome"].Value = _ledger.GetspecifField("lname", Homeid);
                                gridmain.Rows[j].Cells["Clnclient"].Tag = Client;
                                gridmain.Rows[j].Cells["Clnclient"].Value = _ledger.GetspecifField("lname", Client);
                                gridmain.Rows[j].Cells["clnfax"].Value = FAX;
                                gridmain.Rows[j].Cells["Clnamtksa"].Value = _dbtask.SetintoDecimalpoint(SKSAamt);
                                Nksaamt =_dbtask.znlldoubletoobject( _dbtask.SetintoDecimalpoint(SKSAamt));
                                gridmain.Rows[j].Cells["clnconversion"].Value = _dbtask.SetintoDecimalpoint(SConvertamt);
                                
                                Nconvert =_dbtask.znlldoubletoobject( _dbtask.SetintoDecimalpoint(SConvertamt));


                                gridmain.Rows[j].Cells["clnINR"].Tag = _dbtask.SetintoDecimalpoint(SINR);
                                gridmain.Rows[j].Cells["clnINR"].Value = _dbtask.SetintoDecimalpoint(SINRamt);
                                Nindian = _dbtask.znlldoubletoobject(_dbtask.SetintoDecimalpoint(SINRamt));
                                
                                SoudhiToINR =_dbtask.znlldoubletoobject( _dbtask.SetintoDecimalpoint(SINR));
                                rowindex = j;
                                CashCalculation();



                            }
                        }




                    }

                    Tottalcalculation();


                }
                else
                {
                    clear();
                }




            }
            catch
            {

            }




        }

        public void insertdetails()
        {
            

            for (int i = 0; i < gridmain.Rows.Count; i++)
            {
                if (_dbtask.znllString(gridmain.Rows[i].Tag )!="")
                {
                    if (_dbtask.znllString(gridmain.Rows[i].Tag) == "1")
                    {


                        string Client = ""; string FAX = ""; double SKSAamt = 0; double SConvertamt = 0; double SProfit = 0; string Homeid = "";
                        double SINRvalue = 0; double SINRamt = 0;
                        Homeid = _dbtask.znllString(gridmain.Rows[i].Cells["Clnhome"].Tag);
                        Client = _dbtask.znllString(gridmain.Rows[i].Cells["Clnclient"].Tag);
                        FAX = _dbtask.znllString(gridmain.Rows[i].Cells["clnfax"].Value);

                        SKSAamt = _dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["Clnamtksa"].Value);
                        SConvertamt = _dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["clnconversion"].Value);
                        SProfit = _dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["Clnprofit"].Value);
                        SINRvalue = _dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["ClnINR"].Tag);
                        SINRamt = _dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["ClnINR"].Value);
                        _collctn.slno = Convert.ToInt64(gridmain.Rows[i].Cells["clnslno"].Value);
                        _collctn.Homeid = Homeid;
                        _collctn.Client = Client;
                        _collctn.FAX = FAX;
                        _collctn.SKSAamt = SKSAamt;
                        _collctn.SConvertamt = SConvertamt;
                        _collctn.SProfit = SProfit;
                        _collctn.vno = _dbtask.znllString(txtvno.Text);
                        _collctn.Date = _dbtask.ZnullDatetime(dtdate.Value);
                        _collctn.SINRvalue = SINRvalue;


                        _collctn.SINRamt = SINRamt;


                        _collctn.Insertcollectiondetails();




                    
                    
                    }
                }
            }



            insertodermain();


        }

        public void insertodermain()
        {
            _oder.vno = Convert.ToInt64(txtvno.Text);
            _oder.Date = _dbtask.ZnullDatetime(dtdate.Value);
            _oder.KSAamt = _dbtask.znlldoubletoobject(tXTindian.textBox1.Text);
            _oder.Convertamt = _dbtask.znlldoubletoobject(txtKSA.textBox1.Text);
            _oder.Profit = _dbtask.znlldoubletoobject(totprofit.textBox1.Text);
            _oder.SARrate = _dbtask.znllString(LBLTODAYSAR.Text);

            _oder.Insertodercollection();
        }


        public bool Checking()
        {
            if(_dbtask.znllString( txtvno.Text)=="")
            {
                MessageBox.Show("Voucher number is empty!");
                return false;

            }
            if(_dbtask.znlldoubletoobject(tXTindian.textBox1.Text)<=0)
            {
                MessageBox.Show("Total KSA amount is Zero.");
                return false;
            }

            if (_dbtask.znlldoubletoobject(txtKSA.textBox1.Text) <= 0)
            {
                MessageBox.Show("Total KSA amount is Zero.");
                return false;
            }
            return true;

        }
        public bool Rowvalidation()
        {
            try
            {
                for (int i = 0; i < gridmain.Rows.Count; i++)
                {
                    if (gridmain.Rows[i].Cells["Clnhome"].Tag == null || _dbtask.znllString(gridmain.Rows[i].Cells["Clnhome"].Tag)=="")
                    {
                        if (_dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["Clnamtksa"].Value) > 0 && _dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["clnconversion"].Value) > 0)
                        {
                            gridmain.Rows[i].Tag = -1;
                            MessageBox.Show("Select a home customer - Line :" + (i).ToString());
                        }
                        else
                        {
                            gridmain.Rows[i].Tag = -1;
                        }
                    }
                    if (gridmain.Rows[i].Cells["Clnclient"].Tag == null || _dbtask.znllString(gridmain.Rows[i].Cells["Clnclient"].Tag) == "")
                    {

                        if (_dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["Clnamtksa"].Value) > 0 && _dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["clnconversion"].Value) > 0)
                        {
                            gridmain.Rows[i].Tag = -1;
                            MessageBox.Show("Select a Client customer - Line :" + (i).ToString());
                        }
                        else
                        {
                            gridmain.Rows[i].Tag = -1;
                        }



                    }
                    if (_dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["Clnamtksa"].Value) <= 0 || _dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["clnconversion"].Value) <= 0)
                    {

                        if (gridmain.Rows[i].Cells["Clnclient"].Tag != null || _dbtask.znllString(gridmain.Rows[i].Cells["Clnclient"].Tag) != "")
                        {
                            gridmain.Rows[i].Tag = -1;
                            MessageBox.Show("Check Amount - Line :" + (i).ToString());
                        }
                        else
                        {
                            gridmain.Rows[i].Tag = -1;
                        }
                        //if (gridmain.Rows[i].Cells["Clnhome"].Tag == null || _dbtask.znllString(gridmain.Rows[i].Cells["Clnhome"].Tag) == "")
                        //{
                        //    gridmain.Rows[i].Tag = -1;
                        //    MessageBox.Show("Check Amount - Line :" + (i).ToString());
                        //}
                        //else
                        //{
                        //    gridmain.Rows[i].Tag = -1;
                        //}

                    }
                    if (_dbtask.znllString(gridmain.Rows[i].Cells["Clnhome"].Tag) != "" && _dbtask.znllString(gridmain.Rows[i].Cells["Clnclient"].Tag)!= "")
                    {
                        if (_dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["Clnamtksa"].Value) >0 && _dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["clnconversion"].Value) > 0)
                        {
                            gridmain.Rows[i].Tag = 1;
                            gridmain.Rows[i].DefaultCellStyle.BackColor = default(Color);
                        }
                        
                    }
                }
                
            }
            catch
            {

            }


            return true;

        }



        //private void gridmain_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        //{
        //    TextBox txt = e.Control as TextBox;

        //    txt.PreviewKeyDown -= new PreviewKeyDownEventHandler(txt_PreviewKeyDown);
        //    txt.PreviewKeyDown += new PreviewKeyDownEventHandler(txt_PreviewKeyDown);

        //    txt.KeyPress -= new KeyPressEventHandler(txt_KeyPress);
        //    txt.KeyPress += new KeyPressEventHandler(txt_KeyPress);

        //    txt.TextChanged -= new EventHandler(txt_TextChanged);
        //    txt.TextChanged += new EventHandler(txt_TextChanged);
        //}

        void txt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Columnname == "Clnamtksa"||Columnname == "clnINR"||Columnname == "clnconversion"||Columnname == "Clnprofit")
            {
                Generalfunction.allowNumeric(sender, e, false);
            }
        }
        public void LedgerIntoMainGrids()
        {
            if (uscLedgershow1.GridProductShow.SelectedRows.Count > 0)
            {
                int SubSelectRow = uscLedgershow1.GridProductShow.SelectedRows[0].Index;
                if (uscLedgershow1.GridProductShow.Rows[SubSelectRow].Cells[0].Value != null && uscLedgershow1.Visible == true)
                {

                    if (Columnname == "Clnhome" )
                    {
                        gridmain.Rows[rowindex].Cells["Clnhome"].Value =_dbtask.znllString( uscLedgershow1.GridProductShow.Rows[SubSelectRow].Cells["name"].Value);
                        gridmain.Rows[rowindex].Cells["Clnhome"].Tag =_dbtask.znllString( uscLedgershow1.GridProductShow.Rows[SubSelectRow].Cells["lid"].Value);
                        gridmain.Rows[rowindex].Cells["Clnmobhome"].Value = _dbtask.znllString(uscLedgershow1.GridProductShow.Rows[SubSelectRow].Cells["Mobile"].Value);
                    
                    
                    }

                    if ( Columnname == "Clnclient")
                    {
                        gridmain.Rows[rowindex].Cells["Clnclient"].Value =_dbtask.znllString( uscLedgershow1.GridProductShow.Rows[SubSelectRow].Cells["name"].Value);
                        gridmain.Rows[rowindex].Cells["Clnclient"].Tag =_dbtask.znllString( uscLedgershow1.GridProductShow.Rows[SubSelectRow].Cells["lid"].Value);
                        gridmain.Rows[rowindex].Cells["Clnmobksa"].Value = _dbtask.znllString(uscLedgershow1.GridProductShow.Rows[SubSelectRow].Cells["Mobile"].Value);
                    
                    }
                    gridmain.Rows[rowindex].Cells["Clninr"].Tag = _dbtask.znllString(_dbtask.SetintoDecimalpoint((SoudhiToINR)));
                    
                    uscLedgershow1.Visible = false;
                    gridmain.NotifyCurrentCellDirty(false);
                
                
                
                }
            }
        }
        void txt_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (Columnname == "Clnhome" || Columnname == "Clnclient")
            {
                if (e.KeyValue != 13)
                {
                    CommonClass._Ingrid.RowUpDownSelect(e.KeyValue, uscLedgershow1.GridProductShow, selectedRow, uscLedgershow1, gridmain);
                }
            }
            if (e.KeyValue == 13)
            {
                LedgerIntoMainGrids();
            }
            

        }
        void txt_TextChanged(object sender, EventArgs e)
        {
            uscLedgershow1.Passingusercontrole(gridmain, "clnINR", rowindex, columnindex, uscLedgershow1);
       
            gridmain.Rows[rowindex].Cells[Columnname].Value = (sender as TextBox).Text;


            CommonClass.temp = _Dbtask.znllString(gridmain.Rows[rowindex].Cells[Columnname].Value);
            if (Columnname == "Clnhome")
            {
                uscLedgershow1.collection = true;


                uscLedgershow1.lblstock.Visible = false;
                uscLedgershow1.lblstocklabel.Visible = false;
                uscLedgershow1.label1.Visible = false;

                uscLedgershow1.home = true;
                CommonClass._Ingrid.LedgerGridShow(uscLedgershow1, " where  (      lname like N'%" + CommonClass.temp + "%' or mobile like N'%" + CommonClass.temp + "%') and header='1'     ", uscLedgershow1.GridProductShow, "0", 0);
                    
                    Rectangle tempRect = gridmain.GetCellDisplayRectangle(gridmain.CurrentCell.ColumnIndex, gridmain.CurrentCell.RowIndex, false);
                    if (tempRect.Top > 180)
                    {
                        CommonClass._Ingrid.ProductGridShowLocationSett(uscLedgershow1, tempRect.Left, 0);
                    }
                    else
                    {
                        CommonClass._Ingrid.ProductGridShowLocationSett(uscLedgershow1, tempRect.Left, tempRect.Top + tempRect.Height - 9);
                    }
                   
               
            }

            if (Columnname == "Clnclient")
            {
                uscLedgershow1.collection = true;
                uscLedgershow1.home = false;
                CommonClass._Ingrid.LedgerGridShow(uscLedgershow1, " where  (  lname like N'%" + CommonClass.temp + "%'    or mobile like N'%" + CommonClass.temp + "%')   and  header='2'     ", uscLedgershow1.GridProductShow, "0", 0);

                Rectangle tempRect = gridmain.GetCellDisplayRectangle(gridmain.CurrentCell.ColumnIndex, gridmain.CurrentCell.RowIndex, false);
                if (tempRect.Top > 180)
                {
                    CommonClass._Ingrid.ProductGridShowLocationSett(uscLedgershow1, tempRect.Left, 0);
                }
                else
                {
                    CommonClass._Ingrid.ProductGridShowLocationSett(uscLedgershow1, tempRect.Left, tempRect.Top + tempRect.Height - 9);
                }


            }

            if (Columnname == "ClnINR")
            {
                Nksaamt = 0;
                //Nksaamt = _dbtask.znlldoubletoobject(gridmain.Rows[rowindex].Cells["Clnamtksa"].Value);
                Nindian = _dbtask.znlldoubletoobject(gridmain.Rows[rowindex].Cells["ClnINR"].Value);
                
                Nconvert = 0;
                Nconvert = _rate.getcommission(Nindian);


                Nmaxamt = 0;
                Nmaxamt = _rate.getcommissionMaxamt(Nindian);

                Nconvert = ((Nindian * Nconvert) / Nmaxamt);

                gridmain.Rows[rowindex].Cells["clnconversion"].Value = Nconvert;
                gridmain.Rows[rowindex].Cells["Clnamtksa"].Value = _dbtask.SetintoDecimalpoint(returnINRVALUE(Nindian));
                Nksaamt = _dbtask.znlldoubletoobject(gridmain.Rows[rowindex].Cells["Clnamtksa"].Value);
                CashCalculation();
                Tottalcalculation(); 
            
            
            }
          

        }
        public double returnINRVALUE(double Kinr)
        {
            double CONVERTVALUE = 0;

            CONVERTVALUE = (Kinr / SoudhiToINR);
            return CONVERTVALUE;


        }



      
        public void CashCalculation()
        {
            try
            {
                if (_dbtask.znllString(gridmain.Rows[rowindex].Cells["Clnhome"].Tag) != "" && _dbtask.znllString(gridmain.Rows[rowindex].Cells["Clnclient"].Tag) != "")
                        {
                    gridmain.Rows[rowindex].Cells["ClnINR"].Value = _Dbtask.SetintoDecimalpointStock(Nindian);
                    gridmain.Rows[rowindex].Cells["Clnamtksa"].Value = _Dbtask.SetintoDecimalpointStock(Nksaamt);
                    gridmain.Rows[rowindex].Cells["clnconversion"].Value = _Dbtask.SetintoDecimalpointStock(Nconvert);





                    gridmain.Rows[rowindex].Cells["clnprofit"].Value = _Dbtask.SetintoDecimalpointStock(Nconvert - Nksaamt);
                    

                
                }


            }
            catch
            {
            }
        }


        public void Tottalcalculation()
        {
            try
            {
                Nindian = 0;
                Nksaamt = 0;
                Nprofit = 0;

                for (int i = 0; i < gridmain.Rows.Count; i++) 
                {
                    if (_dbtask.znllString(gridmain.Rows[i].Cells["Clnhome"].Tag) != "" && _dbtask.znllString(gridmain.Rows[i].Cells["Clnclient"].Tag) != "")
                    {
                        if (_dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["clnprofit"].Value) > 0)
                        {
                            Nindian = Nindian + _Dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["ClnINR"].Value);
                            Nksaamt = Nksaamt + _Dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["Clnamtksa"].Value);
                            Nprofit = Nprofit + _Dbtask.znlldoubletoobject(gridmain.Rows[i].Cells["clnprofit"].Value);

                        }
                    }
                }


                tXTindian.textBox1.Text =_dbtask.znllString( _dbtask.SetintoDecimalpoint(Nindian));
                txtKSA.textBox1.Text = _dbtask.znllString(_dbtask.SetintoDecimalpoint(Nksaamt));
                totprofit.textBox1.Text = _dbtask.znllString(_dbtask.SetintoDecimalpoint(Nprofit));



            }
            catch
            { 
            }
        }


        private void cmdsave_Click(object sender, EventArgs e)
        {
            MAIN();
        }

        private void gridmain_EditingControlShowing_1(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            TextBox txt = e.Control as TextBox;

            txt.PreviewKeyDown -= new PreviewKeyDownEventHandler(txt_PreviewKeyDown);
            txt.PreviewKeyDown += new PreviewKeyDownEventHandler(txt_PreviewKeyDown);

            txt.KeyPress -= new KeyPressEventHandler(txt_KeyPress);
            txt.KeyPress += new KeyPressEventHandler(txt_KeyPress);

            txt.TextChanged -= new EventHandler(txt_TextChanged);
            txt.TextChanged += new EventHandler(txt_TextChanged);
        }

        private void gridmain_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gridmain_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                rowindex = gridmain.CurrentCell.RowIndex;
                columnindex = gridmain.CurrentCell.ColumnIndex;
                Columnname = gridmain.Columns[columnindex].Name.ToString();
                gridmain.Rows[rowindex].Cells["clnslno"].Value = rowindex + 1;
                if (gridmain.Rows[rowindex].Cells[columnindex].ReadOnly == true)
                {
                    SendKeys.Send("{Tab}");
                }
                if (Columnname == "Clnamtksa" || Columnname == "clnINR" || Columnname == "clnconversion" || Columnname == "Clnprofit")
                {
                    gridmain.BeginEdit(true);
                }

            }
            catch
            {
            }
        }

        private void gridmain_CellLeave(object sender, DataGridViewCellEventArgs e)
            {
            if (Columnname == "Clnamtksa")
            {
                double Indian = Convert.ToDouble(gridmain.Rows[selectedRow].Cells["ClnINR"].Value);
                gridmain.Rows[selectedRow].Cells["ClnINR"].Value = _Dbtask.SetintoDecimalpoint(Indian);


            }
            if (Columnname == "Clnhome" )
            {
                if (_Dbtask.znllString(gridmain.Rows[rowindex].Cells["Clnhome"].Tag) != "")
                {
                    uscLedgershow1.Visible = false;
                }
            }
            if ( Columnname == "Clnclient")
            {
                if (_Dbtask.znllString(gridmain.Rows[rowindex].Cells["Clnclient"].Tag) != "")
                {
                    uscLedgershow1.Visible = false;
                }

            }



        }

        private void gridmain_DoubleClick(object sender, EventArgs e)
        {




            if (Columnname == "Clnhome" || Columnname == "Clnclient")
            {

                uscLedgershow1.Visible = false;
                frmcreateledger _form = new frmcreateledger();
                _form.EditMode = true;
                _form.Isinotherwindow = true;

                if (_Dbtask.znllString(gridmain.Rows[rowindex].Cells["Clnhome"].Tag) != "")
                {
                    
                    if (Columnname == "Clnhome")
                    {
                        _form.Ledid = Convert.ToInt64(gridmain.Rows[rowindex].Cells["Clnhome"].Tag);

                    }
                }
                if (_Dbtask.znllString(gridmain.Rows[rowindex].Cells["Clnclient"].Tag) != "")
                {
                    if (Columnname == "Clnclient")
                    {
                        _form.Ledid = Convert.ToInt64(gridmain.Rows[rowindex].Cells["Clnclient"].Tag);

                    }
                }
                    _form.ShowDialog();
                    gridmain.CurrentCell = gridmain.Rows[rowindex].Cells[0];
                    uscLedgershow1.Visible = false;
                
            }
        }

        private void CmdBack_Click(object sender, EventArgs e)
        {
            Getprevious((Convert.ToInt32(txtvno.Text) - 1).ToString());
        }

        private void CmdForward_Click(object sender, EventArgs e)
        {
            Getprevious((Convert.ToInt32(txtvno.Text) + 1).ToString());
        }
        public void DeleteRow()
        {
            try
            {
                int selectedIndex = gridmain.CurrentCell.RowIndex;
                if (selectedIndex > -1)
                {
                    gridmain.Rows.RemoveAt(selectedIndex);
                    Tottalcalculation();
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Unable to remove selected row at this time");
            }
        }
        private void cmddeleterows_Click(object sender, EventArgs e)
        {
            DeleteRow();
        }

        private void cmdclear_Click(object sender, EventArgs e)
        {
            clear();
        }

        public void print()
        {
            _print.TimeStr = _dbtask.znllString(dtdate.Value.ToString("dd-MM-yyyy"));
            _print.Billno = _dbtask.znllString(txtvno.Text);
            _print.FormType = "Collection Order";

            _print.sar = _dbtask.znllString(LBLTODAYSAR.Text);
            Clscollectionprint.SelPrint = ComPrintSheme.Text;


            _print.suminr = _dbtask.znlldoubletoobject(tXTindian.textBox1.Text);
            _print.sumksa = _dbtask.znlldoubletoobject(txtKSA.textBox1.Text);
            _print.sumprofit = _dbtask.znlldoubletoobject(totprofit.textBox1.Text);
            _print.PrintInvoice(gridmain); 
        }


        private void cmdprint_Click(object sender, EventArgs e)
        {
            print();
                
              

        }

        private void txtfind_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if(e.KeyValue==13)
            {
                if(_dbtask.znllString(txtfind.textBox1.Text)!="")
                {
                    Getprevious(_dbtask.znllString(txtfind.textBox1.Text));
                }

            }
        }

        private void txttodaysar_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if(e.KeyValue==13)
            {
                if (_dbtask.znlldoubletoobject(txttodaysar.textBox1.Text) > 0)
                {
                    _dbtask.ExecuteNonQuery("update tblparamlist set paramvalue ='" + _dbtask.znllString(txttodaysar.textBox1.Text) + "'  where paramname='TodaySAR'");

                    SoudhiToINR = _dbtask.znlldoubletoobject((CommonClass._Paramlist.GetParamvalue("TodaySAR")));

                    txttodaysar.textBox1.Text = _dbtask.znllString( _dbtask.SetintoDecimalpoint(  SoudhiToINR));
                    MessageBox.Show("SAR value updated.");
                
                }
                else
                {
                    SoudhiToINR = _dbtask.znlldoubletoobject((CommonClass._Paramlist.GetParamvalue("TodaySAR")));

                    txttodaysar.textBox1.Text = _dbtask.znllString(_dbtask.SetintoDecimalpoint( SoudhiToINR));
                
                }

                
            }
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
