namespace WindowsFormsApplication2
{
    partial class Frmjobreport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frmjobreport));
            this.chkalljob = new System.Windows.Forms.CheckBox();
            this.cmdshow = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.combworktype = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // chkalljob
            // 
            this.chkalljob.AutoSize = true;
            this.chkalljob.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkalljob.Font = new System.Drawing.Font("Nina", 8.25F, System.Drawing.FontStyle.Bold);
            this.chkalljob.ForeColor = System.Drawing.Color.MediumVioletRed;
            this.chkalljob.Location = new System.Drawing.Point(283, 12);
            this.chkalljob.Name = "chkalljob";
            this.chkalljob.Size = new System.Drawing.Size(36, 17);
            this.chkalljob.TabIndex = 0;
            this.chkalljob.Text = "All";
            this.chkalljob.UseVisualStyleBackColor = true;
            this.chkalljob.CheckedChanged += new System.EventHandler(this.chkalljob_CheckedChanged);
            // 
            // cmdshow
            // 
            this.cmdshow.BackColor = System.Drawing.Color.Transparent;
            this.cmdshow.BackgroundImage = global::WindowsFormsApplication2.Properties.Resources.JJ;
            this.cmdshow.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.cmdshow.FlatAppearance.BorderColor = System.Drawing.Color.LightPink;
            this.cmdshow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdshow.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.cmdshow.Location = new System.Drawing.Point(283, 100);
            this.cmdshow.Name = "cmdshow";
            this.cmdshow.Size = new System.Drawing.Size(52, 43);
            this.cmdshow.TabIndex = 142;
            this.cmdshow.Text = "Show";
            this.cmdshow.UseVisualStyleBackColor = false;
            this.cmdshow.Click += new System.EventHandler(this.cmdshow_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nina", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(61, 13);
            this.label1.TabIndex = 143;
            this.label1.Text = "Work Type";
            // 
            // combworktype
            // 
            this.combworktype.BackColor = System.Drawing.Color.LavenderBlush;
            this.combworktype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combworktype.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.combworktype.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combworktype.ForeColor = System.Drawing.Color.PaleVioletRed;
            this.combworktype.FormattingEnabled = true;
            this.combworktype.Location = new System.Drawing.Point(68, 49);
            this.combworktype.Name = "combworktype";
            this.combworktype.Size = new System.Drawing.Size(256, 25);
            this.combworktype.TabIndex = 144;
            // 
            // Frmjobreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(336, 145);
            this.Controls.Add(this.combworktype);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmdshow);
            this.Controls.Add(this.chkalljob);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Frmjobreport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frmjobreport";
            this.Load += new System.EventHandler(this.Frmjobreport_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkalljob;
        public System.Windows.Forms.Button cmdshow;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox combworktype;
    }
}