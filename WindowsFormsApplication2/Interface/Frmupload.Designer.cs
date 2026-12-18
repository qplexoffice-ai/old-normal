namespace WindowsFormsApplication2
{
    partial class Frmupload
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmupload));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.cmdupload = new System.Windows.Forms.Button();
            this.cmdclose = new System.Windows.Forms.Button();
            this.cmdretreive = new System.Windows.Forms.Button();
            this.cmdshow = new System.Windows.Forms.Button();
            this.cmdsave = new System.Windows.Forms.Button();
            this.chkallform = new System.Windows.Forms.CheckBox();
            this.comform = new System.Windows.Forms.ComboBox();
            this.Dtfrom = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtto = new System.Windows.Forms.DateTimePicker();
            this.panel2 = new System.Windows.Forms.Panel();
            this.gridmain = new System.Windows.Forms.DataGridView();
            this.Clndate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClnPC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnuser = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnform = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnvtype = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnvno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnmessage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ClnDatas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnstatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridmain)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.chkallform);
            this.panel1.Controls.Add(this.comform);
            this.panel1.Controls.Add(this.Dtfrom);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.dtto);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(948, 100);
            this.panel1.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.cmdupload);
            this.panel3.Controls.Add(this.cmdclose);
            this.panel3.Controls.Add(this.cmdretreive);
            this.panel3.Controls.Add(this.cmdshow);
            this.panel3.Controls.Add(this.cmdsave);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(630, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(318, 100);
            this.panel3.TabIndex = 186;
            // 
            // cmdupload
            // 
            this.cmdupload.BackColor = System.Drawing.Color.RoyalBlue;
            this.cmdupload.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.cmdupload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdupload.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdupload.ForeColor = System.Drawing.Color.White;
            this.cmdupload.Location = new System.Drawing.Point(144, 8);
            this.cmdupload.Name = "cmdupload";
            this.cmdupload.Size = new System.Drawing.Size(75, 31);
            this.cmdupload.TabIndex = 181;
            this.cmdupload.Text = "Upload";
            this.cmdupload.UseVisualStyleBackColor = false;
            this.cmdupload.Click += new System.EventHandler(this.cmdupload_Click);
            // 
            // cmdclose
            // 
            this.cmdclose.BackColor = System.Drawing.Color.RoyalBlue;
            this.cmdclose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.cmdclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdclose.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdclose.ForeColor = System.Drawing.Color.White;
            this.cmdclose.Location = new System.Drawing.Point(241, 8);
            this.cmdclose.Name = "cmdclose";
            this.cmdclose.Size = new System.Drawing.Size(75, 31);
            this.cmdclose.TabIndex = 180;
            this.cmdclose.Text = "Close";
            this.cmdclose.UseVisualStyleBackColor = false;
            this.cmdclose.Click += new System.EventHandler(this.cmdclose_Click);
            // 
            // cmdretreive
            // 
            this.cmdretreive.BackColor = System.Drawing.Color.RoyalBlue;
            this.cmdretreive.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.cmdretreive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdretreive.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdretreive.ForeColor = System.Drawing.Color.White;
            this.cmdretreive.Location = new System.Drawing.Point(7, 45);
            this.cmdretreive.Name = "cmdretreive";
            this.cmdretreive.Size = new System.Drawing.Size(118, 49);
            this.cmdretreive.TabIndex = 184;
            this.cmdretreive.Text = "Show Uploaded  Data  by Upload";
            this.cmdretreive.UseVisualStyleBackColor = false;
            this.cmdretreive.Click += new System.EventHandler(this.cmdretreive_Click);
            // 
            // cmdshow
            // 
            this.cmdshow.BackColor = System.Drawing.Color.RoyalBlue;
            this.cmdshow.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.cmdshow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdshow.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdshow.ForeColor = System.Drawing.Color.White;
            this.cmdshow.Location = new System.Drawing.Point(7, 8);
            this.cmdshow.Name = "cmdshow";
            this.cmdshow.Size = new System.Drawing.Size(118, 31);
            this.cmdshow.TabIndex = 182;
            this.cmdshow.Text = "Show Pending";
            this.cmdshow.UseVisualStyleBackColor = false;
            this.cmdshow.Click += new System.EventHandler(this.cmdshow_Click);
            // 
            // cmdsave
            // 
            this.cmdsave.BackColor = System.Drawing.Color.RoyalBlue;
            this.cmdsave.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.cmdsave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdsave.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdsave.ForeColor = System.Drawing.Color.White;
            this.cmdsave.Location = new System.Drawing.Point(243, 45);
            this.cmdsave.Name = "cmdsave";
            this.cmdsave.Size = new System.Drawing.Size(75, 31);
            this.cmdsave.TabIndex = 183;
            this.cmdsave.Text = "Save";
            this.cmdsave.UseVisualStyleBackColor = false;
            this.cmdsave.Visible = false;
            this.cmdsave.Click += new System.EventHandler(this.cmdsave_Click);
            // 
            // chkallform
            // 
            this.chkallform.AutoSize = true;
            this.chkallform.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkallform.ForeColor = System.Drawing.Color.Black;
            this.chkallform.Location = new System.Drawing.Point(512, 14);
            this.chkallform.Name = "chkallform";
            this.chkallform.Size = new System.Drawing.Size(41, 21);
            this.chkallform.TabIndex = 185;
            this.chkallform.Text = "All";
            this.chkallform.UseVisualStyleBackColor = true;
            this.chkallform.Visible = false;
            // 
            // comform
            // 
            this.comform.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comform.ForeColor = System.Drawing.Color.Purple;
            this.comform.FormattingEnabled = true;
            this.comform.Items.AddRange(new object[] {
            "Sales",
            "Sales Return",
            "Purchase Return"});
            this.comform.Location = new System.Drawing.Point(209, 41);
            this.comform.Name = "comform";
            this.comform.Size = new System.Drawing.Size(150, 25);
            this.comform.TabIndex = 179;
            // 
            // Dtfrom
            // 
            this.Dtfrom.CalendarFont = new System.Drawing.Font("DokChampa", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dtfrom.Font = new System.Drawing.Font("DokChampa", 9F, System.Drawing.FontStyle.Bold);
            this.Dtfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.Dtfrom.Location = new System.Drawing.Point(71, 12);
            this.Dtfrom.Name = "Dtfrom";
            this.Dtfrom.Size = new System.Drawing.Size(115, 24);
            this.Dtfrom.TabIndex = 176;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label5.Location = new System.Drawing.Point(212, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 15);
            this.label5.TabIndex = 178;
            this.label5.Text = "Form";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label6.Location = new System.Drawing.Point(16, 41);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(23, 15);
            this.label6.TabIndex = 175;
            this.label6.Text = "To";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label4.Location = new System.Drawing.Point(16, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(40, 15);
            this.label4.TabIndex = 174;
            this.label4.Text = "From";
            // 
            // dtto
            // 
            this.dtto.CalendarFont = new System.Drawing.Font("DokChampa", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtto.Font = new System.Drawing.Font("DokChampa", 9F, System.Drawing.FontStyle.Bold);
            this.dtto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtto.Location = new System.Drawing.Point(71, 40);
            this.dtto.Name = "dtto";
            this.dtto.Size = new System.Drawing.Size(115, 24);
            this.dtto.TabIndex = 177;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.gridmain);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 100);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(948, 456);
            this.panel2.TabIndex = 1;
            // 
            // gridmain
            // 
            this.gridmain.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.ForestGreen;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.gridmain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gridmain.BackgroundColor = System.Drawing.Color.White;
            this.gridmain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridmain.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
            this.gridmain.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridmain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gridmain.ColumnHeadersHeight = 31;
            this.gridmain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Clndate,
            this.ClnPC,
            this.Clnuser,
            this.Clnform,
            this.Clnvtype,
            this.Clnvno,
            this.Clnmessage,
            this.ClnDatas,
            this.Clnstatus,
            this.Clnselect});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.ForestGreen;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridmain.DefaultCellStyle = dataGridViewCellStyle3;
            this.gridmain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridmain.EnableHeadersVisualStyles = false;
            this.gridmain.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.gridmain.Location = new System.Drawing.Point(0, 0);
            this.gridmain.MultiSelect = false;
            this.gridmain.Name = "gridmain";
            this.gridmain.ReadOnly = true;
            this.gridmain.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.ActiveCaption;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridmain.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.gridmain.RowHeadersVisible = false;
            this.gridmain.RowHeadersWidth = 100;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.ForestGreen;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            this.gridmain.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.gridmain.RowTemplate.Height = 30;
            this.gridmain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridmain.Size = new System.Drawing.Size(948, 456);
            this.gridmain.TabIndex = 72;
            this.gridmain.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridmain_CellContentClick);
            // 
            // Clndate
            // 
            this.Clndate.HeaderText = "Date";
            this.Clndate.Name = "Clndate";
            this.Clndate.ReadOnly = true;
            this.Clndate.Width = 130;
            // 
            // ClnPC
            // 
            this.ClnPC.HeaderText = "Computer";
            this.ClnPC.Name = "ClnPC";
            this.ClnPC.ReadOnly = true;
            // 
            // Clnuser
            // 
            this.Clnuser.HeaderText = "User";
            this.Clnuser.Name = "Clnuser";
            this.Clnuser.ReadOnly = true;
            // 
            // Clnform
            // 
            this.Clnform.HeaderText = "Form";
            this.Clnform.Name = "Clnform";
            this.Clnform.ReadOnly = true;
            // 
            // Clnvtype
            // 
            this.Clnvtype.HeaderText = "Vtype";
            this.Clnvtype.Name = "Clnvtype";
            this.Clnvtype.ReadOnly = true;
            this.Clnvtype.Width = 50;
            // 
            // Clnvno
            // 
            this.Clnvno.HeaderText = "Vno";
            this.Clnvno.Name = "Clnvno";
            this.Clnvno.ReadOnly = true;
            this.Clnvno.Width = 70;
            // 
            // Clnmessage
            // 
            this.Clnmessage.HeaderText = "Message";
            this.Clnmessage.Name = "Clnmessage";
            this.Clnmessage.ReadOnly = true;
            this.Clnmessage.Width = 160;
            // 
            // ClnDatas
            // 
            this.ClnDatas.HeaderText = "Data";
            this.ClnDatas.Name = "ClnDatas";
            this.ClnDatas.ReadOnly = true;
            this.ClnDatas.Width = 250;
            // 
            // Clnstatus
            // 
            this.Clnstatus.HeaderText = "Status";
            this.Clnstatus.Name = "Clnstatus";
            this.Clnstatus.ReadOnly = true;
            // 
            // Clnselect
            // 
            this.Clnselect.HeaderText = "Choose";
            this.Clnselect.Name = "Clnselect";
            this.Clnselect.ReadOnly = true;
            // 
            // Frmupload
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(948, 556);
            this.ControlBox = false;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frmupload";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Upload";
            this.Load += new System.EventHandler(this.Frmupload_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridmain)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comform;
        private System.Windows.Forms.DateTimePicker Dtfrom;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtto;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button cmdretreive;
        private System.Windows.Forms.Button cmdsave;
        private System.Windows.Forms.Button cmdshow;
        private System.Windows.Forms.Button cmdupload;
        private System.Windows.Forms.Button cmdclose;
        public System.Windows.Forms.DataGridView gridmain;
        private System.Windows.Forms.CheckBox chkallform;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clndate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClnPC;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnuser;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnform;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnvtype;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnvno;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnmessage;
        private System.Windows.Forms.DataGridViewTextBoxColumn ClnDatas;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnstatus;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Clnselect;
        private System.Windows.Forms.Panel panel3;
    }
}