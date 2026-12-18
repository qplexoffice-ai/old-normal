namespace WindowsFormsApplication2
{
    partial class Frmcategorywisereport1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmcategorywisereport1));
            this.chkcatall = new System.Windows.Forms.CheckBox();
            this.cmdsecndcategory = new System.Windows.Forms.Button();
            this.cmdcateogysum = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.comcategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.DtTo = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.DtFrom = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.Gridmainlist = new System.Windows.Forms.DataGridView();
            this.clnname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Txtitemcategory = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmdclear = new System.Windows.Forms.Button();
            this.cmdmachine = new System.Windows.Forms.Button();
            this.cmdsatvithvno = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Gridmainlist)).BeginInit();
            this.SuspendLayout();
            // 
            // chkcatall
            // 
            this.chkcatall.AutoSize = true;
            this.chkcatall.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkcatall.ForeColor = System.Drawing.Color.SteelBlue;
            this.chkcatall.Location = new System.Drawing.Point(12, 40);
            this.chkcatall.Name = "chkcatall";
            this.chkcatall.Size = new System.Drawing.Size(48, 17);
            this.chkcatall.TabIndex = 202;
            this.chkcatall.Text = "ALL";
            this.chkcatall.UseVisualStyleBackColor = true;
            // 
            // cmdsecndcategory
            // 
            this.cmdsecndcategory.BackColor = System.Drawing.Color.SteelBlue;
            this.cmdsecndcategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdsecndcategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdsecndcategory.ForeColor = System.Drawing.Color.White;
            this.cmdsecndcategory.Location = new System.Drawing.Point(372, 111);
            this.cmdsecndcategory.Name = "cmdsecndcategory";
            this.cmdsecndcategory.Size = new System.Drawing.Size(182, 33);
            this.cmdsecndcategory.TabIndex = 201;
            this.cmdsecndcategory.Text = "Sales Category with item Summery";
            this.cmdsecndcategory.UseVisualStyleBackColor = false;
            this.cmdsecndcategory.Click += new System.EventHandler(this.cmdsecndcategory_Click);
            // 
            // cmdcateogysum
            // 
            this.cmdcateogysum.BackColor = System.Drawing.Color.SteelBlue;
            this.cmdcateogysum.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdcateogysum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdcateogysum.ForeColor = System.Drawing.Color.White;
            this.cmdcateogysum.Location = new System.Drawing.Point(372, 74);
            this.cmdcateogysum.Name = "cmdcateogysum";
            this.cmdcateogysum.Size = new System.Drawing.Size(182, 31);
            this.cmdcateogysum.TabIndex = 200;
            this.cmdcateogysum.Text = "Sales Category Summery";
            this.cmdcateogysum.UseVisualStyleBackColor = false;
            this.cmdcateogysum.Click += new System.EventHandler(this.cmdcateogysum_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(-52, 92);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 13);
            this.label5.TabIndex = 199;
            this.label5.Text = "Category";
            // 
            // comcategory
            // 
            this.comcategory.FormattingEnabled = true;
            this.comcategory.Items.AddRange(new object[] {
            "All",
            "cash",
            "Credit"});
            this.comcategory.Location = new System.Drawing.Point(562, 124);
            this.comcategory.Name = "comcategory";
            this.comcategory.Size = new System.Drawing.Size(208, 21);
            this.comcategory.TabIndex = 198;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(616, 108);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 203;
            this.label1.Text = "Category";
            // 
            // DtTo
            // 
            this.DtTo.CustomFormat = "dd/MM/yyyy hh:mm tt";
            this.DtTo.Font = new System.Drawing.Font("Rockwell", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DtTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DtTo.Location = new System.Drawing.Point(372, 34);
            this.DtTo.Name = "DtTo";
            this.DtTo.Size = new System.Drawing.Size(182, 23);
            this.DtTo.TabIndex = 205;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(331, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(19, 13);
            this.label2.TabIndex = 207;
            this.label2.Text = "To";
            // 
            // DtFrom
            // 
            this.DtFrom.CustomFormat = "dd/MM/yyyy hh:mm tt";
            this.DtFrom.Font = new System.Drawing.Font("Rockwell", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.DtFrom.Location = new System.Drawing.Point(372, 5);
            this.DtFrom.Name = "DtFrom";
            this.DtFrom.Size = new System.Drawing.Size(182, 23);
            this.DtFrom.TabIndex = 204;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(332, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 206;
            this.label3.Text = "From";
            // 
            // Gridmainlist
            // 
            this.Gridmainlist.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Gridmainlist.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.Gridmainlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Gridmainlist.ColumnHeadersVisible = false;
            this.Gridmainlist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnname});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.Gridmainlist.DefaultCellStyle = dataGridViewCellStyle3;
            this.Gridmainlist.EnableHeadersVisualStyles = false;
            this.Gridmainlist.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.Gridmainlist.Location = new System.Drawing.Point(73, 29);
            this.Gridmainlist.Name = "Gridmainlist";
            this.Gridmainlist.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Gridmainlist.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.Gridmainlist.RowHeadersVisible = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            this.Gridmainlist.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.Gridmainlist.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Gridmainlist.Size = new System.Drawing.Size(255, 137);
            this.Gridmainlist.TabIndex = 210;
            this.Gridmainlist.Visible = false;
            // 
            // clnname
            // 
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(221)))), ((int)(((byte)(204)))));
            this.clnname.DefaultCellStyle = dataGridViewCellStyle2;
            this.clnname.HeaderText = "Name";
            this.clnname.Name = "clnname";
            this.clnname.ReadOnly = true;
            this.clnname.Width = 350;
            // 
            // Txtitemcategory
            // 
            this.Txtitemcategory.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txtitemcategory.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Txtitemcategory.Location = new System.Drawing.Point(73, 3);
            this.Txtitemcategory.Name = "Txtitemcategory";
            this.Txtitemcategory.Size = new System.Drawing.Size(255, 25);
            this.Txtitemcategory.TabIndex = 208;
            this.Txtitemcategory.TextChanged += new System.EventHandler(this.Txtitemcategory_TextChanged);
            this.Txtitemcategory.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.Txtitemcategory_PreviewKeyDown);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(3, 6);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(64, 17);
            this.label13.TabIndex = 209;
            this.label13.Text = "Category";
            // 
            // cmdclear
            // 
            this.cmdclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.cmdclear.FlatAppearance.BorderSize = 3;
            this.cmdclear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdclear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdclear.ForeColor = System.Drawing.Color.SteelBlue;
            this.cmdclear.Location = new System.Drawing.Point(6, 63);
            this.cmdclear.Name = "cmdclear";
            this.cmdclear.Size = new System.Drawing.Size(58, 26);
            this.cmdclear.TabIndex = 211;
            this.cmdclear.Text = "Clear";
            this.cmdclear.UseVisualStyleBackColor = true;
            // 
            // cmdmachine
            // 
            this.cmdmachine.BackColor = System.Drawing.Color.DodgerBlue;
            this.cmdmachine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdmachine.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdmachine.ForeColor = System.Drawing.Color.White;
            this.cmdmachine.Location = new System.Drawing.Point(372, 150);
            this.cmdmachine.Name = "cmdmachine";
            this.cmdmachine.Size = new System.Drawing.Size(182, 33);
            this.cmdmachine.TabIndex = 212;
            this.cmdmachine.Text = "Weign machine details";
            this.cmdmachine.UseVisualStyleBackColor = false;
            this.cmdmachine.Click += new System.EventHandler(this.cmdmachine_Click);
            // 
            // cmdsatvithvno
            // 
            this.cmdsatvithvno.BackColor = System.Drawing.Color.DodgerBlue;
            this.cmdsatvithvno.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdsatvithvno.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdsatvithvno.ForeColor = System.Drawing.Color.White;
            this.cmdsatvithvno.Location = new System.Drawing.Point(372, 211);
            this.cmdsatvithvno.Name = "cmdsatvithvno";
            this.cmdsatvithvno.Size = new System.Drawing.Size(182, 11);
            this.cmdsatvithvno.TabIndex = 213;
            this.cmdsatvithvno.Text = "Category with bill details";
            this.cmdsatvithvno.UseVisualStyleBackColor = false;
            this.cmdsatvithvno.Visible = false;
            // 
            // Frmcategorywisereport1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(560, 249);
            this.Controls.Add(this.cmdsatvithvno);
            this.Controls.Add(this.cmdmachine);
            this.Controls.Add(this.cmdclear);
            this.Controls.Add(this.Gridmainlist);
            this.Controls.Add(this.Txtitemcategory);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.DtTo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DtFrom);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkcatall);
            this.Controls.Add(this.cmdsecndcategory);
            this.Controls.Add(this.cmdcateogysum);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comcategory);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Frmcategorywisereport1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Categorywisereport1";
            this.Load += new System.EventHandler(this.Frmcategorywisereport1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Gridmainlist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkcatall;
        private System.Windows.Forms.Button cmdsecndcategory;
        private System.Windows.Forms.Button cmdcateogysum;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comcategory;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.DateTimePicker DtTo;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.DateTimePicker DtFrom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView Gridmainlist;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnname;
        private System.Windows.Forms.TextBox Txtitemcategory;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button cmdclear;
        private System.Windows.Forms.Button cmdmachine;
        private System.Windows.Forms.Button cmdsatvithvno;
    }
}