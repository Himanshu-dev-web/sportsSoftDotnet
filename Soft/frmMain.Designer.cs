namespace Soft
{
    partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuCustomer = new System.Windows.Forms.ToolStripMenuItem();
            this.productMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.itemMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customerMasterToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productEnquiryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deliveryNoteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.invoiceCreationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saleInvoiceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.purchaseFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.challanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.refundVoucherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.paymentVoucherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.performaInvoiceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.receiptEntryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.debitNoteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.partyLedgerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saleRegisteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.partyLedherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitSoftwareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 626);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip.Size = new System.Drawing.Size(1343, 26);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(49, 20);
            this.toolStripStatusLabel.Text = "Status";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCustomer,
            this.productEnquiryToolStripMenuItem,
            this.aToolStripMenuItem,
            this.exitSoftwareToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1343, 28);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "Master";
            // 
            // mnuCustomer
            // 
            this.mnuCustomer.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.productMasterToolStripMenuItem,
            this.itemMasterToolStripMenuItem,
            this.customerMasterToolStripMenuItem});
            this.mnuCustomer.Name = "mnuCustomer";
            this.mnuCustomer.Size = new System.Drawing.Size(68, 24);
            this.mnuCustomer.Text = "Master";
            // 
            // productMasterToolStripMenuItem
            // 
            this.productMasterToolStripMenuItem.Name = "productMasterToolStripMenuItem";
            this.productMasterToolStripMenuItem.Size = new System.Drawing.Size(220, 26);
            this.productMasterToolStripMenuItem.Text = "Group Master...";
            this.productMasterToolStripMenuItem.Click += new System.EventHandler(this.productMasterToolStripMenuItem_Click);
            // 
            // itemMasterToolStripMenuItem
            // 
            this.itemMasterToolStripMenuItem.Name = "itemMasterToolStripMenuItem";
            this.itemMasterToolStripMenuItem.Size = new System.Drawing.Size(220, 26);
            this.itemMasterToolStripMenuItem.Text = "Item Master ...";
            this.itemMasterToolStripMenuItem.Click += new System.EventHandler(this.itemMasterToolStripMenuItem_Click_1);
            // 
            // customerMasterToolStripMenuItem
            // 
            this.customerMasterToolStripMenuItem.Name = "customerMasterToolStripMenuItem";
            this.customerMasterToolStripMenuItem.Size = new System.Drawing.Size(220, 26);
            this.customerMasterToolStripMenuItem.Text = "Customer Master ....";
            this.customerMasterToolStripMenuItem.Click += new System.EventHandler(this.menuCustomer_Click);
            // 
            // productEnquiryToolStripMenuItem
            // 
            this.productEnquiryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.deliveryNoteToolStripMenuItem,
            this.invoiceCreationToolStripMenuItem,
            this.saleInvoiceToolStripMenuItem,
            this.purchaseFormToolStripMenuItem,
            this.challanToolStripMenuItem,
            this.refundVoucherToolStripMenuItem,
            this.paymentVoucherToolStripMenuItem,
            this.performaInvoiceToolStripMenuItem,
            this.receiptEntryToolStripMenuItem,
            this.debitNoteToolStripMenuItem,
            this.partyLedgerToolStripMenuItem});
            this.productEnquiryToolStripMenuItem.Name = "productEnquiryToolStripMenuItem";
            this.productEnquiryToolStripMenuItem.Size = new System.Drawing.Size(98, 24);
            this.productEnquiryToolStripMenuItem.Text = "Transaction";
            // 
            // deliveryNoteToolStripMenuItem
            // 
            this.deliveryNoteToolStripMenuItem.Name = "deliveryNoteToolStripMenuItem";
            this.deliveryNoteToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.deliveryNoteToolStripMenuItem.Text = "Delivery Note ...";
            this.deliveryNoteToolStripMenuItem.Click += new System.EventHandler(this.deliveryNoteToolStripMenuItem_Click);
            // 
            // invoiceCreationToolStripMenuItem
            // 
            this.invoiceCreationToolStripMenuItem.Name = "invoiceCreationToolStripMenuItem";
            this.invoiceCreationToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.invoiceCreationToolStripMenuItem.Text = "Tax Invoice...";
            this.invoiceCreationToolStripMenuItem.Click += new System.EventHandler(this.invoiceCreationToolStripMenuItem_Click);
            // 
            // saleInvoiceToolStripMenuItem
            // 
            this.saleInvoiceToolStripMenuItem.Name = "saleInvoiceToolStripMenuItem";
            this.saleInvoiceToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.saleInvoiceToolStripMenuItem.Text = "Sale Invoice...";
            this.saleInvoiceToolStripMenuItem.Click += new System.EventHandler(this.saleInvoiceToolStripMenuItem_Click);
            // 
            // purchaseFormToolStripMenuItem
            // 
            this.purchaseFormToolStripMenuItem.Name = "purchaseFormToolStripMenuItem";
            this.purchaseFormToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.purchaseFormToolStripMenuItem.Text = "Purchase Form...";
            this.purchaseFormToolStripMenuItem.Click += new System.EventHandler(this.purchaseFormToolStripMenuItem_Click);
            // 
            // challanToolStripMenuItem
            // 
            this.challanToolStripMenuItem.Name = "challanToolStripMenuItem";
            this.challanToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.challanToolStripMenuItem.Text = "Challan...";
            this.challanToolStripMenuItem.Click += new System.EventHandler(this.challanToolStripMenuItem_Click);
            // 
            // refundVoucherToolStripMenuItem
            // 
            this.refundVoucherToolStripMenuItem.Name = "refundVoucherToolStripMenuItem";
            this.refundVoucherToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.refundVoucherToolStripMenuItem.Text = "Refund Voucher...";
            this.refundVoucherToolStripMenuItem.Click += new System.EventHandler(this.refundVoucherToolStripMenuItem_Click);
            // 
            // paymentVoucherToolStripMenuItem
            // 
            this.paymentVoucherToolStripMenuItem.Name = "paymentVoucherToolStripMenuItem";
            this.paymentVoucherToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.paymentVoucherToolStripMenuItem.Text = "Payment Voucher...";
            this.paymentVoucherToolStripMenuItem.Click += new System.EventHandler(this.paymentVoucherToolStripMenuItem_Click);
            // 
            // performaInvoiceToolStripMenuItem
            // 
            this.performaInvoiceToolStripMenuItem.Name = "performaInvoiceToolStripMenuItem";
            this.performaInvoiceToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.performaInvoiceToolStripMenuItem.Text = "Performa Invoice";
            this.performaInvoiceToolStripMenuItem.Click += new System.EventHandler(this.performaInvoiceToolStripMenuItem_Click);
            // 
            // receiptEntryToolStripMenuItem
            // 
            this.receiptEntryToolStripMenuItem.Name = "receiptEntryToolStripMenuItem";
            this.receiptEntryToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.receiptEntryToolStripMenuItem.Text = "Receipt Entry..";
            this.receiptEntryToolStripMenuItem.Click += new System.EventHandler(this.receiptEntryToolStripMenuItem_Click);
            // 
            // debitNoteToolStripMenuItem
            // 
            this.debitNoteToolStripMenuItem.Name = "debitNoteToolStripMenuItem";
            this.debitNoteToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.debitNoteToolStripMenuItem.Text = "Debit Note ..";
            this.debitNoteToolStripMenuItem.Click += new System.EventHandler(this.debitNoteToolStripMenuItem_Click);
            // 
            // partyLedgerToolStripMenuItem
            // 
            this.partyLedgerToolStripMenuItem.Name = "partyLedgerToolStripMenuItem";
            this.partyLedgerToolStripMenuItem.Size = new System.Drawing.Size(214, 26);
            this.partyLedgerToolStripMenuItem.Text = "Party Ledger...";
            this.partyLedgerToolStripMenuItem.Click += new System.EventHandler(this.partyLedgerToolStripMenuItem_Click);
            // 
            // aToolStripMenuItem
            // 
            this.aToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.saleRegisteToolStripMenuItem,
            this.partyLedherToolStripMenuItem});
            this.aToolStripMenuItem.Name = "aToolStripMenuItem";
            this.aToolStripMenuItem.Size = new System.Drawing.Size(118, 24);
            this.aToolStripMenuItem.Text = "Report Option";
            this.aToolStripMenuItem.Click += new System.EventHandler(this.aToolStripMenuItem_Click);
            // 
            // saleRegisteToolStripMenuItem
            // 
            this.saleRegisteToolStripMenuItem.Name = "saleRegisteToolStripMenuItem";
            this.saleRegisteToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.saleRegisteToolStripMenuItem.Text = "Register...";
            this.saleRegisteToolStripMenuItem.Click += new System.EventHandler(this.saleRegisteToolStripMenuItem_Click);
            // 
            // partyLedherToolStripMenuItem
            // 
            this.partyLedherToolStripMenuItem.Name = "partyLedherToolStripMenuItem";
            this.partyLedherToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.partyLedherToolStripMenuItem.Text = "Party Ledher...";
            this.partyLedherToolStripMenuItem.Visible = false;
            this.partyLedherToolStripMenuItem.Click += new System.EventHandler(this.partyLedherToolStripMenuItem_Click);
            // 
            // exitSoftwareToolStripMenuItem
            // 
            this.exitSoftwareToolStripMenuItem.Name = "exitSoftwareToolStripMenuItem";
            this.exitSoftwareToolStripMenuItem.Size = new System.Drawing.Size(110, 24);
            this.exitSoftwareToolStripMenuItem.Text = "Exit Software";
            this.exitSoftwareToolStripMenuItem.Click += new System.EventHandler(this.exitSoftwareToolStripMenuItem_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.ClientSize = new System.Drawing.Size(1343, 652);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMain";
            this.Text = "frmMain";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuCustomer;
        private System.Windows.Forms.ToolStripMenuItem customerMasterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productMasterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productEnquiryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem invoiceCreationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saleInvoiceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem challanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitSoftwareToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saleRegisteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem refundVoucherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem purchaseFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem paymentVoucherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem performaInvoiceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deliveryNoteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem receiptEntryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem partyLedherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem itemMasterToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem debitNoteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem partyLedgerToolStripMenuItem;
    }
}



