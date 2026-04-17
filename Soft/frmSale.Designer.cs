namespace Soft
{
    partial class frmSale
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
            this.label5 = new System.Windows.Forms.Label();
            this.txtInvNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtInvDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.txtState = new System.Windows.Forms.TextBox();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtStateCode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTransMode = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtVehicle = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtPlaceofSupply = new System.Windows.Forms.TextBox();
            this.txtDateSupply = new System.Windows.Forms.MaskedTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtAddress_billto = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtName_billto = new System.Windows.Forms.TextBox();
            this.txtStateCode_billto = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtState_billto = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtGST_billto = new System.Windows.Forms.TextBox();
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
            this.dgv = new System.Windows.Forms.DataGridView();
            this.label21 = new System.Windows.Forms.Label();
            this.txtTAmt_BeforTax = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.txtAmt_CGST = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtAmt_SGST = new System.Windows.Forms.TextBox();
            this.txtAmt_IGST = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtTaxAmt_GST = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.txtTAmt_AfterTax = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.cmdDelete = new System.Windows.Forms.Button();
            this.cmdPrint = new System.Windows.Forms.Button();
            this.cmdExit = new System.Windows.Forms.Button();
            this.cmdRef = new System.Windows.Forms.Button();
            this.cmdSave = new System.Windows.Forms.Button();
            this.check_IGST = new System.Windows.Forms.CheckBox();
            this.lblBillDt = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.cboinvtype = new System.Windows.Forms.ComboBox();
            this.label28 = new System.Windows.Forms.Label();
            this.txtwords = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.txtTotalValue = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.txtroundoff = new System.Windows.Forms.TextBox();
            this.txtpan = new System.Windows.Forms.TextBox();
            this.label31 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label32 = new System.Windows.Forms.Label();
            this.txtcartage = new System.Windows.Forms.TextBox();
            this.label33 = new System.Windows.Forms.Label();
            this.checkPV1 = new System.Windows.Forms.CheckBox();
            this.txtrem = new System.Windows.Forms.TextBox();
            this.label34 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.txtpkcharges = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.txtTaxableValue = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(4, 25);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 17);
            this.label5.TabIndex = 12;
            this.label5.Text = "Invoice No :";
            // 
            // txtInvNo
            // 
            this.txtInvNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInvNo.Location = new System.Drawing.Point(128, 25);
            this.txtInvNo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtInvNo.MaxLength = 50;
            this.txtInvNo.Name = "txtInvNo";
            this.txtInvNo.Size = new System.Drawing.Size(109, 22);
            this.txtInvNo.TabIndex = 100;
            this.txtInvNo.TextChanged += new System.EventHandler(this.txtInvNo_TextChanged);
            this.txtInvNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvNo_KeyDown);
            this.txtInvNo.Leave += new System.EventHandler(this.txtInvNo_Leave);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(4, 59);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 17);
            this.label2.TabIndex = 28;
            this.label2.Text = "Invoice Date  :";
            // 
            // txtInvDate
            // 
            this.txtInvDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtInvDate.Location = new System.Drawing.Point(128, 54);
            this.txtInvDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtInvDate.Name = "txtInvDate";
            this.txtInvDate.Size = new System.Drawing.Size(113, 22);
            this.txtInvDate.TabIndex = 0;
            this.txtInvDate.ValueChanged += new System.EventHandler(this.txtInvDate_ValueChanged);
            this.txtInvDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvDate_KeyDown);
            this.txtInvDate.Leave += new System.EventHandler(this.txtInvDate_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 86);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 17);
            this.label1.TabIndex = 30;
            this.label1.Text = "State :";
            // 
            // txtState
            // 
            this.txtState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState.Location = new System.Drawing.Point(128, 84);
            this.txtState.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtState.MaxLength = 50;
            this.txtState.Name = "txtState";
            this.txtState.Size = new System.Drawing.Size(207, 22);
            this.txtState.TabIndex = 2;
            this.txtState.Text = "UTTAR PRADESH";
            this.txtState.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtState_KeyDown);
            this.txtState.Leave += new System.EventHandler(this.txtState_Leave);
            // 
            // txtCity
            // 
            this.txtCity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCity.Location = new System.Drawing.Point(128, 112);
            this.txtCity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCity.MaxLength = 50;
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(207, 22);
            this.txtCity.TabIndex = 100;
            this.txtCity.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(336, 87);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 17);
            this.label3.TabIndex = 32;
            this.label3.Text = "State Code :";
            // 
            // txtStateCode
            // 
            this.txtStateCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode.Location = new System.Drawing.Point(440, 85);
            this.txtStateCode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtStateCode.MaxLength = 50;
            this.txtStateCode.Name = "txtStateCode";
            this.txtStateCode.Size = new System.Drawing.Size(87, 22);
            this.txtStateCode.TabIndex = 99;
            this.txtStateCode.Text = "09";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(597, 27);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(133, 17);
            this.label4.TabIndex = 35;
            this.label4.Text = "Transport Mode :";
            // 
            // txtTransMode
            // 
            this.txtTransMode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransMode.Location = new System.Drawing.Point(744, 25);
            this.txtTransMode.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTransMode.MaxLength = 50;
            this.txtTransMode.Name = "txtTransMode";
            this.txtTransMode.Size = new System.Drawing.Size(254, 22);
            this.txtTransMode.TabIndex = 3;
            this.txtTransMode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTransMode_KeyDown);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(597, 55);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(132, 17);
            this.label6.TabIndex = 37;
            this.label6.Text = "Vehicle Number :";
            // 
            // txtVehicle
            // 
            this.txtVehicle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVehicle.Location = new System.Drawing.Point(744, 53);
            this.txtVehicle.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtVehicle.MaxLength = 50;
            this.txtVehicle.Name = "txtVehicle";
            this.txtVehicle.Size = new System.Drawing.Size(254, 22);
            this.txtVehicle.TabIndex = 4;
            this.txtVehicle.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVehicle_KeyDown);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(597, 81);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(125, 17);
            this.label7.TabIndex = 39;
            this.label7.Text = "Date of Supply :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(597, 112);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(131, 17);
            this.label8.TabIndex = 41;
            this.label8.Text = "Place of Supply :";
            // 
            // txtPlaceofSupply
            // 
            this.txtPlaceofSupply.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlaceofSupply.Location = new System.Drawing.Point(744, 111);
            this.txtPlaceofSupply.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPlaceofSupply.MaxLength = 50;
            this.txtPlaceofSupply.Name = "txtPlaceofSupply";
            this.txtPlaceofSupply.Size = new System.Drawing.Size(207, 22);
            this.txtPlaceofSupply.TabIndex = 6;
            this.txtPlaceofSupply.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPlaceofSupply_KeyDown);
            // 
            // txtDateSupply
            // 
            this.txtDateSupply.Location = new System.Drawing.Point(744, 81);
            this.txtDateSupply.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDateSupply.Mask = "00/00/0000";
            this.txtDateSupply.Name = "txtDateSupply";
            this.txtDateSupply.Size = new System.Drawing.Size(103, 22);
            this.txtDateSupply.TabIndex = 5;
            this.txtDateSupply.ValidatingType = typeof(System.DateTime);
            this.txtDateSupply.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDateSupply_KeyDown);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.PeachPuff;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(11, 143);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(532, 20);
            this.label9.TabIndex = 46;
            this.label9.Text = "                          Details of Receiver | Bill to :                     ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.PeachPuff;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(596, 143);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(567, 20);
            this.label10.TabIndex = 47;
            this.label10.Text = "                       Details of Consignee | Shipped to :                     ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(4, 201);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(77, 17);
            this.label11.TabIndex = 51;
            this.label11.Text = "Address :";
            // 
            // txtAddress_billto
            // 
            this.txtAddress_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_billto.Location = new System.Drawing.Point(133, 198);
            this.txtAddress_billto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAddress_billto.MaxLength = 50;
            this.txtAddress_billto.Name = "txtAddress_billto";
            this.txtAddress_billto.Size = new System.Drawing.Size(398, 22);
            this.txtAddress_billto.TabIndex = 89;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(4, 171);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(64, 17);
            this.label12.TabIndex = 49;
            this.label12.Text = "Name  :";
            // 
            // txtName_billto
            // 
            this.txtName_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName_billto.Location = new System.Drawing.Point(133, 169);
            this.txtName_billto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtName_billto.MaxLength = 50;
            this.txtName_billto.Name = "txtName_billto";
            this.txtName_billto.Size = new System.Drawing.Size(398, 22);
            this.txtName_billto.TabIndex = 7;
            this.txtName_billto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_billto_KeyDown);
            this.txtName_billto.Leave += new System.EventHandler(this.txtName_billto_Leave);
            // 
            // txtStateCode_billto
            // 
            this.txtStateCode_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_billto.Location = new System.Drawing.Point(445, 260);
            this.txtStateCode_billto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtStateCode_billto.MaxLength = 50;
            this.txtStateCode_billto.Name = "txtStateCode_billto";
            this.txtStateCode_billto.Size = new System.Drawing.Size(86, 22);
            this.txtStateCode_billto.TabIndex = 92;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(341, 262);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(98, 17);
            this.label13.TabIndex = 54;
            this.label13.Text = "State Code :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(4, 257);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(56, 17);
            this.label14.TabIndex = 53;
            this.label14.Text = "State :";
            // 
            // txtState_billto
            // 
            this.txtState_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_billto.Location = new System.Drawing.Point(133, 260);
            this.txtState_billto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtState_billto.MaxLength = 50;
            this.txtState_billto.Name = "txtState_billto";
            this.txtState_billto.Size = new System.Drawing.Size(207, 22);
            this.txtState_billto.TabIndex = 91;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(4, 230);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(65, 17);
            this.label15.TabIndex = 57;
            this.label15.Text = "GSTIN :";
            // 
            // txtGST_billto
            // 
            this.txtGST_billto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_billto.Location = new System.Drawing.Point(133, 229);
            this.txtGST_billto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtGST_billto.MaxLength = 50;
            this.txtGST_billto.Name = "txtGST_billto";
            this.txtGST_billto.Size = new System.Drawing.Size(207, 22);
            this.txtGST_billto.TabIndex = 90;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(601, 230);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(65, 17);
            this.label16.TabIndex = 67;
            this.label16.Text = "GSTIN :";
            // 
            // txtGST_Shippto
            // 
            this.txtGST_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGST_Shippto.Location = new System.Drawing.Point(721, 229);
            this.txtGST_Shippto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtGST_Shippto.MaxLength = 50;
            this.txtGST_Shippto.Name = "txtGST_Shippto";
            this.txtGST_Shippto.Size = new System.Drawing.Size(207, 22);
            this.txtGST_Shippto.TabIndex = 93;
            // 
            // txtStateCode_shippto
            // 
            this.txtStateCode_shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateCode_shippto.Location = new System.Drawing.Point(1033, 260);
            this.txtStateCode_shippto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtStateCode_shippto.MaxLength = 50;
            this.txtStateCode_shippto.Name = "txtStateCode_shippto";
            this.txtStateCode_shippto.Size = new System.Drawing.Size(82, 22);
            this.txtStateCode_shippto.TabIndex = 95;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(929, 262);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(98, 17);
            this.label17.TabIndex = 64;
            this.label17.Text = "State Code :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(601, 257);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(56, 17);
            this.label18.TabIndex = 63;
            this.label18.Text = "State :";
            // 
            // txtState_shippto
            // 
            this.txtState_shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtState_shippto.Location = new System.Drawing.Point(721, 260);
            this.txtState_shippto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtState_shippto.MaxLength = 50;
            this.txtState_shippto.Name = "txtState_shippto";
            this.txtState_shippto.Size = new System.Drawing.Size(207, 22);
            this.txtState_shippto.TabIndex = 94;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(600, 201);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(77, 17);
            this.label19.TabIndex = 61;
            this.label19.Text = "Address :";
            // 
            // txtAddress_Shippto
            // 
            this.txtAddress_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress_Shippto.Location = new System.Drawing.Point(721, 198);
            this.txtAddress_Shippto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAddress_Shippto.MaxLength = 50;
            this.txtAddress_Shippto.Name = "txtAddress_Shippto";
            this.txtAddress_Shippto.Size = new System.Drawing.Size(398, 22);
            this.txtAddress_Shippto.TabIndex = 92;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(600, 171);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(64, 17);
            this.label20.TabIndex = 59;
            this.label20.Text = "Name  :";
            // 
            // txtName_Shippto
            // 
            this.txtName_Shippto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName_Shippto.Location = new System.Drawing.Point(721, 169);
            this.txtName_Shippto.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtName_Shippto.MaxLength = 50;
            this.txtName_Shippto.Name = "txtName_Shippto";
            this.txtName_Shippto.Size = new System.Drawing.Size(398, 22);
            this.txtName_Shippto.TabIndex = 8;
            this.txtName_Shippto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtName_Shippto_KeyDown);
            this.txtName_Shippto.Leave += new System.EventHandler(this.txtName_Shippto_Leave);
            // 
            // dgv
            // 
            this.dgv.BackgroundColor = System.Drawing.Color.Honeydew;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.dgv.Location = new System.Drawing.Point(8, 289);
            this.dgv.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgv.Name = "dgv";
            this.dgv.RowHeadersWidth = 51;
            this.dgv.Size = new System.Drawing.Size(1379, 190);
            this.dgv.TabIndex = 68;
            this.dgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellContentClick);
            this.dgv.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellEndEdit);
            this.dgv.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellValueChanged);
            this.dgv.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgv_EditingControlShowing);
            this.dgv.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgv_KeyDown);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(1039, 484);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(188, 17);
            this.label21.TabIndex = 72;
            this.label21.Text = "Total Amount Before Tax";
            // 
            // txtTAmt_BeforTax
            // 
            this.txtTAmt_BeforTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAmt_BeforTax.Location = new System.Drawing.Point(1240, 482);
            this.txtTAmt_BeforTax.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTAmt_BeforTax.MaxLength = 50;
            this.txtTAmt_BeforTax.Name = "txtTAmt_BeforTax";
            this.txtTAmt_BeforTax.Size = new System.Drawing.Size(118, 22);
            this.txtTAmt_BeforTax.TabIndex = 71;
            this.txtTAmt_BeforTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(1039, 591);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(93, 17);
            this.label22.TabIndex = 70;
            this.label22.Text = "Add : CGST";
            // 
            // txtAmt_CGST
            // 
            this.txtAmt_CGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_CGST.Location = new System.Drawing.Point(1240, 592);
            this.txtAmt_CGST.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAmt_CGST.MaxLength = 50;
            this.txtAmt_CGST.Name = "txtAmt_CGST";
            this.txtAmt_CGST.Size = new System.Drawing.Size(118, 22);
            this.txtAmt_CGST.TabIndex = 69;
            this.txtAmt_CGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(1039, 615);
            this.label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(93, 17);
            this.label23.TabIndex = 76;
            this.label23.Text = "Add : SGST";
            // 
            // txtAmt_SGST
            // 
            this.txtAmt_SGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_SGST.Location = new System.Drawing.Point(1240, 619);
            this.txtAmt_SGST.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAmt_SGST.MaxLength = 50;
            this.txtAmt_SGST.Name = "txtAmt_SGST";
            this.txtAmt_SGST.Size = new System.Drawing.Size(118, 22);
            this.txtAmt_SGST.TabIndex = 75;
            this.txtAmt_SGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtAmt_IGST
            // 
            this.txtAmt_IGST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmt_IGST.Location = new System.Drawing.Point(1240, 646);
            this.txtAmt_IGST.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtAmt_IGST.MaxLength = 50;
            this.txtAmt_IGST.Name = "txtAmt_IGST";
            this.txtAmt_IGST.Size = new System.Drawing.Size(117, 22);
            this.txtAmt_IGST.TabIndex = 73;
            this.txtAmt_IGST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(1037, 670);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(140, 17);
            this.label25.TabIndex = 80;
            this.label25.Text = "Tax Amount : GST";
            // 
            // txtTaxAmt_GST
            // 
            this.txtTaxAmt_GST.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaxAmt_GST.Location = new System.Drawing.Point(1240, 673);
            this.txtTaxAmt_GST.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTaxAmt_GST.MaxLength = 50;
            this.txtTaxAmt_GST.Name = "txtTaxAmt_GST";
            this.txtTaxAmt_GST.Size = new System.Drawing.Size(117, 22);
            this.txtTaxAmt_GST.TabIndex = 79;
            this.txtTaxAmt_GST.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(1036, 756);
            this.label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(190, 17);
            this.label26.TabIndex = 78;
            this.label26.Text = "Total Amount After Tax  :";
            // 
            // txtTAmt_AfterTax
            // 
            this.txtTAmt_AfterTax.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTAmt_AfterTax.Location = new System.Drawing.Point(1240, 753);
            this.txtTAmt_AfterTax.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTAmt_AfterTax.MaxLength = 50;
            this.txtTAmt_AfterTax.Name = "txtTAmt_AfterTax";
            this.txtTAmt_AfterTax.Size = new System.Drawing.Size(117, 22);
            this.txtTAmt_AfterTax.TabIndex = 77;
            this.txtTAmt_AfterTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(1039, 642);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(51, 17);
            this.label24.TabIndex = 81;
            this.label24.Text = "Add : ";
            // 
            // cmdDelete
            // 
            this.cmdDelete.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdDelete.Location = new System.Drawing.Point(591, 682);
            this.cmdDelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdDelete.Name = "cmdDelete";
            this.cmdDelete.Size = new System.Drawing.Size(111, 53);
            this.cmdDelete.TabIndex = 206;
            this.cmdDelete.Text = "&Delete";
            this.cmdDelete.UseVisualStyleBackColor = false;
            this.cmdDelete.Click += new System.EventHandler(this.cmdDelete_Click);
            // 
            // cmdPrint
            // 
            this.cmdPrint.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdPrint.Location = new System.Drawing.Point(255, 682);
            this.cmdPrint.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdPrint.Name = "cmdPrint";
            this.cmdPrint.Size = new System.Drawing.Size(112, 53);
            this.cmdPrint.TabIndex = 203;
            this.cmdPrint.Text = "&Print";
            this.cmdPrint.UseVisualStyleBackColor = false;
            this.cmdPrint.Click += new System.EventHandler(this.cmdPrint_Click);
            // 
            // cmdExit
            // 
            this.cmdExit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdExit.Location = new System.Drawing.Point(483, 682);
            this.cmdExit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdExit.Name = "cmdExit";
            this.cmdExit.Size = new System.Drawing.Size(107, 53);
            this.cmdExit.TabIndex = 205;
            this.cmdExit.Text = "&Exit";
            this.cmdExit.UseVisualStyleBackColor = false;
            this.cmdExit.Click += new System.EventHandler(this.cmdExit_Click);
            // 
            // cmdRef
            // 
            this.cmdRef.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdRef.Location = new System.Drawing.Point(20, 682);
            this.cmdRef.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdRef.Name = "cmdRef";
            this.cmdRef.Size = new System.Drawing.Size(115, 53);
            this.cmdRef.TabIndex = 204;
            this.cmdRef.Text = "&Refresh";
            this.cmdRef.UseVisualStyleBackColor = false;
            this.cmdRef.Click += new System.EventHandler(this.cmdRef_Click);
            // 
            // cmdSave
            // 
            this.cmdSave.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.cmdSave.Location = new System.Drawing.Point(139, 682);
            this.cmdSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmdSave.Name = "cmdSave";
            this.cmdSave.Size = new System.Drawing.Size(113, 53);
            this.cmdSave.TabIndex = 202;
            this.cmdSave.Text = "&Save";
            this.cmdSave.UseVisualStyleBackColor = false;
            this.cmdSave.Click += new System.EventHandler(this.cmdSave_Click);
            // 
            // check_IGST
            // 
            this.check_IGST.AutoSize = true;
            this.check_IGST.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.check_IGST.Location = new System.Drawing.Point(1089, 641);
            this.check_IGST.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.check_IGST.Name = "check_IGST";
            this.check_IGST.Size = new System.Drawing.Size(66, 21);
            this.check_IGST.TabIndex = 207;
            this.check_IGST.Text = "IGST";
            this.check_IGST.UseVisualStyleBackColor = true;
            this.check_IGST.CheckedChanged += new System.EventHandler(this.check_IGST_CheckedChanged);
            // 
            // lblBillDt
            // 
            this.lblBillDt.AutoSize = true;
            this.lblBillDt.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillDt.Location = new System.Drawing.Point(303, 11);
            this.lblBillDt.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBillDt.Name = "lblBillDt";
            this.lblBillDt.Size = new System.Drawing.Size(0, 17);
            this.lblBillDt.TabIndex = 208;
            this.lblBillDt.Visible = false;
            // 
            // txtQty
            // 
            this.txtQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQty.Location = new System.Drawing.Point(697, 551);
            this.txtQty.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtQty.MaxLength = 50;
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(82, 22);
            this.txtQty.TabIndex = 210;
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label27.Location = new System.Drawing.Point(629, 554);
            this.label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(72, 17);
            this.label27.TabIndex = 209;
            this.label27.Text = "Wt./Qty :";
            // 
            // cboinvtype
            // 
            this.cboinvtype.FormattingEnabled = true;
            this.cboinvtype.Items.AddRange(new object[] {
            "Original for Receipient",
            "Duplicate for Supplier/Transporter",
            "Triplicate for Supplier"});
            this.cboinvtype.Location = new System.Drawing.Point(128, 588);
            this.cboinvtype.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboinvtype.Name = "cboinvtype";
            this.cboinvtype.Size = new System.Drawing.Size(192, 24);
            this.cboinvtype.TabIndex = 212;
            this.cboinvtype.Text = "Original for Receipient";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(16, 592);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(115, 17);
            this.label28.TabIndex = 211;
            this.label28.Text = "Invoice Type  :";
            // 
            // txtwords
            // 
            this.txtwords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtwords.Font = new System.Drawing.Font("Arial Narrow", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtwords.Location = new System.Drawing.Point(20, 639);
            this.txtwords.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtwords.MaxLength = 50;
            this.txtwords.Name = "txtwords";
            this.txtwords.Size = new System.Drawing.Size(955, 22);
            this.txtwords.TabIndex = 213;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label30.Location = new System.Drawing.Point(1037, 702);
            this.label30.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(101, 17);
            this.label30.TabIndex = 285;
            this.label30.Text = "Total Value :";
            // 
            // txtTotalValue
            // 
            this.txtTotalValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalValue.Location = new System.Drawing.Point(1240, 699);
            this.txtTotalValue.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTotalValue.MaxLength = 50;
            this.txtTotalValue.Name = "txtTotalValue";
            this.txtTotalValue.Size = new System.Drawing.Size(117, 22);
            this.txtTotalValue.TabIndex = 284;
            this.txtTotalValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(1037, 510);
            this.label29.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(75, 17);
            this.label29.TabIndex = 283;
            this.label29.Text = "Cartage :";
            // 
            // txtroundoff
            // 
            this.txtroundoff.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtroundoff.Location = new System.Drawing.Point(1240, 727);
            this.txtroundoff.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtroundoff.MaxLength = 50;
            this.txtroundoff.Name = "txtroundoff";
            this.txtroundoff.Size = new System.Drawing.Size(117, 22);
            this.txtroundoff.TabIndex = 286;
            this.txtroundoff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtpan
            // 
            this.txtpan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpan.Location = new System.Drawing.Point(345, 228);
            this.txtpan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtpan.MaxLength = 50;
            this.txtpan.Name = "txtpan";
            this.txtpan.Size = new System.Drawing.Size(186, 22);
            this.txtpan.TabIndex = 286;
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label31.Location = new System.Drawing.Point(371, 6);
            this.label31.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(148, 17);
            this.label31.TabIndex = 287;
            this.label31.Text = "F5 For Refresh List";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Location = new System.Drawing.Point(369, 682);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 53);
            this.button1.TabIndex = 288;
            this.button1.Text = "&All Invoice Type Print";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(1040, 730);
            this.label32.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(89, 17);
            this.label32.TabIndex = 290;
            this.label32.Text = "Round off :";
            // 
            // txtcartage
            // 
            this.txtcartage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcartage.Location = new System.Drawing.Point(1240, 508);
            this.txtcartage.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtcartage.MaxLength = 50;
            this.txtcartage.Name = "txtcartage";
            this.txtcartage.Size = new System.Drawing.Size(118, 22);
            this.txtcartage.TabIndex = 295;
            this.txtcartage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtcartage.TextChanged += new System.EventHandler(this.txtcartage_TextChanged);
            this.txtcartage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtcartage_KeyDown);
            this.txtcartage.Leave += new System.EventHandler(this.txtcartage_Leave);
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(16, 762);
            this.label33.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(239, 17);
            this.label33.TabIndex = 291;
            this.label33.Text = "For Delete Row Press Delete Button Then Save";
            // 
            // checkPV1
            // 
            this.checkPV1.AutoSize = true;
            this.checkPV1.Checked = true;
            this.checkPV1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkPV1.Location = new System.Drawing.Point(333, 594);
            this.checkPV1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkPV1.Name = "checkPV1";
            this.checkPV1.Size = new System.Drawing.Size(92, 21);
            this.checkPV1.TabIndex = 292;
            this.checkPV1.Text = "Print View";
            this.checkPV1.UseVisualStyleBackColor = true;
            // 
            // txtrem
            // 
            this.txtrem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtrem.Location = new System.Drawing.Point(100, 542);
            this.txtrem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtrem.MaxLength = 50;
            this.txtrem.Name = "txtrem";
            this.txtrem.Size = new System.Drawing.Size(221, 22);
            this.txtrem.TabIndex = 294;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label34.Location = new System.Drawing.Point(16, 544);
            this.label34.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(85, 17);
            this.label34.TabIndex = 293;
            this.label34.Text = "Order No :";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label35.Location = new System.Drawing.Point(1037, 535);
            this.label35.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(135, 17);
            this.label35.TabIndex = 297;
            this.label35.Text = "Packing Charges:";
            // 
            // txtpkcharges
            // 
            this.txtpkcharges.BackColor = System.Drawing.SystemColors.Info;
            this.txtpkcharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpkcharges.Location = new System.Drawing.Point(1240, 535);
            this.txtpkcharges.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtpkcharges.MaxLength = 50;
            this.txtpkcharges.Name = "txtpkcharges";
            this.txtpkcharges.Size = new System.Drawing.Size(117, 22);
            this.txtpkcharges.TabIndex = 296;
            this.txtpkcharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtpkcharges.Leave += new System.EventHandler(this.txtpkcharges_Leave);
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label36.Location = new System.Drawing.Point(1037, 562);
            this.label36.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(116, 17);
            this.label36.TabIndex = 299;
            this.label36.Text = "Taxable Value:";
            // 
            // txtTaxableValue
            // 
            this.txtTaxableValue.BackColor = System.Drawing.SystemColors.Info;
            this.txtTaxableValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTaxableValue.Location = new System.Drawing.Point(1240, 564);
            this.txtTaxableValue.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTaxableValue.MaxLength = 50;
            this.txtTaxableValue.Name = "txtTaxableValue";
            this.txtTaxableValue.Size = new System.Drawing.Size(117, 22);
            this.txtTaxableValue.TabIndex = 298;
            this.txtTaxableValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // frmSale
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1393, 789);
            this.Controls.Add(this.label36);
            this.Controls.Add(this.txtTaxableValue);
            this.Controls.Add(this.label35);
            this.Controls.Add(this.txtpkcharges);
            this.Controls.Add(this.txtrem);
            this.Controls.Add(this.label34);
            this.Controls.Add(this.checkPV1);
            this.Controls.Add(this.label33);
            this.Controls.Add(this.label32);
            this.Controls.Add(this.txtcartage);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label31);
            this.Controls.Add(this.txtpan);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.txtTotalValue);
            this.Controls.Add(this.label29);
            this.Controls.Add(this.txtroundoff);
            this.Controls.Add(this.txtwords);
            this.Controls.Add(this.cboinvtype);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.lblBillDt);
            this.Controls.Add(this.check_IGST);
            this.Controls.Add(this.cmdDelete);
            this.Controls.Add(this.cmdPrint);
            this.Controls.Add(this.cmdExit);
            this.Controls.Add(this.cmdRef);
            this.Controls.Add(this.cmdSave);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtTaxAmt_GST);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.txtTAmt_AfterTax);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.txtAmt_SGST);
            this.Controls.Add(this.txtAmt_IGST);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.txtTAmt_BeforTax);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.txtAmt_CGST);
            this.Controls.Add(this.dgv);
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
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtDateSupply);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtPlaceofSupply);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtVehicle);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTransMode);
            this.Controls.Add(this.txtStateCode);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCity);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtState);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtInvDate);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtInvNo);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmSale";
            this.Text = "INVOICE CREATION";
            this.Load += new System.EventHandler(this.frmSale_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSale_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtInvNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker txtInvDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtState;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtStateCode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTransMode;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtVehicle;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtPlaceofSupply;
        private System.Windows.Forms.MaskedTextBox txtDateSupply;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtAddress_billto;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtName_billto;
        private System.Windows.Forms.TextBox txtStateCode_billto;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtState_billto;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtGST_billto;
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
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtTAmt_BeforTax;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtAmt_CGST;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtAmt_SGST;
        private System.Windows.Forms.TextBox txtAmt_IGST;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtTaxAmt_GST;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtTAmt_AfterTax;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Button cmdDelete;
        private System.Windows.Forms.Button cmdPrint;
        private System.Windows.Forms.Button cmdExit;
        private System.Windows.Forms.Button cmdRef;
        private System.Windows.Forms.Button cmdSave;
        private System.Windows.Forms.CheckBox check_IGST;
        private System.Windows.Forms.Label lblBillDt;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.ComboBox cboinvtype;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TextBox txtwords;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.TextBox txtTotalValue;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.TextBox txtroundoff;
        private System.Windows.Forms.TextBox txtpan;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.TextBox txtcartage;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.CheckBox checkPV1;
        private System.Windows.Forms.TextBox txtrem;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.TextBox txtpkcharges;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.TextBox txtTaxableValue;
    }
}