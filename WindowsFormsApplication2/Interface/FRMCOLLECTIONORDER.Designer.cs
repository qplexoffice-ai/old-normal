namespace WindowsFormsApplication2
{
    partial class FRMCOLLECTIONORDER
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRMCOLLECTIONORDER));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.LBLTODAYSAR = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtdate = new System.Windows.Forms.DateTimePicker();
            this.CmdForward = new System.Windows.Forms.Button();
            this.CmdBack = new System.Windows.Forms.Button();
            this.txtvno = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.PNLGRID = new System.Windows.Forms.Panel();
            this.gridmain = new System.Windows.Forms.DataGridView();
            this.cmdsave = new System.Windows.Forms.Button();
            this.cmdprint = new System.Windows.Forms.Button();
            this.cmdclear = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.ComPrintSheme = new System.Windows.Forms.ComboBox();
            this.cmddeleterows = new System.Windows.Forms.Button();
            this.ChkPrintWileSaving = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmdclose = new System.Windows.Forms.Button();
            this.clnslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnhome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnmobhome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnclient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnmobksa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnfax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClnINR = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnamtksa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnconversion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnprofit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uscLedgershow1 = new WindowsFormsApplication2.UserControles.UscLedgershow();
            this.totprofit = new WindowsFormsApplication2.Uscnuemerictextbox();
            this.txtKSA = new WindowsFormsApplication2.Uscnuemerictextbox();
            this.tXTindian = new WindowsFormsApplication2.Uscnuemerictextbox();
            this.txtfind = new WindowsFormsApplication2.Uscnuemerictextbox();
            this.txttodaysar = new WindowsFormsApplication2.Uscnuemerictextbox();
            this.panel1.SuspendLayout();
            this.PNLGRID.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridmain)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.txttodaysar);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.txtfind);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.LBLTODAYSAR);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dtdate);
            this.panel1.Controls.Add(this.CmdForward);
            this.panel1.Controls.Add(this.CmdBack);
            this.panel1.Controls.Add(this.txtvno);
            this.panel1.Controls.Add(this.label1);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Name = "panel2";
            // 
            // LBLTODAYSAR
            // 
            resources.ApplyResources(this.LBLTODAYSAR, "LBLTODAYSAR");
            this.LBLTODAYSAR.ForeColor = System.Drawing.Color.Blue;
            this.LBLTODAYSAR.Name = "LBLTODAYSAR";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // dtdate
            // 
            resources.ApplyResources(this.dtdate, "dtdate");
            this.dtdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtdate.Name = "dtdate";
            // 
            // CmdForward
            // 
            this.CmdForward.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.CmdForward, "CmdForward");
            this.CmdForward.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.CmdForward.Name = "CmdForward";
            this.CmdForward.TabStop = false;
            this.CmdForward.UseVisualStyleBackColor = false;
            this.CmdForward.Click += new System.EventHandler(this.CmdForward_Click);
            // 
            // CmdBack
            // 
            this.CmdBack.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.CmdBack, "CmdBack");
            this.CmdBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.CmdBack.Name = "CmdBack";
            this.CmdBack.TabStop = false;
            this.CmdBack.UseVisualStyleBackColor = false;
            this.CmdBack.Click += new System.EventHandler(this.CmdBack_Click);
            // 
            // txtvno
            // 
            this.txtvno.BackColor = System.Drawing.Color.White;
            resources.ApplyResources(this.txtvno, "txtvno");
            this.txtvno.Name = "txtvno";
            this.txtvno.ReadOnly = true;
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // PNLGRID
            // 
            this.PNLGRID.Controls.Add(this.uscLedgershow1);
            this.PNLGRID.Controls.Add(this.gridmain);
            resources.ApplyResources(this.PNLGRID, "PNLGRID");
            this.PNLGRID.Name = "PNLGRID";
            // 
            // gridmain
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.gridmain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gridmain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridmain.BackgroundColor = System.Drawing.Color.White;
            this.gridmain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridmain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            resources.ApplyResources(this.gridmain, "gridmain");
            this.gridmain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnslno,
            this.Clnhome,
            this.Clnmobhome,
            this.Clnclient,
            this.Clnmobksa,
            this.clnfax,
            this.ClnINR,
            this.Clnamtksa,
            this.clnconversion,
            this.Clnprofit});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridmain.DefaultCellStyle = dataGridViewCellStyle6;
            this.gridmain.EnableHeadersVisualStyles = false;
            this.gridmain.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.gridmain.Name = "gridmain";
            this.gridmain.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.ActiveCaption;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridmain.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.gridmain.RowHeadersVisible = false;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.MediumPurple;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            this.gridmain.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.gridmain.RowTemplate.Height = 30;
            this.gridmain.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridmain_CellLeave);
            this.gridmain.DoubleClick += new System.EventHandler(this.gridmain_DoubleClick);
            this.gridmain.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridmain_CellMouseEnter);
            this.gridmain.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.gridmain_EditingControlShowing_1);
            this.gridmain.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridmain_CellEnter);
            // 
            // cmdsave
            // 
            this.cmdsave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(152)))), ((int)(((byte)(152)))));
            this.cmdsave.FlatAppearance.BorderColor = System.Drawing.Color.White;
            resources.ApplyResources(this.cmdsave, "cmdsave");
            this.cmdsave.ForeColor = System.Drawing.Color.Black;
            this.cmdsave.Name = "cmdsave";
            this.cmdsave.UseVisualStyleBackColor = false;
            this.cmdsave.Click += new System.EventHandler(this.cmdsave_Click);
            // 
            // cmdprint
            // 
            this.cmdprint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(152)))), ((int)(((byte)(152)))));
            this.cmdprint.FlatAppearance.BorderColor = System.Drawing.Color.White;
            resources.ApplyResources(this.cmdprint, "cmdprint");
            this.cmdprint.ForeColor = System.Drawing.Color.Black;
            this.cmdprint.Name = "cmdprint";
            this.cmdprint.UseVisualStyleBackColor = false;
            this.cmdprint.Click += new System.EventHandler(this.cmdprint_Click);
            // 
            // cmdclear
            // 
            this.cmdclear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(152)))), ((int)(((byte)(152)))));
            this.cmdclear.FlatAppearance.BorderColor = System.Drawing.Color.White;
            resources.ApplyResources(this.cmdclear, "cmdclear");
            this.cmdclear.ForeColor = System.Drawing.Color.Black;
            this.cmdclear.Name = "cmdclear";
            this.cmdclear.UseVisualStyleBackColor = false;
            this.cmdclear.Click += new System.EventHandler(this.cmdclear_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Cornsilk;
            this.panel3.Controls.Add(this.cmdclose);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.ComPrintSheme);
            this.panel3.Controls.Add(this.cmddeleterows);
            this.panel3.Controls.Add(this.ChkPrintWileSaving);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.totprofit);
            this.panel3.Controls.Add(this.txtKSA);
            this.panel3.Controls.Add(this.tXTindian);
            this.panel3.Controls.Add(this.cmdclear);
            this.panel3.Controls.Add(this.cmdprint);
            this.panel3.Controls.Add(this.cmdsave);
            resources.ApplyResources(this.panel3, "panel3");
            this.panel3.Name = "panel3";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Name = "label6";
            // 
            // ComPrintSheme
            // 
            this.ComPrintSheme.BackColor = System.Drawing.Color.SeaShell;
            this.ComPrintSheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.ComPrintSheme, "ComPrintSheme");
            this.ComPrintSheme.ForeColor = System.Drawing.Color.Crimson;
            this.ComPrintSheme.FormattingEnabled = true;
            this.ComPrintSheme.Items.AddRange(new object[] {
            resources.GetString("ComPrintSheme.Items"),
            resources.GetString("ComPrintSheme.Items1"),
            resources.GetString("ComPrintSheme.Items2"),
            resources.GetString("ComPrintSheme.Items3")});
            this.ComPrintSheme.Name = "ComPrintSheme";
            // 
            // cmddeleterows
            // 
            this.cmddeleterows.BackColor = System.Drawing.Color.White;
            this.cmddeleterows.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            resources.ApplyResources(this.cmddeleterows, "cmddeleterows");
            this.cmddeleterows.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.cmddeleterows.Name = "cmddeleterows";
            this.cmddeleterows.UseVisualStyleBackColor = false;
            this.cmddeleterows.Click += new System.EventHandler(this.cmddeleterows_Click);
            // 
            // ChkPrintWileSaving
            // 
            resources.ApplyResources(this.ChkPrintWileSaving, "ChkPrintWileSaving");
            this.ChkPrintWileSaving.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.ChkPrintWileSaving.Checked = true;
            this.ChkPrintWileSaving.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkPrintWileSaving.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(91)))), ((int)(((byte)(91)))));
            this.ChkPrintWileSaving.FlatAppearance.BorderSize = 2;
            this.ChkPrintWileSaving.ForeColor = System.Drawing.Color.White;
            this.ChkPrintWileSaving.Name = "ChkPrintWileSaving";
            this.ChkPrintWileSaving.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label7.Name = "label7";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label8.Name = "label8";
            // 
            // cmdclose
            // 
            this.cmdclose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(152)))), ((int)(((byte)(152)))));
            this.cmdclose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            resources.ApplyResources(this.cmdclose, "cmdclose");
            this.cmdclose.ForeColor = System.Drawing.Color.Black;
            this.cmdclose.Name = "cmdclose";
            this.cmdclose.UseVisualStyleBackColor = false;
            this.cmdclose.Click += new System.EventHandler(this.cmdclose_Click);
            // 
            // clnslno
            // 
            this.clnslno.FillWeight = 41.70425F;
            resources.ApplyResources(this.clnslno, "clnslno");
            this.clnslno.Name = "clnslno";
            this.clnslno.ReadOnly = true;
            // 
            // Clnhome
            // 
            this.Clnhome.FillWeight = 181.3689F;
            resources.ApplyResources(this.Clnhome, "Clnhome");
            this.Clnhome.Name = "Clnhome";
            // 
            // Clnmobhome
            // 
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Berlin Sans FB", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Blue;
            this.Clnmobhome.DefaultCellStyle = dataGridViewCellStyle3;
            resources.ApplyResources(this.Clnmobhome, "Clnmobhome");
            this.Clnmobhome.Name = "Clnmobhome";
            this.Clnmobhome.ReadOnly = true;
            // 
            // Clnclient
            // 
            this.Clnclient.FillWeight = 186.3096F;
            resources.ApplyResources(this.Clnclient, "Clnclient");
            this.Clnclient.Name = "Clnclient";
            // 
            // Clnmobksa
            // 
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Berlin Sans FB", 8.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Blue;
            this.Clnmobksa.DefaultCellStyle = dataGridViewCellStyle4;
            resources.ApplyResources(this.Clnmobksa, "Clnmobksa");
            this.Clnmobksa.Name = "Clnmobksa";
            this.Clnmobksa.ReadOnly = true;
            // 
            // clnfax
            // 
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clnfax.DefaultCellStyle = dataGridViewCellStyle5;
            this.clnfax.FillWeight = 188.5628F;
            resources.ApplyResources(this.clnfax, "clnfax");
            this.clnfax.Name = "clnfax";
            // 
            // ClnINR
            // 
            resources.ApplyResources(this.ClnINR, "ClnINR");
            this.ClnINR.Name = "ClnINR";
            // 
            // Clnamtksa
            // 
            this.Clnamtksa.FillWeight = 76.36301F;
            resources.ApplyResources(this.Clnamtksa, "Clnamtksa");
            this.Clnamtksa.Name = "Clnamtksa";
            this.Clnamtksa.ReadOnly = true;
            // 
            // clnconversion
            // 
            this.clnconversion.FillWeight = 74.999F;
            resources.ApplyResources(this.clnconversion, "clnconversion");
            this.clnconversion.Name = "clnconversion";
            this.clnconversion.ReadOnly = true;
            // 
            // Clnprofit
            // 
            this.Clnprofit.FillWeight = 72.26614F;
            resources.ApplyResources(this.Clnprofit, "Clnprofit");
            this.Clnprofit.Name = "Clnprofit";
            this.Clnprofit.ReadOnly = true;
            // 
            // uscLedgershow1
            // 
            this.uscLedgershow1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(103)))), ((int)(((byte)(84)))));
            resources.ApplyResources(this.uscLedgershow1, "uscLedgershow1");
            this.uscLedgershow1.Name = "uscLedgershow1";
            // 
            // totprofit
            // 
            resources.ApplyResources(this.totprofit, "totprofit");
            this.totprofit.Name = "totprofit";
            // 
            // txtKSA
            // 
            resources.ApplyResources(this.txtKSA, "txtKSA");
            this.txtKSA.Name = "txtKSA";
            // 
            // tXTindian
            // 
            resources.ApplyResources(this.tXTindian, "tXTindian");
            this.tXTindian.Name = "tXTindian";
            // 
            // txtfind
            // 
            resources.ApplyResources(this.txtfind, "txtfind");
            this.txtfind.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txtfind.Name = "txtfind";
            this.txtfind.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtfind_PreviewKeyDown);
            // 
            // txttodaysar
            // 
            this.txttodaysar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            resources.ApplyResources(this.txttodaysar, "txttodaysar");
            this.txttodaysar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.txttodaysar.Name = "txttodaysar";
            this.txttodaysar.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txttodaysar_PreviewKeyDown);
            // 
            // FRMCOLLECTIONORDER
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.PNLGRID);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FRMCOLLECTIONORDER";
            this.Load += new System.EventHandler(this.FRMCOLLECTIONORDER_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.PNLGRID.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridmain)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel PNLGRID;
        private System.Windows.Forms.DataGridView gridmain;
        private System.Windows.Forms.Button CmdForward;
        private System.Windows.Forms.Button CmdBack;
        public System.Windows.Forms.TextBox txtvno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtdate;
        private System.Windows.Forms.Button cmdsave;
        private System.Windows.Forms.Button cmdprint;
        private System.Windows.Forms.Button cmdclear;
        private Uscnuemerictextbox tXTindian;
        private Uscnuemerictextbox txtKSA;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private Uscnuemerictextbox totprofit;
        private System.Windows.Forms.Button cmddeleterows;
        private System.Windows.Forms.CheckBox ChkPrintWileSaving;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox ComPrintSheme;
        private WindowsFormsApplication2.UserControles.UscLedgershow uscLedgershow1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label LBLTODAYSAR;
        private Uscnuemerictextbox txtfind;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private Uscnuemerictextbox txttodaysar;
        private System.Windows.Forms.Button cmdclose;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnhome;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnmobhome;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnclient;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnmobksa;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnfax;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClnINR;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnamtksa;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnconversion;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnprofit;
    }
}