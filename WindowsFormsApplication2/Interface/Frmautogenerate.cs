using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZatcaIntegrationSDK;
using ZatcaIntegrationSDK.HelperContracts;
using ZatcaIntegrationSDK.APIHelper;
using System.IO;
using ClosedXML.Excel;
using System.Windows.Forms;

namespace WindowsFormsApplication2
{
    public partial class Frmautogenerate : Form
    {
        public Frmautogenerate()
        {
            InitializeComponent();
        }
        private Mode mode { get; set; }
        DBTask _dbtask = new DBTask();
        ClsCompanyMaster _company = new ClsCompanyMaster();
        private void btn_csr_save_Click(object sender, EventArgs e)
        {
            //if (FuGenerate() == true)
            //{
            main();
            //}
        }

        private void btn_privatekey_save_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.Filter = "csr files (*.pem)|*.pem";
                saveFileDialog1.FileName = "key.pem";
                DialogResult result = saveFileDialog1.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string filename = saveFileDialog1.FileName;
                    string privatekey = txt_privatekey.Text.Trim().Replace("-----BEGIN EC PRIVATE KEY-----", "").Replace(Environment.NewLine, "").Replace("-----END EC PRIVATE KEY-----", "");
                    File.WriteAllText(filename, privatekey);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.ToString());
            }
        }

        private void btn_publickey_save_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.Filter = "cert files (*.pem)|*.pem";
                saveFileDialog1.FileName = "cert.pem";
                DialogResult result = saveFileDialog1.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string filename = saveFileDialog1.FileName;
                    string publickey = txt_publickey.Text.Trim();
                    File.WriteAllText(filename, publickey);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.ToString());
            }
        }

        private void btn_secretkey_save_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog1.Filter = "secretkey files (*.txt)|*.txt";
                saveFileDialog1.FileName = "secret.txt";
                DialogResult result = saveFileDialog1.ShowDialog();

                if (result == DialogResult.OK)
                {
                    string filename = saveFileDialog1.FileName;
                    string secretkey = txt_secret.Text;
                    File.WriteAllText(filename, secretkey);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.ToString());
            }
        }


        public void generatecsidcode()
        {
            Invoice inv = new Invoice();

            inv.ID = "INV00002"; // مثال SME00010

            inv.IssueDate = DateTime.Now.ToString("yyyy-MM-dd");
            // inv.IssueTime = DateTime.Now.ToString ("HH:mm:ss"); // "09:32:40"
            inv.IssueTime = DateTime.Now.ToString("HH:mm:ss");
            inv.DocumentCurrencyCode = "SAR";
            inv.TaxCurrencyCode = "SAR";
            if (inv.invoiceTypeCode.id == 383 || inv.invoiceTypeCode.id == 381)
            {
                // فى حالة ان اشعار دائن او مدين فقط هانكتب رقم الفاتورة اللى اصدرنا الاشعار ليها
                //If it is a credit or debit note only, we will write the invoice number for which we issued the note(Sr)
                InvoiceDocumentReference invoiceDocumentReference = new InvoiceDocumentReference();
                invoiceDocumentReference.ID = "Invoice Number: 354; Invoice Issue Date: 2021-02-10"; // اجبارى
                inv.billingReference.invoiceDocumentReferences.Add(invoiceDocumentReference);
            }
            //Add Previuos Hash
            inv.AdditionalDocumentReferencePIH.EmbeddedDocumentBinaryObject = "NWZlY2ViNjZmZmM4NmYzOGQ5NTI3ODZjNmQ2OTZjNzljMmRiYzIzOWRkNGU5MWI0NjcyOWQ3M2EyN2ZiNTdlOQ==";

            //Icreament Add 
            inv.AdditionalDocumentReferenceICV.UUID = 123;
            PaymentMeans paymentMeans = new PaymentMeans();
            paymentMeans.PaymentMeansCode = "10";
            paymentMeans.InstructionNote = "Payment Notes";
            inv.paymentmeans.Add(paymentMeans);
            // بيانات البائع 
            inv.SupplierParty.partyIdentification.ID = "4031079083"; //هنا رقم السجل التجارى للشركة  COMPANY cOMMERCIAL REG NUMBER Crn no
            inv.SupplierParty.partyIdentification.schemeID = "4031079083"; //Same
            inv.SupplierParty.postalAddress.StreetName = "Badr ibn Sultan ibn Abdulaziz saud"; // اجبارى
            inv.SupplierParty.postalAddress.AdditionalStreetName = "Ash Shamiya Al Jadid Dist"; // اختيارى
            inv.SupplierParty.postalAddress.BuildingNumber = "6661"; // اجبارى رقم المبنى
            inv.SupplierParty.postalAddress.PlotIdentification = "3049";//Secondary no in address form
            inv.SupplierParty.postalAddress.CityName = "Makkah";// "taif";
            inv.SupplierParty.postalAddress.PostalZone = "24567"; // الرقم البريدي
            inv.SupplierParty.postalAddress.CountrySubentity = "Makkah"; // اسم المحافظة او المدينة مثال (مكة) اختيارى
            inv.SupplierParty.postalAddress.CitySubdivisionName = "Ash Shamiya Al Jadid Dist";//Disctrict // اسم المنطقة او الحى 
            inv.SupplierParty.postalAddress.country.IdentificationCode = "SA";
            inv.SupplierParty.partyLegalEntity.RegistrationName = "استديو معن للتصوير الفوتوغرافي"; // "شركة الصناعات الغذائية المتحده"; // اسم الشركة المسجل فى الهيئة
            inv.SupplierParty.partyTaxScheme.CompanyID = "301053197100003";// "300518376300003";  //Tax رقم التسجيل الضريبي


            inv.CustomerParty.partyIdentification.ID = ""; // رقم القومى الخاض بالمشترى
            inv.CustomerParty.partyIdentification.schemeID = "";// "CRN"; // الرقم القومى
            inv.CustomerParty.postalAddress.StreetName = ""; // اجبارى
            inv.CustomerParty.postalAddress.AdditionalStreetName = ""; // اختيارى
            inv.CustomerParty.postalAddress.BuildingNumber = ""; // اجبارى رقم المبنى
            inv.CustomerParty.postalAddress.PlotIdentification = ""; // اختيارى رقم القطعة
            inv.CustomerParty.postalAddress.CityName = ""; // اسم المدينة
            inv.CustomerParty.postalAddress.PostalZone = ""; // الرقم البريدي
            inv.CustomerParty.postalAddress.CountrySubentity = ""; // اسم المحافظة او المدينة مثال (مكة) اختيارى
            inv.CustomerParty.postalAddress.CitySubdivisionName = ""; // اسم المنطقة او الحى 
            inv.CustomerParty.postalAddress.country.IdentificationCode = "SA";
            inv.CustomerParty.partyLegalEntity.RegistrationName = ""; // اسم الشركة المسجل فى الهيئة
            inv.CustomerParty.partyTaxScheme.CompanyID = ""; // رقم التسجيل الضريبي


            inv.legalMonetaryTotal.PrepaidAmount = 0;
            inv.legalMonetaryTotal.PayableAmount = 0;

            InvoiceLine invline = new InvoiceLine();
            invline.InvoiceQuantity = 1;
            invline.item.Name = "منتج تجربة";
            invline.item.classifiedTaxCategory.ID = "S"; // كود الضريبة
            invline.taxTotal.TaxSubtotal.taxCategory.ID = "S"; // كود الضريبة
            invline.item.classifiedTaxCategory.Percent = 15; // نسبة الضريبة
            invline.taxTotal.TaxSubtotal.taxCategory.Percent = 15; // نسبة الضريبة
            invline.price.PriceAmount = 120;
            inv.InvoiceLines.Add(invline);


            CertificateRequest certrequest = GetCSRRequest();

            if (combotype.SelectedIndex==0)
                mode = Mode.Simulation;
            else if (combotype.SelectedIndex ==1)
                mode = Mode.Production;
            else
                mode = Mode.developer;
            CSIDGenerator generator = new CSIDGenerator(mode);
            CertificateResponse response = generator.GenerateCSID(certrequest, inv, Directory.GetCurrentDirectory());
            if (response.IsSuccess)
            {
                // get all certificate data
                txt_csr.Text = response.CSR;
                txt_privatekey.Text = response.PrivateKey;
                txt_publickey.Text = response.CSID;
                txt_secret.Text = response.SecretKey;
                btn_publickey_save.Visible = true;
                btn_info.Visible = true;
                btn_privatekey_save.Visible = true;
                btn_csr_save.Visible = true;
                btn_secretkey_save.Visible = true;
            }
            else
            {
                MessageBox.Show(response.ErrorMessage);
            }
        }

        private void btn_csid_Click(object sender, EventArgs e)
        {
            //if (FuGenerate() == true)
            //{
            main();
            generatecsidcode();
            //}
        }

        public void retreive()
        {

            DataSet DSS;
            DSS = _dbtask.ExecuteQuery("SELECT * FROM TblPHASEtwocompanyprofile");

            if (DSS.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < DSS.Tables[0].Rows.Count; i++)
                {
                    combotype.SelectedIndex = Convert.ToInt32(DSS.Tables[0].Rows[i]["Workingtype"]);
                    txt_otp.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["OTP"]);
                    txt_commonName.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["CommonName"]);
                    txtfirmname.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["firmname"]);
                    TxtVAT.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["vatnumber"]);
                    Txtbranchname.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["Branchname"]);

                    txt_countryName.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["countrytext"]);
                    txt_serialNumber.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["SerialNumber"]);
                    txt_location.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["location"]);
                    txt_industry.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["Industry"]);
                    txt_csr.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["CSR"]);
                    txt_privatekey.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["PrtKEY"]);

                    txt_publickey.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["PblKEY"]);
                    txt_secret.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["ScrtKEY"]);

                    Txtcrn.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["CRN"]);
                    Txtstreet.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["CStreet"]);
                    TxtbuildingNo.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["BuildingNo"]);
                    Txtcity.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["City"]);
                    Txtpostelcode.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["PostelCode"]);
                    Txtsubdivision.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["SubDivision"]);
                    Commode.Text = _dbtask.znllString(DSS.Tables[0].Rows[i]["Tmode"]);

                    txt_organizationIdentifier.Text= _dbtask.znllString(DSS.Tables[0].Rows[i]["organizationIdentifier"]);
                    txt_organizationUnitName.Text= _dbtask.znllString(DSS.Tables[0].Rows[i]["organizationUnitName"]);
                    txt_organizationName.Text= _dbtask.znllString(DSS.Tables[0].Rows[i]["organizationName"]);



                }


            }
            else
            {
                clear();



            }




        }

        public bool FuGenerate()
        {
            Invoice inv = new Invoice();



            CertificateRequest certrequest = GetCSRRequest();

            if (combotype.SelectedIndex == 0)
                mode = Mode.Simulation;
            else if (combotype.SelectedIndex == 1)
                mode = Mode.Production;
            else
                mode = Mode.developer;


            CSIDGenerator generator = new CSIDGenerator(mode);
            CertificateResponse response = generator.GenerateCSID(certrequest, inv, Directory.GetCurrentDirectory());
            if (response.IsSuccess)
            {
                // get all certificate data
                txt_csr.Text = response.CSR;
                txt_privatekey.Text = response.PrivateKey;
                txt_publickey.Text = response.CSID;
                txt_secret.Text = response.SecretKey;
                btn_publickey_save.Visible = true;
                btn_info.Visible = true;
                btn_privatekey_save.Visible = true;
                btn_csr_save.Visible = true;
                btn_secretkey_save.Visible = true;
            }
            else
            {
                MessageBox.Show(response.ErrorMessage);
                return false;
            }
            return true;
        }
        private CertificateRequest GetCSRRequest()
        {
            CertificateRequest certrequest = new CertificateRequest();
            certrequest.OTP = _dbtask.znllString(txt_otp.Text);
            certrequest.CommonName = txt_commonName.Text;
            certrequest.OrganizationName = txt_commonName.Text;
            certrequest.OrganizationUnitName = txtfirmname.Text;
            certrequest.CountryName = "SA";
            certrequest.SerialNumber = _dbtask.znllString(txt_serialNumber.Text);
            certrequest.OrganizationIdentifier = TxtVAT.Text;
            certrequest.Location = Txtcity.Text;
            certrequest.BusinessCategory = txt_industry.Text;
            certrequest.InvoiceType = cmb_invoicetype.SelectedValue.ToString();
            return certrequest;
        }

        public void main()
        {
            _dbtask.ExecuteNonQuery("delete from TblPHASEtwocompanyprofile");
            CommonClass._phase.Workingtype = _dbtask.znllString(combotype.SelectedIndex);
            CommonClass._phase.OTP = _dbtask.znllString(txt_otp.Text);
            CommonClass._phase.CommonName = _dbtask.znllString(txt_commonName.Text);
            CommonClass._phase.firmname = _dbtask.znllString(txtfirmname.Text);
            CommonClass._phase.countrytext = _dbtask.znllString(txt_countryName.Text);
            CommonClass._phase.SerialNumber = _dbtask.znllString(txt_serialNumber.Text);
            CommonClass._phase.location = _dbtask.znllString(txt_location.Text);
            CommonClass._phase.Branchname = _dbtask.znllString(Txtbranchname.Text);

            CommonClass._phase.vatnumber = _dbtask.znllString(TxtVAT.Text);
            CommonClass._phase.Industry = _dbtask.znllString(txt_industry.Text);
            CommonClass._phase.CSR = _dbtask.znllString(txt_csr.Text);
            CommonClass._phase.PrtKEY = _dbtask.znllString(txt_privatekey.Text);
            CommonClass._phase.PblKEY = _dbtask.znllString(txt_publickey.Text);
            CommonClass._phase.ScrtKEY = _dbtask.znllString(txt_secret.Text);

            CommonClass._phase.CRN = _dbtask.znllString(Txtcrn.Text);
            CommonClass._phase.Street = _dbtask.znllString(Txtstreet.Text);
            CommonClass._phase.BuildingNo = _dbtask.znllString(TxtbuildingNo.Text);
            CommonClass._phase.City = _dbtask.znllString(Txtcity.Text);
            CommonClass._phase.Postelcode = _dbtask.znllString(Txtpostelcode.Text);
            CommonClass._phase.Subdivision = _dbtask.znllString(Txtsubdivision.Text);
            CommonClass._phase.Tmode = Commode.Text;
            CommonClass._phase.organizationIdentifier = _dbtask.znllString(txt_organizationIdentifier.Text);
            CommonClass._phase.organizationUnitName = _dbtask.znllString(txt_organizationUnitName.Text);
            CommonClass._phase.organizationName = _dbtask.znllString(txt_organizationName.Text);





            CommonClass._phase.InsertPHASEtwocompanyprofile();
            this.Close();



        }


        private void fillcontrols()
        {
            //txt_commonName.Text = "TST-886431145-311111111101113";
            if (txt_commonName.Text == "")
                txt_commonName.Text = "NES-2050012095-300589284900003";

            if (txt_commonName.Text == "")
                txtfirmname.Text = "NES";
            //Txtbranchname.Text = "Riyadh Branch";

            if (txt_countryName.Text == "")
                txt_countryName.Text = "SA";

            if (txt_serialNumber.Text == "")
                txt_serialNumber.Text = "1-NES|2-NES|3-" + Guid.NewGuid().ToString();
            //TxtVAT.Text = "300589284900003";
            //txt_location.Text = "Makka";
            //txt_industry.Text = "Medical Laboratories";
        }


        private void FillInvoiceTypes()
        {
            Dictionary<string, string> types = new Dictionary<string, string>()
                    {
                        {"Standard &Simplified Invoices ** فاتورة ضريبية & مبسطة ","1100" },
                        {"Standard Invoices Only ** فاتورة ضريبية فقط ","1000" },
                        {"Simplified Invoices Only ** فاتورة مبسطة فقط ","0100" }
                        };

            cmb_invoicetype.DataSource = new BindingSource(types, null);
            cmb_invoicetype.DisplayMember = "Key";
            cmb_invoicetype.ValueMember = "Value";
        }

        public void clear()
        {
            combotype.SelectedIndex = 0;
            txt_otp.Text = "";
            txt_commonName.Text = "";
            txtfirmname.Text = "";
            TxtVAT.Text = "";
            Txtbranchname.Text = "";

            txt_countryName.Text = "";
            txt_serialNumber.Text = "";
            txt_location.Text = "";
            txt_industry.Text = "";
            txt_csr.Text = "";
            txt_privatekey.Text = "";


            txt_organizationIdentifier.Text = "";
            txt_organizationUnitName.Text = "";
            txt_organizationName.Text = "";


            txt_publickey.Text = "";
            txt_secret.Text = "";
            FillInvoiceTypes();
        }
        private void Frmautogenerate_Load(object sender, EventArgs e)
        {
            try
            {
                CommonClass._Nextg.FormStylesett(this);
                CommonClass._Nextg.FormIcon(this);

                retreive();
                fillcontrols();
            }
            catch
            {
            }
        }

        private void CMDexecel_Click(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Excel Files|*.xlsx";


            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string path = openFileDialog.FileName;

                using (var package = new XLWorkbook(path))
                {

                    var sheet = package.Worksheet(1); ;

                    string firm = ""; string country = ""; string city = "";
                    string zipcode = ""; string street = ""; string buildng = "";
                    string cr = ""; string taxno = ""; string postelcode = "";
                    string plot = ""; string dist = "";


                    firm = _dbtask.znllString(sheet.Cell(1, 1).Value);   // Row 1, Col A.firm
                    country = _dbtask.znllString(sheet.Cell(3, 1).Value);    // Row 3.city
                    city = _dbtask.znllString(sheet.Cell(4, 1).Value); //taxno
                    zipcode = _dbtask.znllString(sheet.Cell(5, 1).Value); //
                    street = _dbtask.znllString(sheet.Cell(6, 1).Value);
                    buildng = _dbtask.znllString(sheet.Cell(7, 1).Value);
                    cr = _dbtask.znllString(sheet.Cell(8, 1).Value);
                    taxno = _dbtask.znllString(sheet.Cell(9, 1).Value);
                    postelcode = _dbtask.znllString(sheet.Cell(10, 1).Value);
                    plot = _dbtask.znllString(sheet.Cell(11, 1).Value);
                    dist = _dbtask.znllString(sheet.Cell(12, 1).Value);


                    txtfirmname.Text = firm;
                    Txtbranchname.Text = city;

                    TxtVAT.Text = taxno;
                    txt_location.Text = street;
                    Txtcrn.Text = cr;
                    Txtstreet.Text = street;
                    TxtbuildingNo.Text = buildng;
                    Txtcity.Text = city;
                    Txtpostelcode.Text = postelcode;
                    Txtsubdivision.Text = dist;



                }
            }
        }
    }
}
