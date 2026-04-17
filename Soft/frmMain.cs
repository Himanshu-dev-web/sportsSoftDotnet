using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb ;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace Soft
{
 public partial class frmMain : Form
 {
 OleDbCommand cmd;

 private int childFormNumber = 0;
 public frmMain()
 {
    InitializeComponent();
    var con = InitializeDb.StartConnection();
    //===========================================
    #region create table

    try
    {
        cmd = new OleDbCommand("alter table sale ADD taxableValue Currency", con);
        cmd.ExecuteNonQuery();

    }
    catch { }

    try
    {
        cmd = new OleDbCommand("alter table saledet ADD packing Currency", con);
        cmd.ExecuteNonQuery();

    }
    catch { }



    try
    {
        cmd = new OleDbCommand("alter table sale ADD packing Currency", con);
        cmd.ExecuteNonQuery();
   
    }
    catch { }


     try
    {
       cmd = new OleDbCommand("alter table setup1 ADD  bank nvarchar(50),cm1 nvarchar(30),cm2 nvarchar(30)", con);
       cmd.ExecuteNonQuery();
    }catch { }

     try
     {
         cmd = new OleDbCommand("alter table sale ADD remarks nvarchar(100)", con);
         cmd.ExecuteNonQuery();
         cmd = new OleDbCommand("alter table sale_s ADD remarks nvarchar(100)", con);
         cmd.ExecuteNonQuery();

     }
     catch { }


     try
     {
         cmd = new OleDbCommand("alter table setup1 ADD  multitax nvarchar(5)", con);
         cmd.ExecuteNonQuery();
     }
     catch { }


     try
    {
        cmd = new OleDbCommand("CREATE TABLE UnitName(Name char(10), PRIMARY KEY (name));", con);
       cmd.ExecuteNonQuery();
    }
    catch { };

     try
     {
         cmd = new OleDbCommand("alter table ItemMaster ADD HSNCode nvarchar(10)", con);
         cmd.ExecuteNonQuery();
     }
     catch { };

     try
     {
         cmd = new OleDbCommand("alter table ItemMaster ADD GSTRate nvarchar(5)", con);
         cmd.ExecuteNonQuery();
     }
     catch { };



     try
     {
         string[] strArray = new string[] 
         {  
         "Mtrs",  
         "Nos.",  
         "Kg.",  
         "Bundles",  
         "Pc."  
         };

         //Read array items using foreach loop  
         foreach (string str in strArray)
         {
              cmd = new OleDbCommand("insert into UnitName(Name) values('" + str + "')", con);
             cmd.ExecuteNonQuery();
         }
     }
     catch { };


    #endregion
    //===========================================
    #region global Variable
     cmd = new OleDbCommand("select CGST,SGST,IGST,cname,acc,IFCS,UNIT_,Invoivcecondition,court,PAN,bank,cm1,cm2,multitax,yarfrom from setup1", con);
     OleDbDataReader rdr = cmd.ExecuteReader();
     if (rdr.Read())
     {
        GlobalCls.CGST = rdr["cgst"].ToString();
        GlobalCls.SGST = rdr["sgst"].ToString();
        GlobalCls.IGST = rdr["igst"].ToString();

        GlobalCls.Cname = rdr["cname"].ToString();
        GlobalCls.accNumber  = rdr["acc"].ToString();
        GlobalCls.IFCS = rdr["IFCS"].ToString();

        GlobalCls.unit_ = rdr["UNIT_"].ToString();
        GlobalCls.rem1_ = rdr["Invoivcecondition"].ToString();
        GlobalCls.rem2_ = rdr["court"].ToString();

        GlobalCls.PAN  = rdr["pan"].ToString();

        GlobalCls._bank  = rdr["bank"].ToString();
        GlobalCls._cm1  = rdr["cm1"].ToString();
        GlobalCls._cm2  = rdr["cm2"].ToString();
        GlobalCls._multitax = rdr["multitax"].ToString();

        GlobalCls.fdate = Convert.ToDateTime(rdr["yarfrom"].ToString());  


    }
    rdr.Close();
    #endregion

    frmLogin fc = new frmLogin();
    fc.StartPosition = FormStartPosition.CenterScreen;
    fc.ShowDialog();
    menuList();
 }
 private void menuList()
 {
     if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
     {
         receiptEntryToolStripMenuItem.Visible = true;
         deliveryNoteToolStripMenuItem.Visible = false;
         deliveryNoteToolStripMenuItem.Visible = false;
         saleInvoiceToolStripMenuItem.Visible = true;
         challanToolStripMenuItem.Visible = false;
         purchaseFormToolStripMenuItem.Visible = true;
         performaInvoiceToolStripMenuItem.Visible = false;

         refundVoucherToolStripMenuItem.Visible = false;
         paymentVoucherToolStripMenuItem.Visible = false; 
     
     }
     else
     {
         receiptEntryToolStripMenuItem.Visible = false;
         deliveryNoteToolStripMenuItem.Visible = false ;
         deliveryNoteToolStripMenuItem.Visible = false;
         saleInvoiceToolStripMenuItem.Visible = false ;
         challanToolStripMenuItem.Visible = false ;
         purchaseFormToolStripMenuItem.Visible = false;
         performaInvoiceToolStripMenuItem.Visible = false;
         refundVoucherToolStripMenuItem.Visible = false;
         paymentVoucherToolStripMenuItem.Visible = false; 


     }
 }
 private void ShowNewForm(object sender, EventArgs e)
 {
   Form childForm = new Form();
   childForm.MdiParent = this;
   childForm.Text = "Window " + childFormNumber++;
   childForm.Show();
}
 private bool CreateSingleInstance(Type t)
{
    foreach (Form frm in this.MdiChildren)
    {
        if (frm.GetType() == t)
        {
            frm.Activate();
            return true;
        }
}
 return false;
}
 private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
{
   this.Close();
}
 private void menuCustomer_Click(object sender, EventArgs e)
{
    if (!CreateSingleInstance(typeof(frmCustomer)))
    {
        frmCustomer fc = new frmCustomer();
        fc.MdiParent = this;
        fc.StartPosition = FormStartPosition.CenterScreen;
        fc.Show();
    }
}
 private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
{
    foreach (Form childForm in MdiChildren)
    {
        childForm.Close();
    }
}
 private void frmMain_Load(object sender, EventArgs e)
{

this.Text = "Billing Software (GST)                             User Name   -  " + GlobalCls._username;  
foreach (Control control in this.Controls)
{
    MdiClient client = control as MdiClient;
    if (!(client == null))
    {
        client.BackColor = Color.Wheat;
        break;
    }
}
}
 private void productMasterToolStripMenuItem_Click(object sender, EventArgs e)
{
    if (!CreateSingleInstance(typeof(frmProduct)))
    {
        frmProduct pr = new frmProduct();
        pr.MdiParent = this;
        pr.StartPosition = FormStartPosition.CenterScreen;
        pr.Show();
    }
}
 private void dataFilter_Click(object sender, EventArgs e)
{
    if (!CreateSingleInstance(typeof(frmFilter)))
    {
        frmFilter fl = new frmFilter();
        fl.MdiParent = this;
        fl.StartPosition = FormStartPosition.CenterScreen;
        fl.Show();
    }
}
 private void aToolStripMenuItem_Click(object sender, EventArgs e)
 {
    
 }
 private void itemMasterToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmItem)))
     {
         frmItem pr = new frmItem();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void invoiceCreationToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmSale)))
     {
         frmSale pr = new frmSale();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void saleInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmSaleS)))
     {
         frmSaleS  pr = new frmSaleS();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void challanToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmChallan)))
     {
         frmChallan pr = new frmChallan();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void exitSoftwareToolStripMenuItem_Click(object sender, EventArgs e)
 {
     this.Close(); 
 }
 private void saleRegisteToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmSaleRpt)))
     {
         frmSaleRpt pr = new frmSaleRpt();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }
 }
 private void refundVoucherToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmRefund)))
     {
         frmRefund pr = new frmRefund();
         pr.MdiParent = this;
         pr.StartPosition = FormStartPosition.CenterScreen;
         pr.Show();
     }

 }
 private void purchaseFormToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmPurchaseNew)))
     {
         frmPurchaseNew p = new frmPurchaseNew();
         p.MdiParent = this;
         p.StartPosition = FormStartPosition.CenterScreen;
         p.Show();
     }

 }
 private void paymentVoucherToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmPayment)))
     {
         frmPayment p = new frmPayment();
         p.MdiParent = this;
         p.StartPosition = FormStartPosition.CenterScreen;
         p.Show();
     }

 }
 private void performaInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmPerformaInv)))
     {
         frmPerformaInv p1 = new frmPerformaInv();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }

 }

 private void itemMasterColorSizeToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmItemColor)))
     {
         frmItemColor p1 = new frmItemColor();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }
 }
 private void deliveryNoteToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmItemColor)))
     {
         frmDeliveryNote p1 = new frmDeliveryNote();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }
 }

 private void receiptEntryToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmReceiptV)))
     {
         frmReceiptV p1 = new frmReceiptV();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }
 }
 
 private void partyLedherToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmPLedger)))
     {
         frmPLedger p1 = new frmPLedger();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }


 }

 private void itemMasterToolStripMenuItem_Click_1(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmItem)))
     {
         frmItem p1 = new frmItem();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }

 }

 private void debitNoteToolStripMenuItem_Click(object sender, EventArgs e)
 {
     if (!CreateSingleInstance(typeof(frmDebitNote)))
     {
         frmDebitNote p1 = new frmDebitNote();
         p1.MdiParent = this;
         p1.StartPosition = FormStartPosition.CenterScreen;
         p1.Show();
     }
 }

        private void partyLedgerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!CreateSingleInstance(typeof(frmSLedger)))
            {
                frmSLedger p1 = new frmSLedger();
                p1.MdiParent = this;
                p1.StartPosition = FormStartPosition.CenterScreen;
                p1.Show();
            }
        }
    }
}
