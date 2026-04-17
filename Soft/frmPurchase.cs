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
public partial class frmPurchase : Form
{
OleDbCommand cmd;
public frmPurchase()
{
    InitializeComponent();
    addCombo();
    SetParty(cmd);
    clearfld();
}
public void SetParty(OleDbCommand cmd)
{
    var con = InitializeDb.StartConnection();
    cmd = con.CreateCommand();
    cmd.CommandText = "SELECT name FROM Customer ORDER BY name";
    var rdr = cmd.ExecuteReader();
    List<string> src = new List<string>();
    while (rdr.Read())
    {
        src.Add(rdr.GetString(0));
    }
    rdr.Close();
    var autocomp = new AutoCompleteStringCollection();
    autocomp.AddRange(src.ToArray());

    txtpName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
    txtpName.AutoCompleteSource = AutoCompleteSource.CustomSource;
    txtpName.AutoCompleteCustomSource = autocomp;



}

private void addCombo()
    {
        #region fillcombo


        DataGridViewComboBoxColumn dgvCmb = new DataGridViewComboBoxColumn();
        DataGrid d = new DataGrid();
        dgvCmb.HeaderText = "Name of Product";


        var con = InitializeDb.StartConnection();
        cmd = con.CreateCommand();
        cmd.CommandText = "SELECT ItemName FROM ItemMaster ORDER BY ItemName";
        var rdr = cmd.ExecuteReader();
        while (rdr.Read())
        {
            dgvCmb.Items.Add(rdr.GetString(0));
        }
        rdr.Close();


        dgvCmb.Name = "ProductName";
        dgv.Columns.Add(dgvCmb);

        var col2 = new DataGridViewTextBoxColumn();
        col2.HeaderText = "HSN ACS";
        col2.Name = "HSN";
        dgv.Columns.AddRange(new DataGridViewColumn[] { col2 });




        var col3 = new DataGridViewTextBoxColumn();
        col3.HeaderText = "Tax.Value";
        col3.Name = "Tax.Value";
        dgv.Columns.AddRange(new DataGridViewColumn[] { col3 });

        var col5 = new DataGridViewTextBoxColumn();
        col5.HeaderText = "Wt./Qty";
        col5.Name = "Weight";
        dgv.Columns.AddRange(new DataGridViewColumn[] { col5 });

        


        dgv.Columns[0].Width = 380;
        dgv.Columns[1].Width = 80;
        dgv.Columns[2].Width = 80;
        dgv.Columns[3].Width = 85;


        #endregion
    }
private void cmdExit_Click(object sender, EventArgs e)
{
this.Close(); 
}
private void dgv_KeyDown(object sender, KeyEventArgs e)
{

if (e.KeyCode == Keys.Enter)
{
if (dgv.ColumnCount - 1 == dgv.CurrentCell.ColumnIndex)
{
    SendKeys.Send("{home}");
}
else
{
    SendKeys.Send("{up}");
    SendKeys.Send("{right}");
}
}

}
private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
{
    if (dgv.ColumnCount - 1 == e.ColumnIndex)
    {
        SendKeys.Send("{home}");
        total();
    }
    else
    {
        SendKeys.Send("{up}");
        SendKeys.Send("{right}");
        total();
    }
}
public void total()
{
    try
    {

        double amt = 0;
        double wt = 0;
       
        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (row.Cells[3].Value != null)
            {
                if (Convert.ToDouble(row.Cells[3].Value.ToString()) > 0)
                {
                    amt = amt + Convert.ToDouble(row.Cells[2].Value.ToString());
                    wt = wt + Convert.ToDouble(row.Cells[3].Value.ToString());
                }
            }
        }

        txtAmt.Text = Math.Round(amt, 2).ToString();
        txtWt.Text = Math.Round(wt, 2).ToString();
       

        

    }
    catch (Exception ex1)
    {
        MessageBox.Show(ex1.Message);
    }


}
private void txtInvNo_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
    SendKeys.Send ("{tab}");
}
private void txtVDate_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");

}
private void txtpName_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");
}
private void txtAddress_billto_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");

}
private void txtGST_billto_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");

}
private void txtpan_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");
}
private void txtState_billto_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");
}
private void txtStateCode_billto_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
    SendKeys.Send("{tab}");
}
private void search_data()
{
    #region searchData
    var con = InitializeDb.StartConnection();
    var cmd = con.CreateCommand();

    try
    {

        cmd.CommandText = "select InvoiceNo,InvoiceDate,PName,Paddress," +
                    "GST,States,StateCode,Qty," +
                    "TaxableAmt from purchase WHERE InvoiceNo = " + txtInvNo.Text + "";
        OleDbDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {

            txtInvNo.Text = dr["InvoiceNo"].ToString();
            txtVDate.Text = dr["InvoiceDate"].ToString();
            txtpName.Text = dr["Pname"].ToString();
            txtAddress_billto.Text = dr["Paddress"].ToString();
            txtGST_billto.Text = dr["GST"].ToString();
            txtState_billto.Text = dr["States"].ToString();
            txtStateCode_billto.Text = dr["StateCode"].ToString();

            txtWt.Text = dr["Qty"].ToString();
            txtAmt.Text = dr["TaxableAmt"].ToString();
            

        }
        dr.Close();
    #endregion


        //------------------------------------------------------------------
        string[] row;

        dgv.Rows.Clear();


        cmd.CommandText = "SELECT ProductName,HSN,TaxableValue,Qty " +
        " FROM Purchasedet  where InvoiceNo=" + txtInvNo.Text + "";
        dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            row = new string[] { dr["ProductName"].ToString(), dr["HSN"].ToString(), dr["TaxableValue"].ToString(), dr["Qty"].ToString()};
            dgv.Rows.Add(row);
        }
        dr.Close();
    }
    catch (Exception ex1)
    {
        MessageBox.Show(ex1.Message);
    }

}
private void cmdSave_Click(object sender, EventArgs e)
{
    try
    {


        var con = InitializeDb.StartConnection();
        var cmd = con.CreateCommand();
        # region validate
        if (txtpName.Text.ToString() == "")
        {
            MessageBox.Show("Enter Supplier Name.....");
            txtpName.Focus();
            return;
        }

        #endregion validDate


        # region billAdd
        DateTime billdt;

        billdt = Convert.ToDateTime(txtVDate.Text);
        var billdate = billdt.ToString("dd/MM/yyyy");

        if (txtAmt.Text == "")
            txtAmt.Text = "0";
        if (txtWt.Text == "")
            txtWt.Text = "0";  



        cmd.CommandText = "SELECT COUNT(*) FROM purchase WHERE InvoiceNo = " + txtInvNo.Text + "";
        if ((int)cmd.ExecuteScalar() >= 0)
        {
            cmd.CommandText = "delete from purchase WHERE InvoiceNo = " + txtInvNo.Text + "";
            cmd.ExecuteScalar();
            cmd.CommandText = "delete from Purchasedet WHERE InvoiceNo = " + txtInvNo.Text + "";
            cmd.ExecuteScalar();

        }


        cmd.CommandText = "INSERT INTO Purchase(InvoiceNo,InvoiceDate,pname," +
            "PAddress,GST,States,StateCode" +
            ",Qty,TaxableAmt" +
            ") VALUES('" + txtInvNo.Text + "', '" + billdate + "','" + txtpName.Text + "','" + txtAddress_billto.Text + "','" + txtGST_billto.Text.ToUpper() +
            "','" +  txtState_billto.Text + "','" + txtStateCode_billto.Text + "'," + txtWt.Text  + "," + txtAmt.Text + ")";
        cmd.ExecuteNonQuery();


        //================================================================

        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (row.Cells[3].Value != null)
            {
                if (row.Cells[1].Value == null)
                    row.Cells[1].Value = "-";

               

                cmd.CommandText = "insert into Purchasedet(InvoiceNo,ProductName,HSN," +
                    "TaxableValue,Qty) " +
                    " values(" + txtInvNo.Text +
                    ",'" + row.Cells[0].Value.ToString() + "','" + row.Cells[1].Value.ToString() +
                     "'," + row.Cells[2].Value.ToString() + "," + row.Cells[3].Value.ToString() + ")";
                cmd.ExecuteNonQuery();
            }


        }
        //================================================================


        MessageBox.Show("Bill Saved  ... ");

        #endregion



    }
    catch (Exception ex)
    {
        MessageBox.Show(ex.Message);
    }

}

private void txtInvNo_Leave(object sender, EventArgs e)
{
    search_data(); 
}
private void cmdPrint_Click(object sender, EventArgs e)
{

}
private void txtpName_Leave(object sender, EventArgs e)
{
    #region searchData
    try
    {
        var con = InitializeDb.StartConnection();
        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT * FROM Party_Qry WHERE name = '" + txtpName.Text.ToString() + "'";
        OleDbDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            txtStateCode_billto.Text = dr["stcode"].ToString();
            txtState_billto.Text = dr["states"].ToString();
            txtGST_billto.Text = dr["gst"].ToString();
            txtAddress_billto.Text = dr["address"].ToString() + ", " + dr["city"].ToString(); ;
            txtpan.Text = dr["pan"].ToString();

            dr.Close();
        }
    }
    catch (Exception ex1)
    { MessageBox.Show(ex1.Message); }

    #endregion

}
private void clearfld()
{
    SetParty(cmd);
    txtVDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
    txtpName.Text = "";
    txtGST_billto.Text = "";
    txtAddress_billto.Text = "";
    txtState_billto.Text = "";
    txtStateCode_billto.Text = "";
    dgv.Rows.Clear();
    txtpName.Focus();
}
private void cmdRef_Click(object sender, EventArgs e)
{
    clearfld();
}

private void txtpName_TextChanged(object sender, EventArgs e)
{

}


}
}
