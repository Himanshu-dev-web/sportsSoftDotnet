using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Soft
{
public partial class frmReceiptV : Form
{
OleDbCommand cmd;

public frmReceiptV()
{
InitializeComponent();
var con = InitializeDb.StartConnection();
cmd = con.CreateCommand();
cmd.CommandText = "SELECT name FROM Customer ORDER BY name";
var rdr = cmd.ExecuteReader();
while (rdr.Read())
{
    cboParty.Items.Add(rdr.GetString(0));
}
rdr.Close();
txtInvNo.Text = maxValues().ToString();  
}
public int maxValues()
{
int x1 = 1;
var con = InitializeDb.StartConnection();
cmd = new OleDbCommand("select max(RecNo) from Receipt", con);
OleDbDataReader rdr = cmd.ExecuteReader();
if (rdr.Read())
{
    if (rdr.GetValue(0) != DBNull.Value)
    {
        x1 = int.Parse(rdr[0].ToString()) + 1;
    }
}
rdr.Close();
return x1;

}
private void cmdref_Click(object sender, EventArgs e)
{
clearf();
}
public void clearf()
{
txtInvNo.Text = maxValues().ToString();
txtInvDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
cboParty.Text = "";
txtAmt.Text = "";
txtNarr.Text = ""; 
txtInvNo.Focus();  

}
private void cmdExit_Click(object sender, EventArgs e)
{
this.Close();
}
private void cmdSave_Click(object sender, EventArgs e)
{
var con = InitializeDb.StartConnection();
var cmd = con.CreateCommand();

try
{

    # region validate
    if (cboParty.Text.ToString() == "")
    {
        MessageBox.Show("Select Party Name .....");
        cboParty.Focus();
        return;
    }

    if (txtAmt.Text.ToString() == "")
    {
        MessageBox.Show("Enter Amount to be received.....");
        txtAmt.Focus();
        return;
    }
    #endregion validDate

    # region DataAdd
                
    DateTime billdt;
    billdt = Convert.ToDateTime(txtInvDate.Text);
    var billdate = billdt.ToString("dd/MM/yyyy");

    cmd.CommandText = "SELECT COUNT(*) FROM receipt WHERE recNo = " + txtInvNo.Text + "";
    if ((int)cmd.ExecuteScalar() >= 0)
    {
        cmd.CommandText = "delete from receipt WHERE recNo = " + txtInvNo.Text + "";
        cmd.ExecuteScalar();
    }


    cmd.CommandText = "INSERT INTO receipt(RecNo,Dates,CustomerName,narr," +
        "Amount" +
        ") VALUES('" +
        txtInvNo.Text + "','" + billdate +
        "','" + cboParty.Text + "','" + txtNarr.Text + "'," + txtAmt.Text + ")";
    cmd.ExecuteNonQuery();


    MessageBox.Show("Amount Received  ... ");
    clearf();

    #endregion

}
catch (Exception ex)
{
    MessageBox.Show(ex.Message);
}

}
private void cmdDelete_Click(object sender, EventArgs e)
{
    if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
    {
        cmd.CommandText = "delete from receipt WHERE recNo = " + txtInvNo.Text + "";
        cmd.ExecuteScalar();
        clearf();
    }
}
private void frmReceiptV_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");
}
void o_FormClosed(object sender, FormClosedEventArgs e)
{
    if (GlobalCls._variable1 != "")
    {
        txtInvNo.Text = GlobalCls._variable1;
        GlobalCls._variable1 = "";
        if (txtInvNo.Text == "")
            maxValues();
        else
            search_data();

    }
}
private void txtInvNo_KeyDown(object sender, KeyEventArgs e)
{
    //if (e.KeyCode == Keys.Enter)
        //txtInvDate.Focus();
    if (e.KeyCode == Keys.F2)
    {
        e.Handled = true;
        this.txtInvNo.Focus();
        feerecpt_searching d = new feerecpt_searching("receipt");
        d.FormClosed += new FormClosedEventHandler(o_FormClosed);
        d.ShowDialog(this);
    }
}
private void txtInvNo_Leave(object sender, EventArgs e)
{
    search_data(); 
}
private void search_data()
{
    try
    {
    #region searchData

    var con = InitializeDb.StartConnection();
    var cmd = con.CreateCommand();
    cmd.CommandText = "select recNo,Dates,CustomerName," +
                    "Narr,amount from receipt WHERE recNo = " + txtInvNo.Text + "";
        OleDbDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {

            txtInvNo.Text = dr["recNo"].ToString();
            txtInvDate.Text = dr["Dates"].ToString();
            cboParty.Text = dr["CustomerName"].ToString();
            txtNarr.Text = dr["narr"].ToString();
            txtAmt.Text = dr["amount"].ToString();
       

        }
        dr.Close();
    #endregion
    }
    catch (Exception ex1)
    {
        MessageBox.Show(ex1.Message);
    }

}

}
}
