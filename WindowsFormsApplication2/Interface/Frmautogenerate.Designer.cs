
namespace WindowsFormsApplication2
{
    partial class Frmautogenerate
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmautogenerate));
            this.CMDexecel = new System.Windows.Forms.Button();
            this.Commode = new System.Windows.Forms.ComboBox();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.Txtmode = new System.Windows.Forms.Label();
            this.Txtsubdivision = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.Txtpostelcode = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.Txtcity = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.TxtbuildingNo = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.Txtstreet = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.Txtcrn = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.Txtbranchname = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.TxtVAT = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtfirmname = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmb_invoicetype = new System.Windows.Forms.ComboBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txt_industry = new System.Windows.Forms.TextBox();
            this.txt_location = new System.Windows.Forms.TextBox();
            this.txt_countryName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btn_csid = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.btn_info = new System.Windows.Forms.Button();
            this.btn_publickey_save = new System.Windows.Forms.Button();
            this.txt_publickey = new System.Windows.Forms.TextBox();
            this.btn_secretkey_save = new System.Windows.Forms.Button();
            this.txt_secret = new System.Windows.Forms.TextBox();
            this.btn_privatekey_save = new System.Windows.Forms.Button();
            this.btn_csr_save = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_privatekey = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_csr = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.combotype = new System.Windows.Forms.ComboBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txt_otp = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btn_refresh2 = new System.Windows.Forms.Button();
            this.btn_refresh1 = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.txt_serialNumber = new System.Windows.Forms.TextBox();
            this.txt_commonName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lable1 = new System.Windows.Forms.Label();
            this.txt_organizationName = new System.Windows.Forms.TextBox();
            this.txt_organizationUnitName = new System.Windows.Forms.TextBox();
            this.txt_organizationIdentifier = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // CMDexecel
            // 
            this.CMDexecel.BackColor = System.Drawing.Color.Black;
            this.CMDexecel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("CMDexecel.BackgroundImage")));
            this.CMDexecel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.CMDexecel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.CMDexecel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CMDexecel.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMDexecel.ForeColor = System.Drawing.Color.White;
            this.CMDexecel.Location = new System.Drawing.Point(1034, 1);
            this.CMDexecel.Margin = new System.Windows.Forms.Padding(2);
            this.CMDexecel.Name = "CMDexecel";
            this.CMDexecel.Size = new System.Drawing.Size(98, 39);
            this.CMDexecel.TabIndex = 347;
            this.CMDexecel.Text = "Import ";
            this.CMDexecel.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.CMDexecel.UseVisualStyleBackColor = false;
            this.CMDexecel.Click += new System.EventHandler(this.CMDexecel_Click);
            // 
            // Commode
            // 
            this.Commode.FormattingEnabled = true;
            this.Commode.Items.AddRange(new object[] {
            "Testing",
            "Live"});
            this.Commode.Location = new System.Drawing.Point(904, 8);
            this.Commode.Margin = new System.Windows.Forms.Padding(2);
            this.Commode.Name = "Commode";
            this.Commode.Size = new System.Drawing.Size(108, 21);
            this.Commode.TabIndex = 345;
            // 
            // Txtmode
            // 
            this.Txtmode.AutoSize = true;
            this.Txtmode.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.Txtmode.Location = new System.Drawing.Point(802, 9);
            this.Txtmode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Txtmode.Name = "Txtmode";
            this.Txtmode.Size = new System.Drawing.Size(38, 13);
            this.Txtmode.TabIndex = 346;
            this.Txtmode.Text = "Mode";
            // 
            // Txtsubdivision
            // 
            this.Txtsubdivision.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txtsubdivision.Location = new System.Drawing.Point(904, 176);
            this.Txtsubdivision.Margin = new System.Windows.Forms.Padding(2);
            this.Txtsubdivision.Name = "Txtsubdivision";
            this.Txtsubdivision.Size = new System.Drawing.Size(262, 22);
            this.Txtsubdivision.TabIndex = 307;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label24.Location = new System.Drawing.Point(794, 176);
            this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(72, 13);
            this.label24.TabIndex = 344;
            this.label24.Text = "Sub Division";
            // 
            // Txtpostelcode
            // 
            this.Txtpostelcode.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txtpostelcode.Location = new System.Drawing.Point(904, 150);
            this.Txtpostelcode.Margin = new System.Windows.Forms.Padding(2);
            this.Txtpostelcode.Name = "Txtpostelcode";
            this.Txtpostelcode.Size = new System.Drawing.Size(262, 22);
            this.Txtpostelcode.TabIndex = 306;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label26.Location = new System.Drawing.Point(794, 150);
            this.label26.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(69, 13);
            this.label26.TabIndex = 343;
            this.label26.Text = "Postel Code";
            // 
            // Txtcity
            // 
            this.Txtcity.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txtcity.Location = new System.Drawing.Point(904, 124);
            this.Txtcity.Margin = new System.Windows.Forms.Padding(2);
            this.Txtcity.Name = "Txtcity";
            this.Txtcity.Size = new System.Drawing.Size(262, 22);
            this.Txtcity.TabIndex = 305;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label27.Location = new System.Drawing.Point(796, 124);
            this.label27.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(27, 13);
            this.label27.TabIndex = 342;
            this.label27.Text = "City";
            // 
            // TxtbuildingNo
            // 
            this.TxtbuildingNo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtbuildingNo.Location = new System.Drawing.Point(904, 99);
            this.TxtbuildingNo.Margin = new System.Windows.Forms.Padding(2);
            this.TxtbuildingNo.Name = "TxtbuildingNo";
            this.TxtbuildingNo.Size = new System.Drawing.Size(262, 22);
            this.TxtbuildingNo.TabIndex = 304;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(794, 99);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(70, 13);
            this.label13.TabIndex = 341;
            this.label13.Text = "Building No";
            // 
            // Txtstreet
            // 
            this.Txtstreet.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txtstreet.Location = new System.Drawing.Point(904, 71);
            this.Txtstreet.Margin = new System.Windows.Forms.Padding(2);
            this.Txtstreet.Name = "Txtstreet";
            this.Txtstreet.Size = new System.Drawing.Size(262, 22);
            this.Txtstreet.TabIndex = 303;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label22.Location = new System.Drawing.Point(794, 73);
            this.label22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(37, 13);
            this.label22.TabIndex = 340;
            this.label22.Text = "Street";
            // 
            // Txtcrn
            // 
            this.Txtcrn.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txtcrn.Location = new System.Drawing.Point(904, 47);
            this.Txtcrn.Margin = new System.Windows.Forms.Padding(2);
            this.Txtcrn.Name = "Txtcrn";
            this.Txtcrn.Size = new System.Drawing.Size(262, 22);
            this.Txtcrn.TabIndex = 302;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label23.Location = new System.Drawing.Point(796, 47);
            this.label23.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(30, 13);
            this.label23.TabIndex = 339;
            this.label23.Text = "CRN";
            // 
            // Txtbranchname
            // 
            this.Txtbranchname.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txtbranchname.Location = new System.Drawing.Point(148, 86);
            this.Txtbranchname.Margin = new System.Windows.Forms.Padding(2);
            this.Txtbranchname.Name = "Txtbranchname";
            this.Txtbranchname.Size = new System.Drawing.Size(499, 22);
            this.Txtbranchname.TabIndex = 292;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label12.Location = new System.Drawing.Point(4, 89);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(75, 13);
            this.label12.TabIndex = 338;
            this.label12.Text = "Branch name";
            // 
            // TxtVAT
            // 
            this.TxtVAT.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtVAT.Location = new System.Drawing.Point(148, 169);
            this.TxtVAT.Margin = new System.Windows.Forms.Padding(2);
            this.TxtVAT.Name = "TxtVAT";
            this.TxtVAT.Size = new System.Drawing.Size(499, 22);
            this.TxtVAT.TabIndex = 295;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(4, 173);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 337;
            this.label5.Text = "VAT";
            // 
            // txtfirmname
            // 
            this.txtfirmname.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtfirmname.Location = new System.Drawing.Point(148, 60);
            this.txtfirmname.Margin = new System.Windows.Forms.Padding(2);
            this.txtfirmname.Name = "txtfirmname";
            this.txtfirmname.Size = new System.Drawing.Size(499, 22);
            this.txtfirmname.TabIndex = 291;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(4, 63);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 336;
            this.label4.Text = "Firm name";
            // 
            // cmb_invoicetype
            // 
            this.cmb_invoicetype.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.cmb_invoicetype.FormattingEnabled = true;
            this.cmb_invoicetype.Location = new System.Drawing.Point(146, 195);
            this.cmb_invoicetype.Margin = new System.Windows.Forms.Padding(2);
            this.cmb_invoicetype.Name = "cmb_invoicetype";
            this.cmb_invoicetype.Size = new System.Drawing.Size(501, 21);
            this.cmb_invoicetype.TabIndex = 296;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label21.Location = new System.Drawing.Point(698, 147);
            this.label21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(54, 13);
            this.label21.TabIndex = 335;
            this.label21.Text = "رمز الدولة";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label20.Location = new System.Drawing.Point(690, 199);
            this.label20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(63, 13);
            this.label20.TabIndex = 334;
            this.label20.Text = "نوع الفاتورة";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label19.Location = new System.Drawing.Point(674, 225);
            this.label19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(76, 13);
            this.label19.TabIndex = 333;
            this.label19.Text = "الفرع او المكان";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label18.Location = new System.Drawing.Point(680, 247);
            this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(65, 13);
            this.label18.TabIndex = 332;
            this.label18.Text = "اسم الصناعة";
            // 
            // txt_industry
            // 
            this.txt_industry.BackColor = System.Drawing.Color.PowderBlue;
            this.txt_industry.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.txt_industry.Location = new System.Drawing.Point(146, 246);
            this.txt_industry.Margin = new System.Windows.Forms.Padding(2);
            this.txt_industry.Name = "txt_industry";
            this.txt_industry.Size = new System.Drawing.Size(501, 22);
            this.txt_industry.TabIndex = 298;
            // 
            // txt_location
            // 
            this.txt_location.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.txt_location.Location = new System.Drawing.Point(146, 221);
            this.txt_location.Margin = new System.Windows.Forms.Padding(2);
            this.txt_location.Name = "txt_location";
            this.txt_location.Size = new System.Drawing.Size(501, 22);
            this.txt_location.TabIndex = 297;
            // 
            // txt_countryName
            // 
            this.txt_countryName.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.txt_countryName.Location = new System.Drawing.Point(148, 143);
            this.txt_countryName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_countryName.Name = "txt_countryName";
            this.txt_countryName.ReadOnly = true;
            this.txt_countryName.Size = new System.Drawing.Size(501, 22);
            this.txt_countryName.TabIndex = 294;
            this.txt_countryName.Text = "SA";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(3, 250);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(50, 13);
            this.label9.TabIndex = 331;
            this.label9.Text = "industry";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(3, 225);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 13);
            this.label8.TabIndex = 330;
            this.label8.Text = "location";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(3, 199);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 13);
            this.label7.TabIndex = 329;
            this.label7.Text = "invoiceType";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(4, 146);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 13);
            this.label6.TabIndex = 328;
            this.label6.Text = "countryName";
            // 
            // btn_csid
            // 
            this.btn_csid.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_csid.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_csid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_csid.Font = new System.Drawing.Font("Segoe UI Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_csid.Location = new System.Drawing.Point(904, 217);
            this.btn_csid.Margin = new System.Windows.Forms.Padding(2);
            this.btn_csid.Name = "btn_csid";
            this.btn_csid.Size = new System.Drawing.Size(228, 72);
            this.btn_csid.TabIndex = 308;
            this.btn_csid.Text = "Generate CSID انشاء المفتاح العام";
            this.btn_csid.UseVisualStyleBackColor = false;
            this.btn_csid.Click += new System.EventHandler(this.btn_csid_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label14.Location = new System.Drawing.Point(13, 640);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(94, 13);
            this.label14.TabIndex = 327;
            this.label14.Text = "Secret الرقم السرى";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label25.Location = new System.Drawing.Point(14, 556);
            this.label25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(118, 13);
            this.label25.TabIndex = 326;
            this.label25.Text = "PublicKey المفتاح العام";
            // 
            // btn_info
            // 
            this.btn_info.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_info.BackgroundImage")));
            this.btn_info.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btn_info.Location = new System.Drawing.Point(550, 600);
            this.btn_info.Margin = new System.Windows.Forms.Padding(2);
            this.btn_info.Name = "btn_info";
            this.btn_info.Size = new System.Drawing.Size(26, 22);
            this.btn_info.TabIndex = 325;
            this.btn_info.UseVisualStyleBackColor = true;
            this.btn_info.Visible = false;
            // 
            // btn_publickey_save
            // 
            this.btn_publickey_save.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_publickey_save.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_publickey_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_publickey_save.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btn_publickey_save.Location = new System.Drawing.Point(598, 604);
            this.btn_publickey_save.Margin = new System.Windows.Forms.Padding(2);
            this.btn_publickey_save.Name = "btn_publickey_save";
            this.btn_publickey_save.Size = new System.Drawing.Size(103, 30);
            this.btn_publickey_save.TabIndex = 324;
            this.btn_publickey_save.Text = "Save حفظ";
            this.btn_publickey_save.UseVisualStyleBackColor = false;
            this.btn_publickey_save.Visible = false;
            this.btn_publickey_save.Click += new System.EventHandler(this.btn_publickey_save_Click);
            // 
            // txt_publickey
            // 
            this.txt_publickey.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txt_publickey.Location = new System.Drawing.Point(10, 573);
            this.txt_publickey.Margin = new System.Windows.Forms.Padding(2);
            this.txt_publickey.Multiline = true;
            this.txt_publickey.Name = "txt_publickey";
            this.txt_publickey.Size = new System.Drawing.Size(536, 61);
            this.txt_publickey.TabIndex = 301;
            // 
            // btn_secretkey_save
            // 
            this.btn_secretkey_save.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_secretkey_save.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_secretkey_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_secretkey_save.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btn_secretkey_save.Location = new System.Drawing.Point(598, 658);
            this.btn_secretkey_save.Margin = new System.Windows.Forms.Padding(2);
            this.btn_secretkey_save.Name = "btn_secretkey_save";
            this.btn_secretkey_save.Size = new System.Drawing.Size(103, 22);
            this.btn_secretkey_save.TabIndex = 323;
            this.btn_secretkey_save.Text = "Save حفظ";
            this.btn_secretkey_save.UseVisualStyleBackColor = false;
            this.btn_secretkey_save.Visible = false;
            this.btn_secretkey_save.Click += new System.EventHandler(this.btn_secretkey_save_Click);
            // 
            // txt_secret
            // 
            this.txt_secret.BackColor = System.Drawing.Color.PowderBlue;
            this.txt_secret.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txt_secret.Location = new System.Drawing.Point(10, 657);
            this.txt_secret.Margin = new System.Windows.Forms.Padding(2);
            this.txt_secret.Name = "txt_secret";
            this.txt_secret.ReadOnly = true;
            this.txt_secret.Size = new System.Drawing.Size(534, 23);
            this.txt_secret.TabIndex = 322;
            // 
            // btn_privatekey_save
            // 
            this.btn_privatekey_save.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_privatekey_save.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_privatekey_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_privatekey_save.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btn_privatekey_save.Location = new System.Drawing.Point(598, 517);
            this.btn_privatekey_save.Margin = new System.Windows.Forms.Padding(2);
            this.btn_privatekey_save.Name = "btn_privatekey_save";
            this.btn_privatekey_save.Size = new System.Drawing.Size(103, 31);
            this.btn_privatekey_save.TabIndex = 321;
            this.btn_privatekey_save.Text = "Save حفظ";
            this.btn_privatekey_save.UseVisualStyleBackColor = false;
            this.btn_privatekey_save.Visible = false;
            this.btn_privatekey_save.Click += new System.EventHandler(this.btn_privatekey_save_Click);
            // 
            // btn_csr_save
            // 
            this.btn_csr_save.BackColor = System.Drawing.Color.PowderBlue;
            this.btn_csr_save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btn_csr_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_csr_save.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btn_csr_save.Location = new System.Drawing.Point(598, 433);
            this.btn_csr_save.Margin = new System.Windows.Forms.Padding(2);
            this.btn_csr_save.Name = "btn_csr_save";
            this.btn_csr_save.Size = new System.Drawing.Size(103, 31);
            this.btn_csr_save.TabIndex = 320;
            this.btn_csr_save.Text = "Save حفظ";
            this.btn_csr_save.UseVisualStyleBackColor = false;
            this.btn_csr_save.Visible = false;
            this.btn_csr_save.Click += new System.EventHandler(this.btn_csr_save_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(9, 473);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(131, 13);
            this.label10.TabIndex = 319;
            this.label10.Text = "PrivateKey المفتاح الخاص";
            // 
            // txt_privatekey
            // 
            this.txt_privatekey.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.txt_privatekey.Location = new System.Drawing.Point(10, 490);
            this.txt_privatekey.Margin = new System.Windows.Forms.Padding(2);
            this.txt_privatekey.Multiline = true;
            this.txt_privatekey.Name = "txt_privatekey";
            this.txt_privatekey.Size = new System.Drawing.Size(536, 58);
            this.txt_privatekey.TabIndex = 300;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(13, 368);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(122, 13);
            this.label3.TabIndex = 318;
            this.label3.Text = "CSR طلب توقيع الشهادة";
            // 
            // txt_csr
            // 
            this.txt_csr.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_csr.Location = new System.Drawing.Point(13, 382);
            this.txt_csr.Margin = new System.Windows.Forms.Padding(2);
            this.txt_csr.Multiline = true;
            this.txt_csr.Name = "txt_csr";
            this.txt_csr.Size = new System.Drawing.Size(534, 82);
            this.txt_csr.TabIndex = 299;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(9, 8);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 317;
            this.label1.Text = "Workingtype";
            // 
            // combotype
            // 
            this.combotype.BackColor = System.Drawing.Color.PowderBlue;
            this.combotype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combotype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.combotype.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combotype.FormattingEnabled = true;
            this.combotype.Items.AddRange(new object[] {
            "Simulation(محاكاة)",
            "Compliance(تجريبية)",
            "Production(فعلية)"});
            this.combotype.Location = new System.Drawing.Point(149, 4);
            this.combotype.Name = "combotype";
            this.combotype.Size = new System.Drawing.Size(254, 21);
            this.combotype.TabIndex = 288;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label16.Location = new System.Drawing.Point(655, 5);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(103, 13);
            this.label16.TabIndex = 316;
            this.label16.Text = "الرمز المتغير(6 ارقام)";
            // 
            // txt_otp
            // 
            this.txt_otp.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_otp.Location = new System.Drawing.Point(512, 4);
            this.txt_otp.Margin = new System.Windows.Forms.Padding(2);
            this.txt_otp.Name = "txt_otp";
            this.txt_otp.Size = new System.Drawing.Size(137, 22);
            this.txt_otp.TabIndex = 289;
            this.txt_otp.Text = "123456";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(471, 7);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(28, 13);
            this.label11.TabIndex = 315;
            this.label11.Text = "OTP";
            // 
            // btn_refresh2
            // 
            this.btn_refresh2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_refresh2.BackgroundImage")));
            this.btn_refresh2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_refresh2.FlatAppearance.BorderSize = 2;
            this.btn_refresh2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_refresh2.ForeColor = System.Drawing.Color.Blue;
            this.btn_refresh2.Location = new System.Drawing.Point(99, 111);
            this.btn_refresh2.Margin = new System.Windows.Forms.Padding(2);
            this.btn_refresh2.Name = "btn_refresh2";
            this.btn_refresh2.Size = new System.Drawing.Size(28, 20);
            this.btn_refresh2.TabIndex = 314;
            this.btn_refresh2.UseVisualStyleBackColor = true;
            // 
            // btn_refresh1
            // 
            this.btn_refresh1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btn_refresh1.BackgroundImage")));
            this.btn_refresh1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_refresh1.FlatAppearance.BorderSize = 2;
            this.btn_refresh1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_refresh1.ForeColor = System.Drawing.Color.Blue;
            this.btn_refresh1.Location = new System.Drawing.Point(652, 109);
            this.btn_refresh1.Margin = new System.Windows.Forms.Padding(2);
            this.btn_refresh1.Name = "btn_refresh1";
            this.btn_refresh1.Size = new System.Drawing.Size(28, 20);
            this.btn_refresh1.TabIndex = 313;
            this.btn_refresh1.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label17.Location = new System.Drawing.Point(692, 115);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(66, 13);
            this.label17.TabIndex = 312;
            this.label17.Text = "رقم السيريال";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label15.Location = new System.Drawing.Point(676, 37);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(81, 13);
            this.label15.TabIndex = 311;
            this.label15.Text = "أسم الحل التقنى";
            // 
            // txt_serialNumber
            // 
            this.txt_serialNumber.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_serialNumber.Location = new System.Drawing.Point(149, 112);
            this.txt_serialNumber.Margin = new System.Windows.Forms.Padding(2);
            this.txt_serialNumber.Name = "txt_serialNumber";
            this.txt_serialNumber.Size = new System.Drawing.Size(499, 22);
            this.txt_serialNumber.TabIndex = 293;
            // 
            // txt_commonName
            // 
            this.txt_commonName.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_commonName.Location = new System.Drawing.Point(149, 34);
            this.txt_commonName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_commonName.Name = "txt_commonName";
            this.txt_commonName.Size = new System.Drawing.Size(499, 22);
            this.txt_commonName.TabIndex = 290;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(7, 113);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 13);
            this.label2.TabIndex = 310;
            this.label2.Text = "Serial Number";
            // 
            // lable1
            // 
            this.lable1.AutoSize = true;
            this.lable1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lable1.Location = new System.Drawing.Point(7, 37);
            this.lable1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lable1.Name = "lable1";
            this.lable1.Size = new System.Drawing.Size(89, 13);
            this.lable1.TabIndex = 309;
            this.lable1.Text = "Common Name";
            // 
            // txt_organizationName
            // 
            this.txt_organizationName.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.txt_organizationName.Location = new System.Drawing.Point(146, 320);
            this.txt_organizationName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_organizationName.Name = "txt_organizationName";
            this.txt_organizationName.Size = new System.Drawing.Size(501, 22);
            this.txt_organizationName.TabIndex = 353;
            // 
            // txt_organizationUnitName
            // 
            this.txt_organizationUnitName.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.txt_organizationUnitName.Location = new System.Drawing.Point(146, 296);
            this.txt_organizationUnitName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_organizationUnitName.Name = "txt_organizationUnitName";
            this.txt_organizationUnitName.Size = new System.Drawing.Size(501, 22);
            this.txt_organizationUnitName.TabIndex = 352;
            // 
            // txt_organizationIdentifier
            // 
            this.txt_organizationIdentifier.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.txt_organizationIdentifier.Location = new System.Drawing.Point(146, 271);
            this.txt_organizationIdentifier.Margin = new System.Windows.Forms.Padding(2);
            this.txt_organizationIdentifier.Name = "txt_organizationIdentifier";
            this.txt_organizationIdentifier.Size = new System.Drawing.Size(501, 22);
            this.txt_organizationIdentifier.TabIndex = 351;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label28.Location = new System.Drawing.Point(3, 325);
            this.label28.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(104, 13);
            this.label28.TabIndex = 350;
            this.label28.Text = "organizationName";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label29.Location = new System.Drawing.Point(3, 300);
            this.label29.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(126, 13);
            this.label29.TabIndex = 349;
            this.label29.Text = "organizationUnitName";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label30.Location = new System.Drawing.Point(3, 276);
            this.label30.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(120, 13);
            this.label30.TabIndex = 348;
            this.label30.Text = "organizationIdentifier";
            // 
            // Frmautogenerate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1136, 690);
            this.Controls.Add(this.txt_organizationName);
            this.Controls.Add(this.txt_organizationUnitName);
            this.Controls.Add(this.txt_organizationIdentifier);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.CMDexecel);
            this.Controls.Add(this.Commode);
            this.Controls.Add(this.Txtmode);
            this.Controls.Add(this.Txtsubdivision);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.Txtpostelcode);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.Txtcity);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.TxtbuildingNo);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.Txtstreet);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.Txtcrn);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.Txtbranchname);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.TxtVAT);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtfirmname);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmb_invoicetype);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.txt_industry);
            this.Controls.Add(this.txt_location);
            this.Controls.Add(this.txt_countryName);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btn_csid);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.btn_info);
            this.Controls.Add(this.btn_publickey_save);
            this.Controls.Add(this.txt_publickey);
            this.Controls.Add(this.btn_secretkey_save);
            this.Controls.Add(this.txt_secret);
            this.Controls.Add(this.btn_privatekey_save);
            this.Controls.Add(this.btn_csr_save);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txt_privatekey);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_csr);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.combotype);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txt_otp);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btn_refresh2);
            this.Controls.Add(this.btn_refresh1);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txt_serialNumber);
            this.Controls.Add(this.txt_commonName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lable1);
            this.MaximizeBox = false;
            this.Name = "Frmautogenerate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Autogenerate";
            this.Load += new System.EventHandler(this.Frmautogenerate_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button CMDexecel;
        private System.Windows.Forms.ComboBox Commode;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label Txtmode;
        private System.Windows.Forms.TextBox Txtsubdivision;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox Txtpostelcode;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox Txtcity;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox TxtbuildingNo;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox Txtstreet;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox Txtcrn;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox Txtbranchname;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox TxtVAT;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtfirmname;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_invoicetype;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txt_industry;
        private System.Windows.Forms.TextBox txt_location;
        private System.Windows.Forms.TextBox txt_countryName;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btn_csid;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Button btn_info;
        private System.Windows.Forms.Button btn_publickey_save;
        private System.Windows.Forms.TextBox txt_publickey;
        private System.Windows.Forms.Button btn_secretkey_save;
        private System.Windows.Forms.TextBox txt_secret;
        private System.Windows.Forms.Button btn_privatekey_save;
        private System.Windows.Forms.Button btn_csr_save;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_privatekey;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_csr;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox combotype;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txt_otp;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btn_refresh2;
        private System.Windows.Forms.Button btn_refresh1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txt_serialNumber;
        private System.Windows.Forms.TextBox txt_commonName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lable1;
        private System.Windows.Forms.TextBox txt_organizationName;
        private System.Windows.Forms.TextBox txt_organizationUnitName;
        private System.Windows.Forms.TextBox txt_organizationIdentifier;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label30;
    }
}