namespace WindowsFormsApplication2
{
    partial class Frmsalesreportlatest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmsalesreportlatest));
            this.Pnltop = new System.Windows.Forms.Panel();
            this.CmdremoveSO = new System.Windows.Forms.Button();
            this.Lblreport = new System.Windows.Forms.Label();
            this.Cmdshow = new System.Windows.Forms.Button();
            this.Pnlgrid = new System.Windows.Forms.Panel();
            this.gridmain = new System.Windows.Forms.DataGridView();
            this.Pnltop.SuspendLayout();
            this.Pnlgrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridmain)).BeginInit();
            this.SuspendLayout();
            // 
            // Pnltop
            // 
            this.Pnltop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(246)))), ((int)(((byte)(214)))));
            this.Pnltop.Controls.Add(this.CmdremoveSO);
            this.Pnltop.Controls.Add(this.Lblreport);
            this.Pnltop.Controls.Add(this.Cmdshow);
            this.Pnltop.Dock = System.Windows.Forms.DockStyle.Top;
            this.Pnltop.Location = new System.Drawing.Point(0, 0);
            this.Pnltop.Name = "Pnltop";
            this.Pnltop.Size = new System.Drawing.Size(1268, 97);
            this.Pnltop.TabIndex = 0;
            // 
            // CmdremoveSO
            // 
            this.CmdremoveSO.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.CmdremoveSO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CmdremoveSO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmdremoveSO.Location = new System.Drawing.Point(296, 3);
            this.CmdremoveSO.Name = "CmdremoveSO";
            this.CmdremoveSO.Size = new System.Drawing.Size(93, 34);
            this.CmdremoveSO.TabIndex = 3;
            this.CmdremoveSO.Text = "Delete";
            this.CmdremoveSO.UseVisualStyleBackColor = false;
            this.CmdremoveSO.Click += new System.EventHandler(this.CmdremoveSO_Click);
            // 
            // Lblreport
            // 
            this.Lblreport.AutoSize = true;
            this.Lblreport.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lblreport.Location = new System.Drawing.Point(563, 54);
            this.Lblreport.Name = "Lblreport";
            this.Lblreport.Size = new System.Drawing.Size(85, 29);
            this.Lblreport.TabIndex = 1;
            this.Lblreport.Text = "label1";
            // 
            // Cmdshow
            // 
            this.Cmdshow.Dock = System.Windows.Forms.DockStyle.Right;
            this.Cmdshow.Font = new System.Drawing.Font("Calibri", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cmdshow.Location = new System.Drawing.Point(1193, 0);
            this.Cmdshow.Name = "Cmdshow";
            this.Cmdshow.Size = new System.Drawing.Size(75, 97);
            this.Cmdshow.TabIndex = 0;
            this.Cmdshow.Text = "Show";
            this.Cmdshow.UseVisualStyleBackColor = true;
            // 
            // Pnlgrid
            // 
            this.Pnlgrid.Controls.Add(this.gridmain);
            this.Pnlgrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Pnlgrid.Location = new System.Drawing.Point(0, 97);
            this.Pnlgrid.Name = "Pnlgrid";
            this.Pnlgrid.Size = new System.Drawing.Size(1268, 527);
            this.Pnlgrid.TabIndex = 1;
            // 
            // gridmain
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            this.gridmain.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.gridmain.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridmain.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(246)))), ((int)(((byte)(214)))));
            this.gridmain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridmain.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
            this.gridmain.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridmain.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.gridmain.ColumnHeadersHeight = 40;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(246)))), ((int)(((byte)(214)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.Red;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridmain.DefaultCellStyle = dataGridViewCellStyle3;
            this.gridmain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridmain.EnableHeadersVisualStyles = false;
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
            this.gridmain.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridmain.Size = new System.Drawing.Size(1268, 527);
            this.gridmain.TabIndex = 2;
            this.gridmain.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.gridmain_CellMouseDoubleClick);
            // 
            // Frmsalesreportlatest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1268, 624);
            this.Controls.Add(this.Pnlgrid);
            this.Controls.Add(this.Pnltop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Frmsalesreportlatest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Report";
            this.Load += new System.EventHandler(this.Frmsalesreportlatest_Load);
            this.Pnltop.ResumeLayout(false);
            this.Pnltop.PerformLayout();
            this.Pnlgrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridmain)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Pnltop;
        private System.Windows.Forms.Panel Pnlgrid;
        public System.Windows.Forms.DataGridView gridmain;
        private System.Windows.Forms.Button Cmdshow;
        private System.Windows.Forms.Label Lblreport;
        private System.Windows.Forms.Button CmdremoveSO;
    }
}