namespace Soft
{
    partial class frmSaleRpt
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
            this.cborpt = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtDtFrom = new System.Windows.Forms.DateTimePicker();
            this.txtDtTo = new System.Windows.Forms.DateTimePicker();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cboparty = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cborpt
            // 
            this.cborpt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cborpt.FormattingEnabled = true;
            this.cborpt.Items.AddRange(new object[] {
            "Tax Invoice Register",
            "Sale Invoice Register",
            "Tax Register with Tax",
            "Sale Register with Tax",
            "Purchase Register"});
            this.cborpt.Location = new System.Drawing.Point(94, 27);
            this.cborpt.Name = "cborpt";
            this.cborpt.Size = new System.Drawing.Size(228, 23);
            this.cborpt.TabIndex = 0;
            this.cborpt.Text = "Tax Invoice Register";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 13);
            this.label2.TabIndex = 30;
            this.label2.Text = "Report Type  :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(93, 138);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(22, 13);
            this.label1.TabIndex = 226;
            this.label1.Text = "To";
            // 
            // txtDtFrom
            // 
            this.txtDtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtDtFrom.Location = new System.Drawing.Point(94, 115);
            this.txtDtFrom.Name = "txtDtFrom";
            this.txtDtFrom.Size = new System.Drawing.Size(86, 20);
            this.txtDtFrom.TabIndex = 1;
            // 
            // txtDtTo
            // 
            this.txtDtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtDtTo.Location = new System.Drawing.Point(94, 154);
            this.txtDtTo.Name = "txtDtTo";
            this.txtDtTo.Size = new System.Drawing.Size(86, 20);
            this.txtDtTo.TabIndex = 2;
            // 
            // cmdPrint
            // 
            this.cmdPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdPrint.Location = new System.Drawing.Point(94, 198);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(84, 43);
            this.cmdPrint.TabIndex = 3;
            this.cmdPrint.Text = "&Print";
            this.cmdPrint.UseVisualStyleBackColor = false;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdExit.Location = new System.Drawing.Point(184, 198);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(80, 43);
            this.cmdExit.TabIndex = 4;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = false;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cboparty
            // 
            this.cboparty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboparty.FormattingEnabled = true;
            this.cboparty.Location = new System.Drawing.Point(94, 60);
            this.cboparty.Name = "cboparty";
            this.cboparty.Size = new System.Drawing.Size(228, 23);
            this.cboparty.TabIndex = 227;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(14, 63);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 228;
            this.label3.Text = "Party Name  ";
            // 
            // frmSaleRpt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(363, 269);
            this.Controls.Add(this.cboparty);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.txtDtTo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtDtFrom);
            this.Controls.Add(this.cborpt);
            this.Controls.Add(this.label2);
            this.MaximizeBox = false;
            this.Name = "frmSaleRpt";
            this.Text = "Report List";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cborpt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker txtDtFrom;
        private System.Windows.Forms.DateTimePicker txtDtTo;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.ComboBox cboparty;
        private System.Windows.Forms.Label label3;
    }
}