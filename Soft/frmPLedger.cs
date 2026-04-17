using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Soft
{
public partial class frmPLedger : Form
{
OleDbCommand cmd;
public frmPLedger()
{
InitializeComponent();
var con = InitializeDb.StartConnection();
cmd = con.CreateCommand();
cmd.CommandText = "SELECT name FROM Customer ORDER BY name";
var rdr = cmd.ExecuteReader();
while (rdr.Read())
{
    cboparty.Items.Add(rdr.GetString(0));
}
rdr.Close();
}

private void cmdExit_Click(object sender, EventArgs e)
{
this.Close();  
}
void updateLedger()
{

    try
    {

        var op = 0.0;
        var rec = 0.0;
        var payment = 0.0;

        string vFDate, vTDate;
        string sdate, st1, st1_;


        vFDate = Convert.ToDateTime(txtDtFrom.Text).ToShortDateString();
        vTDate = Convert.ToDateTime(txtDtTo.Text).ToShortDateString();
        sdate = Convert.ToDateTime("01/01/1900").ToShortDateString();

        if (cboparty.Text == "")
        {
            MessageBox.Show("Select Party Name...", "Message ");
            cboparty.Focus();
            return;
        }
            

        st1_ = "Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And   Format(#" + vTDate + "#, 'mm/dd/yyyy') ";
        st1 = "< Format(#" + vFDate + "#, 'mm/dd/yyyy') ";

        var con = InitializeDb.StartConnection();
        cmd = con.CreateCommand();

        cmd.CommandText = "delete from Winrpt";
        cmd.ExecuteScalar();


        // Credit side    

        cmd.CommandText = "select sum(Amount) FROM receipt where (dates " + st1 + " AND CustomerName='" + cboparty.Text + "')";
        var rdr = cmd.ExecuteReader();
        if (rdr.Read())
        {
            if (rdr[0] != System.DBNull.Value)
                rec = Convert.ToDouble(rdr[0]);
            else
                rec = 0;
        }
        rdr.Close();


        // debit side
        con.Close();
        con = InitializeDb.StartConnection();
        cmd = con.CreateCommand();


        cmd.CommandText = "select sum(Tot_AmtAfterTax) FROM Sale_S where (invoicedate " + st1 + " AND Name_BillTo='" + cboparty.Text + "')";
        rdr = cmd.ExecuteReader();
        if (rdr.Read())
        {
            if (rdr[0] != System.DBNull.Value)
                payment = Convert.ToDouble(rdr[0]);
            else
                payment = 0;
        }
        rdr.Close();

        op = payment - rec;

        rec = 0;
        payment = 0;

        if (op > 0)
            rec = Math.Abs(op);
        else
            payment = Math.Abs(op);



        cmd.CommandText = "insert into winrpt(Narration,Payment,Receipt,Description,FromDate,ToDate,party) values( '" + "Opening Balance as on " + this.txtDtFrom.Text + "' ," + rec + "," + payment + ",'" + "PARTY LEDGER ACCOUNT" + "','" + txtDtFrom.Text + "','" + txtDtTo.Text + "','" + cboparty.Text + "')";
        cmd.ExecuteNonQuery();

        cmd.CommandText = "INSERT INTO WINRPT (date1,Narration,payment,party)  SELECT InvoiceDate,'Bill No : ' + str(InvoiceNo) + ' - Inv.Dt. : ' + str(InvoiceDate) ,Tot_AmtAfterTax,Name_BillTo FROM sale_S WHERE invoicedate " + st1_ + "  and Name_BillTo='" + cboparty.Text + "'";
        cmd.ExecuteNonQuery();

        cmd.CommandText = "INSERT INTO WINRPT (date1,Narration,Receipt,party)  SELECT Dates,narr,Amount,CustomerName FROM receipt WHERE dates " + st1_ + " and CustomerName='" + cboparty.Text + "'";
        cmd.ExecuteNonQuery();

    }
    catch (Exception ex)
    {
        MessageBox.Show("" + ex.Message);  
    }

 
}
private void cmdPrint_Click(object sender, EventArgs e)
{
 updateLedger();

 if (MessageBox.Show("Want to Print ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
 {
     CR_show cr = new CR_show();
     cr.case_condtion = "sledger";
     Cursor.Current = Cursors.WaitCursor;
     cr.Show();
     Cursor.Current = Cursors.Default;
 }
 
}

//====================

}
}
