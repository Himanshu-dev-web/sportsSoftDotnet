namespace Soft
{
    partial class frmDeliveryNote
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
            this.txtpan = new System.Windows.Forms.TextBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.label15 = new System.Windows.Forms.Label();
            this.txtGST_billto = new System.Windows.Forms.TextBox();
            this.txtStateCode_billto = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtState_billto = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtAddress_billto = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtName_billto = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtGrNo = new System.Windows.Forms.TextBox();
            this.txtPONo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtpodate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txtInvNo = new System.Windows.Forms.TextBox();
            this.txtinvdate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtGRDate = new System.Windows.Forms.DateTimePicker();
            this.label16 = new System.Windows.Forms.Label();
            this.txtGST_Shippto = new System.Windows.Forms.TextBox();
            this.txtStateCode_shippto = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txtState_shippto = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtAddress_Shippto = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtName_Shippto = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cmdRef = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.cboTarifinst = new System.Windows.Forms.ComboBox();
            this.label28 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // txtpan
            // 
            this.txtpan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpan.Location = new System.Drawing.Point(263, 164);
            this.txtpan.MaxLength = 50;
            this.txtpan.Name = "txtpan";
            this.txtpan.Size = new System.Drawing.Size(137, 20);
            this.txtpan.TabIndex = 386;
            // 
            // dgv
            // 
            this.dgv.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.dgv.Location = new System.Drawing.Point(6, 244);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(981, 227);
            this.dgv.TabIndex = 9;
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            this.dgv.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEndEdit);
            this.dgv.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_KeyDown);
            this.dgv.KeyUp += new System.Windows.Forms.KeyEventHandler(this.dgv_KeyUp);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(3, 166);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(53, 13);
            this.label15.TabIndex = 377;
            this.label15.Text = "GSTIN :";
            // 
            // txtGST_billto
            // 
            this.txtGST_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_billto.Location = new System.Drawing.Point(101, 165);
            this.txtGST_billto.MaxLength = 50;
            this.txtGST_billto.Name = "txtGST_billto";
            this.txtGST_billto.Size = new System.Drawing.Size(156, 20);
            this.txtGST_billto.TabIndex = 380;
            // 
            // txtStateCode_billto
            // 
            this.txtStateCode_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_billto.Location = new System.Drawing.Point(335, 190);
            this.txtStateCode_billto.MaxLength = 50;
            this.txtStateCode_billto.Name = "txtStateCode_billto";
            this.txtStateCode_billto.Size = new System.Drawing.Size(65, 20);
            this.txtStateCode_billto.TabIndex = 382;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(257, 192);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(78, 13);
            this.label13.TabIndex = 376;
            this.label13.Text = "State Code :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(3, 188);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(45, 13);
            this.label14.TabIndex = 375;
            this.label14.Text = "State :";
            // 
            // txtState_billto
            // 
            this.txtState_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_billto.Location = new System.Drawing.Point(101, 190);
            this.txtState_billto.MaxLength = 50;
            this.txtState_billto.Name = "txtState_billto";
            this.txtState_billto.Size = new System.Drawing.Size(156, 20);
            this.txtState_billto.TabIndex = 381;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(3, 142);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(60, 13);
            this.label11.TabIndex = 374;
            this.label11.Text = "Address :";
            // 
            // txtAddress_billto
            // 
            this.txtAddress_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_billto.Location = new System.Drawing.Point(101, 140);
            this.txtAddress_billto.MaxLength = 50;
            this.txtAddress_billto.Name = "txtAddress_billto";
            this.txtAddress_billto.Size = new System.Drawing.Size(299, 20);
            this.txtAddress_billto.TabIndex = 379;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(3, 118);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(51, 13);
            this.label12.TabIndex = 373;
            this.label12.Text = "Name  :";
            // 
            // txtName_billto
            // 
            this.txtName_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName_billto.Location = new System.Drawing.Point(101, 116);
            this.txtName_billto.MaxLength = 50;
            this.txtName_billto.Name = "txtName_billto";
            this.txtName_billto.Size = new System.Drawing.Size(299, 20);
            this.txtName_billto.TabIndex = 7;
            this.txtName_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_billto_KeyDown);
            this.txtName_billto.Leave += new System.EventHandler(this.txtName_billto_Leave);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.PeachPuff;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(103, 97);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 16);
            this.label9.TabIndex = 372;
            this.label9.Text = "Ordered By :-";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(-1, 61);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(56, 13);
            this.label8.TabIndex = 371;
            this.label8.Text = "Gr. No. :";
            // 
            // txtGrNo
            // 
            this.txtGrNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrNo.Location = new System.Drawing.Point(102, 60);
            this.txtGrNo.MaxLength = 10;
            this.txtGrNo.Name = "txtGrNo";
            this.txtGrNo.Size = new System.Drawing.Size(82, 20);
            this.txtGrNo.TabIndex = 4;
            this.txtGrNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGrNo_KeyDown);
            // 
            // txtPONo
            // 
            this.txtPONo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPONo.Location = new System.Drawing.Point(102, 35);
            this.txtPONo.MaxLength = 10;
            this.txtPONo.Name = "txtPONo";
            this.txtPONo.Size = new System.Drawing.Size(82, 20);
            this.txtPONo.TabIndex = 2;
            this.txtPONo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPONo_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(-1, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 368;
            this.label2.Text = "PO. No.  :";
            // 
            // txtpodate
            // 
            this.txtpodate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtpodate.Location = new System.Drawing.Point(273, 32);
            this.txtpodate.Name = "txtpodate";
            this.txtpodate.Size = new System.Drawing.Size(86, 20);
            this.txtpodate.TabIndex = 3;
            this.txtpodate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpodate_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(0, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 13);
            this.label5.TabIndex = 367;
            this.label5.Text = "Packing Slip No:";
            // 
            // txtInvNo
            // 
            this.txtInvNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInvNo.Location = new System.Drawing.Point(102, 11);
            this.txtInvNo.MaxLength = 10;
            this.txtInvNo.Name = "txtInvNo";
            this.txtInvNo.Size = new System.Drawing.Size(82, 20);
            this.txtInvNo.TabIndex = 0;
            this.txtInvNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvNo_KeyDown);
            this.txtInvNo.Leave += new System.EventHandler(this.txtInvNo_Leave);
            // 
            // txtinvdate
            // 
            this.txtinvdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtinvdate.Location = new System.Drawing.Point(273, 9);
            this.txtinvdate.Name = "txtinvdate";
            this.txtinvdate.Size = new System.Drawing.Size(86, 20);
            this.txtinvdate.TabIndex = 1;
            this.txtinvdate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinvdate_KeyDown);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(220, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 388;
            this.label4.Text = "Date :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(220, 39);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 13);
            this.label6.TabIndex = 389;
            this.label6.Text = "Date :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(221, 61);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(42, 13);
            this.label7.TabIndex = 391;
            this.label7.Text = "Date :";
            // 
            // txtGRDate
            // 
            this.txtGRDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtGRDate.Location = new System.Drawing.Point(273, 61);
            this.txtGRDate.Name = "txtGRDate";
            this.txtGRDate.Size = new System.Drawing.Size(86, 20);
            this.txtGRDate.TabIndex = 5;
            this.txtGRDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGRDate_KeyDown);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(423, 167);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(53, 13);
            this.label16.TabIndex = 398;
            this.label16.Text = "GSTIN :";
            // 
            // txtGST_Shippto
            // 
            this.txtGST_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_Shippto.Location = new System.Drawing.Point(529, 166);
            this.txtGST_Shippto.MaxLength = 50;
            this.txtGST_Shippto.Name = "txtGST_Shippto";
            this.txtGST_Shippto.Size = new System.Drawing.Size(156, 20);
            this.txtGST_Shippto.TabIndex = 400;
            // 
            // txtStateCode_shippto
            // 
            this.txtStateCode_shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_shippto.Location = new System.Drawing.Point(763, 191);
            this.txtStateCode_shippto.MaxLength = 50;
            this.txtStateCode_shippto.Name = "txtStateCode_shippto";
            this.txtStateCode_shippto.Size = new System.Drawing.Size(62, 20);
            this.txtStateCode_shippto.TabIndex = 402;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(685, 193);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(78, 13);
            this.label17.TabIndex = 397;
            this.label17.Text = "State Code :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(423, 189);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(45, 13);
            this.label18.TabIndex = 396;
            this.label18.Text = "State :";
            // 
            // txtState_shippto
            // 
            this.txtState_shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_shippto.Location = new System.Drawing.Point(529, 191);
            this.txtState_shippto.MaxLength = 50;
            this.txtState_shippto.Name = "txtState_shippto";
            this.txtState_shippto.Size = new System.Drawing.Size(156, 20);
            this.txtState_shippto.TabIndex = 401;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(422, 142);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(60, 13);
            this.label19.TabIndex = 395;
            this.label19.Text = "Address :";
            // 
            // txtAddress_Shippto
            // 
            this.txtAddress_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_Shippto.Location = new System.Drawing.Point(529, 141);
            this.txtAddress_Shippto.MaxLength = 50;
            this.txtAddress_Shippto.Name = "txtAddress_Shippto";
            this.txtAddress_Shippto.Size = new System.Drawing.Size(299, 20);
            this.txtAddress_Shippto.TabIndex = 399;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(422, 119);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(51, 13);
            this.label20.TabIndex = 394;
            this.label20.Text = "Name  :";
            // 
            // txtName_Shippto
            // 
            this.txtName_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName_Shippto.Location = new System.Drawing.Point(529, 117);
            this.txtName_Shippto.MaxLength = 50;
            this.txtName_Shippto.Name = "txtName_Shippto";
            this.txtName_Shippto.Size = new System.Drawing.Size(299, 20);
            this.txtName_Shippto.TabIndex = 8;
            this.txtName_Shippto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_Shippto_KeyDown);
            this.txtName_Shippto.Leave += new System.EventHandler(this.txtName_Shippto_Leave);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.PeachPuff;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(422, 97);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(103, 16);
            this.label10.TabIndex = 393;
            this.label10.Text = "Delivered To ";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(12, 555);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(204, 15);
            this.label33.TabIndex = 409;
            this.label33.Text = "For Delete Row Press Delete Button Then Save";
            // 
            // cmdDelete
            // 
            this.cmdDelete.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdDelete.Location = new System.Drawing.Point(191, 490);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(83, 43);
            this.cmdDelete.TabIndex = 11;
            this.cmdDelete.Text = "&Delete";
            this.cmdDelete.UseVisualStyleBackColor = false;
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // cmdPrint
            // 
            this.cmdPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdPrint.Location = new System.Drawing.Point(276, 490);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(84, 43);
            this.cmdPrint.TabIndex = 12;
            this.cmdPrint.Text = "&Print Delivery Challan";
            this.cmdPrint.UseVisualStyleBackColor = false;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdExit.Location = new System.Drawing.Point(454, 490);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(80, 43);
            this.cmdExit.TabIndex = 14;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = false;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdRef
            // 
            this.cmdRef.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdRef.Location = new System.Drawing.Point(15, 490);
            this.cmdRef.Name = "cmdRef";
            this.cmdRef.Size = new System.Drawing.Size(86, 43);
            this.cmdRef.TabIndex = 13;
            this.cmdRef.Text = "&Refresh";
            this.cmdRef.UseVisualStyleBackColor = false;
            this.cmdRef.Click += new System.EventHandler(this.cmdRef_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdSave.Location = new System.Drawing.Point(104, 490);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(85, 43);
            this.cmdSave.TabIndex = 10;
            this.cmdSave.Text = "&Save";
            this.cmdSave.UseVisualStyleBackColor = false;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // cboTarifinst
            // 
            this.cboTarifinst.FormattingEnabled = true;
            this.cboTarifinst.Location = new System.Drawing.Point(530, 60);
            this.cboTarifinst.Name = "cboTarifinst";
            this.cboTarifinst.Size = new System.Drawing.Size(298, 21);
            this.cboTarifinst.TabIndex = 6;
            this.cboTarifinst.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cboTarifinst_KeyDown);
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(421, 63);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(120, 13);
            this.label28.TabIndex = 410;
            this.label28.Text = "Traffic Instruction  :";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(364, 490);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(84, 43);
            this.button1.TabIndex = 411;
            this.button1.Text = "&Print Packing List";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmDeliveryNote
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 596);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cboTarifinst);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.label33);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdRef);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.txtGST_Shippto);
            this.Controls.Add(this.txtStateCode_shippto);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.txtState_shippto);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.txtAddress_Shippto);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txtName_Shippto);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtGRDate);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtinvdate);
            this.Controls.Add(this.txtpan);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtGST_billto);
            this.Controls.Add(this.txtStateCode_billto);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtState_billto);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtAddress_billto);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtName_billto);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtGrNo);
            this.Controls.Add(this.txtPONo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtpodate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtInvNo);
            this.Name = "frmDeliveryNote";
            this.Text = "Delivery Note";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtpan;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtGST_billto;
        private System.Windows.Forms.TextBox txtStateCode_billto;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtState_billto;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtAddress_billto;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtName_billto;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtGrNo;
        private System.Windows.Forms.TextBox txtPONo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker txtpodate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtInvNo;
        private System.Windows.Forms.DateTimePicker txtinvdate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker txtGRDate;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtGST_Shippto;
        private System.Windows.Forms.TextBox txtStateCode_shippto;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtState_shippto;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtAddress_Shippto;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtName_Shippto;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.Button cmdRef;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.ComboBox cboTarifinst;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Button button1;
    }
}