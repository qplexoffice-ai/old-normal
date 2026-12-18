namespace WindowsFormsApplication2
{
    partial class Frmcommissionrateset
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmcommissionrateset));
            this.TxtId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CmdClear = new System.Windows.Forms.Button();
            this.CmdSave = new System.Windows.Forms.Button();
            this.Gridmain = new System.Windows.Forms.DataGridView();
            this.Clnslno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnfrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clnrate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.dtdate = new System.Windows.Forms.DateTimePicker();
            this.txtrate = new WindowsFormsApplication2.Uscnormaltextbox();
            this.txtto = new WindowsFormsApplication2.Uscnormaltextbox();
            this.txtfrom = new WindowsFormsApplication2.Uscnormaltextbox();
            this.cmdfront = new System.Windows.Forms.Button();
            this.cmdback = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Gridmain)).BeginInit();
            this.SuspendLayout();
            // 
            // TxtId
            // 
            this.TxtId.Enabled = false;
            this.TxtId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtId.Location = new System.Drawing.Point(46, 4);
            this.TxtId.Margin = new System.Windows.Forms.Padding(4);
            this.TxtId.Name = "TxtId";
            this.TxtId.Size = new System.Drawing.Size(35, 20);
            this.TxtId.TabIndex = 133;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(609, 281);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 13);
            this.label1.TabIndex = 134;
            this.label1.Text = "Rate";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(609, 247);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(19, 13);
            this.label2.TabIndex = 135;
            this.label2.Text = "To";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(609, 212);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 136;
            this.label3.Text = "From";
            // 
            // CmdClear
            // 
            this.CmdClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.CmdClear.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.CmdClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.CmdClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CmdClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmdClear.ForeColor = System.Drawing.Color.Black;
            this.CmdClear.Location = new System.Drawing.Point(393, 257);
            this.CmdClear.Name = "CmdClear";
            this.CmdClear.Size = new System.Drawing.Size(69, 34);
            this.CmdClear.TabIndex = 137;
            this.CmdClear.Text = "Clear";
            this.CmdClear.UseVisualStyleBackColor = false;
            this.CmdClear.Click += new System.EventHandler(this.CmdClear_Click);
            // 
            // CmdSave
            // 
            this.CmdSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.CmdSave.FlatAppearance.BorderColor = System.Drawing.Color.Yellow;
            this.CmdSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.CmdSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CmdSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmdSave.ForeColor = System.Drawing.Color.Black;
            this.CmdSave.Location = new System.Drawing.Point(312, 257);
            this.CmdSave.Name = "CmdSave";
            this.CmdSave.Size = new System.Drawing.Size(69, 34);
            this.CmdSave.TabIndex = 138;
            this.CmdSave.Text = "Save";
            this.CmdSave.UseVisualStyleBackColor = false;
            this.CmdSave.Click += new System.EventHandler(this.CmdSave_Click);
            // 
            // Gridmain
            // 
            this.Gridmain.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Symbol", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Gridmain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.Gridmain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Gridmain.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Clnslno,
            this.Clnfrom,
            this.Clnto,
            this.Clnrate});
            this.Gridmain.GridColor = System.Drawing.Color.Red;
            this.Gridmain.Location = new System.Drawing.Point(3, 31);
            this.Gridmain.Name = "Gridmain";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Gridmain.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.Gridmain.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Blue;
            this.Gridmain.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.Gridmain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.Gridmain.Size = new System.Drawing.Size(466, 220);
            this.Gridmain.TabIndex = 142;
            this.Gridmain.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.Gridmain_EditingControlShowing);
            this.Gridmain.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.Gridmain_CellEnter);
            // 
            // Clnslno
            // 
            this.Clnslno.HeaderText = "No.";
            this.Clnslno.Name = "Clnslno";
            this.Clnslno.ReadOnly = true;
            this.Clnslno.Width = 30;
            // 
            // Clnfrom
            // 
            this.Clnfrom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Clnfrom.HeaderText = "From";
            this.Clnfrom.Name = "Clnfrom";
            this.Clnfrom.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // Clnto
            // 
            this.Clnto.HeaderText = "TO";
            this.Clnto.Name = "Clnto";
            this.Clnto.Width = 150;
            // 
            // Clnrate
            // 
            this.Clnrate.HeaderText = "Rate";
            this.Clnrate.Name = "Clnrate";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(275, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 13);
            this.label4.TabIndex = 144;
            this.label4.Text = "Date";
            // 
            // dtdate
            // 
            this.dtdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.dtdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtdate.Location = new System.Drawing.Point(324, 4);
            this.dtdate.Name = "dtdate";
            this.dtdate.Size = new System.Drawing.Size(138, 20);
            this.dtdate.TabIndex = 143;
            // 
            // txtrate
            // 
            this.txtrate.Location = new System.Drawing.Point(659, 281);
            this.txtrate.Name = "txtrate";
            this.txtrate.Size = new System.Drawing.Size(150, 23);
            this.txtrate.TabIndex = 141;
            // 
            // txtto
            // 
            this.txtto.Location = new System.Drawing.Point(659, 247);
            this.txtto.Name = "txtto";
            this.txtto.Size = new System.Drawing.Size(150, 23);
            this.txtto.TabIndex = 140;
            // 
            // txtfrom
            // 
            this.txtfrom.Location = new System.Drawing.Point(659, 212);
            this.txtfrom.Name = "txtfrom";
            this.txtfrom.Size = new System.Drawing.Size(150, 23);
            this.txtfrom.TabIndex = 139;
            // 
            // cmdfront
            // 
            this.cmdfront.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.cmdfront.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.cmdfront.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdfront.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdfront.Location = new System.Drawing.Point(88, 4);
            this.cmdfront.Name = "cmdfront";
            this.cmdfront.Size = new System.Drawing.Size(36, 23);
            this.cmdfront.TabIndex = 145;
            this.cmdfront.Text = ">";
            this.cmdfront.UseVisualStyleBackColor = false;
            this.cmdfront.Click += new System.EventHandler(this.cmdfront_Click);
            // 
            // cmdback
            // 
            this.cmdback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.cmdback.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.cmdback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdback.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdback.Location = new System.Drawing.Point(3, 2);
            this.cmdback.Name = "cmdback";
            this.cmdback.Size = new System.Drawing.Size(36, 23);
            this.cmdback.TabIndex = 146;
            this.cmdback.Text = "<";
            this.cmdback.UseVisualStyleBackColor = false;
            this.cmdback.Click += new System.EventHandler(this.cmdback_Click);
            // 
            // Frmcommissionrateset
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(474, 303);
            this.Controls.Add(this.cmdback);
            this.Controls.Add(this.cmdfront);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtdate);
            this.Controls.Add(this.Gridmain);
            this.Controls.Add(this.txtrate);
            this.Controls.Add(this.txtto);
            this.Controls.Add(this.txtfrom);
            this.Controls.Add(this.CmdSave);
            this.Controls.Add(this.CmdClear);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TxtId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Frmcommissionrateset";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Conversion";
            this.Load += new System.EventHandler(this.Frmcommissionrateset_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Gridmain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox TxtId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button CmdClear;
        private System.Windows.Forms.Button CmdSave;
        private Uscnormaltextbox txtfrom;
        private Uscnormaltextbox txtto;
        private Uscnormaltextbox txtrate;
        private System.Windows.Forms.DataGridView Gridmain;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtdate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnslno;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnfrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnrate;
        private System.Windows.Forms.Button cmdfront;
        private System.Windows.Forms.Button cmdback;
    }
}