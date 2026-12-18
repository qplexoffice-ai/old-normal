namespace WindowsFormsApplication2
{
    partial class FrmToolKIT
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
            this.comfromdb = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // comfromdb
            // 
            this.comfromdb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.comfromdb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comfromdb.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.comfromdb.FormattingEnabled = true;
            this.comfromdb.Items.AddRange(new object[] {
            "CASH",
            "CREDIT",
            "CARD"});
            this.comfromdb.Location = new System.Drawing.Point(99, 12);
            this.comfromdb.Name = "comfromdb";
            this.comfromdb.Size = new System.Drawing.Size(204, 21);
            this.comfromdb.TabIndex = 29;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(12, 16);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(58, 17);
            this.label11.TabIndex = 30;
            this.label11.Text = "From DB";
            // 
            // FrmToolKIT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(504, 261);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.comfromdb);
            this.Name = "FrmToolKIT";
            this.Text = "Tool KIT";
            this.Load += new System.EventHandler(this.FrmToolKIT_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comfromdb;
        private System.Windows.Forms.Label label11;
    }
}