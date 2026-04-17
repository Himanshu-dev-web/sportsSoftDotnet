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
public partial class frmDeliveryNote : Form
{
OleDbCommand cmd;

public frmDeliveryNote()
{
InitializeComponent();
addCombo();
SetParty(cmd); 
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

txtName_billto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
txtName_billto.AutoCompleteSource = AutoCompleteSource.CustomSource;
txtName_billto.AutoCompleteCustomSource = autocomp;
txtName_Shippto.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
txtName_Shippto.AutoCompleteSource = AutoCompleteSource.CustomSource;
txtName_Shippto.AutoCompleteCustomSource = autocomp;
}
void o_FormClosed(object sender, FormClosedEventArgs e)
{
    if (GlobalCls._variable1 != "")
    {
        //txtInvNo.Text = GlobalCls._variable1;
        DataGridViewRow selectedRow = new DataGridViewRow();
        var a1 = 0;
        var index = dgv.SelectedCells[0].OwningRow.Index;
        var clname = dgv.Columns[dgv.CurrentCell.ColumnIndex].Index;
        int i = dgv.CurrentCell.ColumnIndex;
        int j = dgv.CurrentRow.Index - 1;

        //update persion wise===========================================================
        dgv.Rows[index].Cells[0].Value = GlobalCls._variable4;
        dgv.Rows[index].Cells[1].Value = GlobalCls._variable3;
        dgv.Rows[index].Cells[2].Value = GlobalCls._variable1;
        dgv.Rows[index].Cells[3].Value = GlobalCls._variable2;
        
       
        GlobalCls._variable1 = "";
        GlobalCls._variable2 = "";
        GlobalCls._variable3 = "";
        GlobalCls._variable4 = "";
        
    }
}

private void addCombo()
{
    #region fillcombo
    //dgv.Rows.Clear();

    DataGridViewComboBoxColumn dgvCmb = new DataGridViewComboBoxColumn();
    DataGrid d = new DataGrid();
    dgvCmb.HeaderText = "Name of Product";
    var con = InitializeDb.StartConnection();

    //---------------------------------------
    cmd = con.CreateCommand();
    cmd.CommandText = "SELECT Name FROM Transport ORDER BY Name";
    var rdr = cmd.ExecuteReader();
    cboTarifinst.Items.Clear();   
    while (rdr.Read())
    {
       cboTarifinst.Items.Add(rdr.GetString(0));
    }
    rdr.Close();

    //---------------------------------------

    //cmd = con.CreateCommand();
    //cmd.CommandText = "SELECT ItemName FROM ItemMaster ORDER BY ItemName";
    //rdr = cmd.ExecuteReader();
    //while (rdr.Read())
    //{
    //    dgvCmb.Items.Add(rdr.GetString(0));
    //}
    //rdr.Close();


    //dgvCmb.Name = "Description of Goods";
    //dgv.Columns.Add(dgvCmb);


    var col1 = new DataGridViewTextBoxColumn();
    col1.HeaderText = "Description of Goods";
    col1.Name = "ItemCode";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col1 });

    var col2 = new DataGridViewTextBoxColumn();
    col2.HeaderText = "ItemCode";
    col2.Name = "ItemCode";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col2 });

    var col3 = new DataGridViewTextBoxColumn();
    col3.HeaderText = "Size";
    col3.Name = "Size";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col3 });

    var col4 = new DataGridViewTextBoxColumn();
    col4.HeaderText = "Color";
    col4.Name = "Color";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col4 });

    var col5 = new DataGridViewTextBoxColumn();
    col5.HeaderText = "No Of Coil";
    col5.Name = "No Of Coil";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col5 });

    var col6 = new DataGridViewTextBoxColumn();
    col6.HeaderText = "Box No.";
    col6.Name = "Box No.";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col6 });

    var col7 = new DataGridViewTextBoxColumn();
    col7.HeaderText = "Qty in each coil";
    col7.Name = "Qty in each coil";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col7 });

    var col8 = new DataGridViewTextBoxColumn();
    col8.HeaderText = "Total qty in mts";
    col8.Name = "Total qty in mts";
    dgv.Columns.AddRange(new DataGridViewColumn[] { col8 });

    


    dgv.Columns[0].Width = 260;
    dgv.Columns[1].Width = 100;
    dgv.Columns[2].Width = 140;
    dgv.Columns[3].Width = 100;
    dgv.Columns[4].Width = 80;
    dgv.Columns[5].Width = 80;
    dgv.Columns[6].Width = 80;
    dgv.Columns[7].Width = 80;
    //dgv.Columns[8].Width = 60;
    //string[] row;
    //for (var k1 = 0; k1 <= 25; k1++)
    //{
    //    row = new string[] { "", "", "", "", "", "", "", "" };
    //    dgv.Rows.Add(row);
    //}



    #endregion
}
private void cmdExit_Click(object sender, EventArgs e)
{
this.Close(); 
}
private void txtName_billto_Leave(object sender, EventArgs e)
{
    #region searchData
    try
    {
        var con = InitializeDb.StartConnection();
        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Customer.Name, Customer.Address, Customer.City, Customer.GST, City.States, Customer.PAN, Customer.STCode FROM Customer LEFT JOIN City ON Customer.City = City.City WHERE name = '" + txtName_billto.Text.ToString() + "'";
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
private void txtName_Shippto_Leave(object sender, EventArgs e)
{
    #region searchData
    try
    {
        var con = InitializeDb.StartConnection();
        var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT Customer.Name, Customer.Address, Customer.City, Customer.GST, City.States, Customer.PAN, Customer.STCode FROM Customer LEFT JOIN City ON Customer.City = City.City WHERE name = '" + txtName_Shippto.Text.ToString() + "'";
        OleDbDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            txtStateCode_shippto.Text = dr["stcode"].ToString();
            txtState_shippto.Text = dr["states"].ToString();
            txtGST_Shippto.Text = dr["gst"].ToString();
            txtAddress_Shippto.Text = dr["address"].ToString() + ", " + dr["city"].ToString(); ;
            dr.Close();
        }
    }
    catch (Exception ex1)
    { MessageBox.Show(ex1.Message); }
    #endregion

}
private void txtInvNo_KeyDown(object sender, KeyEventArgs e)
{
  if (e.KeyCode ==  Keys.Enter)
  SendKeys.Send("{tab}");
}
private void txtinvdate_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.Enter)
        SendKeys.Send("{tab}");
}
private void txtPONo_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
SendKeys.Send("{tab}");
}
private void txtpodate_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
    SendKeys.Send("{tab}");
}
private void txtGrNo_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
    SendKeys.Send("{tab}");
}
private void txtGRDate_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
    SendKeys.Send("{tab}");
}
private void cboTarifinst_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
SendKeys.Send("{tab}");
}
private void txtName_billto_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
    SendKeys.Send("{tab}");
}
private void txtName_Shippto_KeyDown(object sender, KeyEventArgs e)
{
if (e.KeyCode == Keys.Enter)
SendKeys.Send("{tab}");
}
private void dgv_KeyDown(object sender, KeyEventArgs e)
{
    if (e.KeyCode == Keys.F2)
    {
        e.Handled = true;
        dgv.Focus();
        feerecpt_searching d = new feerecpt_searching("ItemMaster_Colour");
        d.FormClosed += new FormClosedEventHandler(o_FormClosed);
        d.ShowDialog(this);
    }


    if (e.KeyCode == Keys.Delete)
        dgv.Rows.RemoveAt(dgv.CurrentRow.Index);

    if (e.KeyCode == Keys.Enter)
    {
        if (dgv.ColumnCount - 1 == dgv.CurrentCell.ColumnIndex)
        {
            SendKeys.Send("{home}");
        }
        else
        {
            SendKeys.Send("{right}");
        }
    }
 

}

private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
{
       //txtInvNo.Text = GlobalCls._variable1;
       var index = e.RowIndex;

       // //'-------------------------------------------------
       //  dgv.Rows[index].Cells[0].Value = GlobalCls._variable4;
       //  dgv.Rows[index].Cells[1].Value = GlobalCls._variable3;
       //  dgv.Rows[index].Cells[2].Value = GlobalCls._variable1;
       
       var a1=0;
       var a2=0; 
       if (dgv.Rows[index].Cells[4].Value !=null)
       a1 = Convert.ToInt32(dgv.Rows[index].Cells[4].Value);
       if (dgv.Rows[index].Cells[6].Value != null)
       a2 = Convert.ToInt32(dgv.Rows[index].Cells[6].Value);
       dgv.Rows[index].Cells[7].Value = a1 * a2;

    if (dgv.ColumnCount - 1 == e.ColumnIndex)
    {
        SendKeys.Send("{home}");
    }
    else
    {
        SendKeys.Send("{up}");
        SendKeys.Send("{right}");

    }

}

private void dgv_KeyUp(object sender, KeyEventArgs e)
{
}
private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
{

}
public void clearf()
{

    txtInvNo.Text = "";
    txtPONo.Text = "";
    txtGrNo.Text = ""; 

    txtName_billto.Text = "";
    txtAddress_billto.Text = "";
    txtGST_billto.Text = "";
    txtState_billto.Text = "";
    txtStateCode_billto.Text = "";

    txtName_Shippto.Text = "";
    txtAddress_Shippto.Text = "";
    txtGST_Shippto.Text = "";
    txtState_shippto.Text = "";
    txtStateCode_shippto.Text = "";


    dgv.Rows.Clear();
    //addCombo();
    txtInvNo.Focus();
}

private void search_data()
{
    #region searchData
    var con = InitializeDb.StartConnection();
    var cmd = con.CreateCommand();

    //try
    //{

        cmd.CommandText = "select" +
        " * from order_ WHERE InvoiceNo = '" + txtInvNo.Text + "'";
        OleDbDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {

            txtInvNo.Text = dr["InvoiceNo"].ToString();
            txtinvdate.Text = dr["InvoiceDate"].ToString();

            txtPONo.Text = dr["OrderNo"].ToString();
            txtpodate.Text = dr["OrderDate"].ToString();

            txtGrNo.Text = dr["GRNo"].ToString();
            txtGRDate.Text = dr["GRDate"].ToString();
            cboTarifinst.Text = dr["TransportMode"].ToString();  
          
            txtName_billto.Text = dr["Name_BillTo"].ToString();
            txtAddress_billto.Text = dr["Address_BillTo"].ToString();
            txtGST_billto.Text = dr["GST_BillTo"].ToString();
            txtState_billto.Text = dr["State_BillTo"].ToString();
            txtStateCode_billto.Text = dr["StateCode_BillTo"].ToString();

            txtName_Shippto.Text = dr["Name_ShippTo"].ToString();
            txtAddress_Shippto.Text = dr["Address_ShippTo"].ToString();
            txtGST_Shippto.Text = dr["GST_ShippTo"].ToString();
            txtState_shippto.Text = dr["State_ShippTo"].ToString();
            txtStateCode_shippto.Text = dr["StateCode_ShippTo"].ToString();

        }
        dr.Close();

    #endregion
        //------------------------------------------------------------------
        string[] row;
        dgv.Rows.Clear();

        cmd.CommandText = "SELECT invoiceno,DesGoods,itemcode,size_,color_," +
        "NoofCoil,NoofBox,QtyEachCoil,TotalQty FROM OrderDet  where InvoiceNo='" + txtInvNo.Text + "'";
        dr = cmd.ExecuteReader();
        while (dr.Read())
        {
            row = new string[] { dr["DesGoods"].ToString(), dr["itemcode"].ToString(), dr["size_"].ToString(), dr["Color_"].ToString(), dr["NoofCoil"].ToString(), dr["NoofBox"].ToString(), dr["QtyEachCoil"].ToString(), dr["TotalQty"].ToString()};
            dgv.Rows.Add(row);
        }
        dr.Close();
    //}
    //catch (Exception ex1)
    //{
    //    MessageBox.Show(ex1.Message);
    //}

}
private void cmdSave_Click(object sender, EventArgs e)
{
    try
    {


        var con = InitializeDb.StartConnection();
        var cmd = con.CreateCommand();
        # region validate
        if (txtInvNo.Text.ToString() == "")
        {
            MessageBox.Show("Enter Slip No .....");
            txtInvNo.Focus();
            return;
        }

        if (txtPONo.Text.ToString() == "")
        {
            MessageBox.Show("Enter Order No.....");
            txtPONo.Focus();
            return;
        }

        if (txtGrNo.Text.ToString() == "")
        {
            MessageBox.Show("Enter Gr. No ....");
            txtGrNo.Focus();
            return;
        }

        #endregion validDate

        # region billAdd
        //DateTime billdt;
        //billdt = Convert.ToDateTime(txtInvDate.Text);
        //var billdate = billdt.ToString("dd/MM/yyyy");

        cmd.CommandText = "SELECT COUNT(*) FROM Order_ WHERE InvoiceNo = '" + txtInvNo.Text + "'";
        if ((int)cmd.ExecuteScalar() >= 0)
        {
            cmd.CommandText = "delete from Order_ WHERE InvoiceNo = '" + txtInvNo.Text + "'";
            cmd.ExecuteScalar();
            cmd.CommandText = "delete from Orderdet WHERE InvoiceNo = '" + txtInvNo.Text + "'";
            cmd.ExecuteScalar();
        }


        cmd.CommandText = "INSERT INTO Order_(InvoiceNo,InvoiceDate,OrderNo,OrderDate," +
            "GrNo,GrDate,TransportMode,Name_BillTo," +
            "Address_BillTo,GST_BillTo,State_BillTo,StateCode_BillTo,Name_ShippTo," +
            "Address_ShippTo,GST_ShippTo,State_ShippTo,StateCode_ShippTo" +
            "" +
            ") VALUES('" +
            txtInvNo.Text + "', '" + txtinvdate.Text  +
            "','" + txtPONo.Text + "', '" + txtpodate.Text + 
            "','" + txtGrNo.Text + "', '" + txtGRDate.Text + "','" + cboTarifinst.Text +
            "','" + txtName_billto.Text + "','" + txtAddress_billto.Text +
            "','" + txtGST_billto.Text + "', '" + txtState_billto.Text + "','" + txtStateCode_billto.Text +
            "','" + txtName_Shippto.Text + "', '" + txtAddress_Shippto.Text + "','" + txtGST_Shippto.Text +
            "','" + txtState_shippto.Text + "', '" + txtStateCode_shippto.Text +
            "')";
        cmd.ExecuteNonQuery();


        ////================================================================

        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (row.Cells[0].Value != null)
            {
                //if (row.Cells[1].Value == null)
                //    row.Cells[1].Value = "-";
                //if (row.Cells[2].Value == null)
                //    row.Cells[2].Value = "-";
                //if (row.Cells[6].Value == null)
                //    row.Cells[6].Value = "0";


                cmd.CommandText = "insert into OrderDet(InvoiceNo,DesGoods,ItemCode," +
                    "Size_,color_,NoofCoil,NoofBox,QtyEachCoil,TotalQty) " +
                    " values('" + txtInvNo.Text +
                    "','" + row.Cells[0].Value.ToString() + "','" + row.Cells[1].Value.ToString() +
                    "','" + row.Cells[2].Value.ToString() + "','" + row.Cells[3].Value.ToString() +
                    "','" + row.Cells[4].Value.ToString() + "','" + row.Cells[5].Value.ToString() +
                    "','" + row.Cells[6].Value.ToString() + "','" + row.Cells[7].Value.ToString() +
                    "')";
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

private void cmdRef_Click(object sender, EventArgs e)
{
    clearf();
}

private void cmdPrint_Click(object sender, EventArgs e)
{
    CR_show cr = new CR_show();
    cr.case_condtion = "dnote";
    cr.where_condtion = txtInvNo.Text.ToString();

    if (txtInvNo.Text != "")
    {
        Cursor.Current = Cursors.WaitCursor;
        cr.Show();
        Cursor.Current = Cursors.Default;
    }
}

private void button1_Click(object sender, EventArgs e)
{
    CR_show cr = new CR_show();
    cr.case_condtion = "packing";
    cr.where_condtion = txtInvNo.Text.ToString();

    if (txtInvNo.Text != "")
    {
        Cursor.Current = Cursors.WaitCursor;
        cr.Show();
        Cursor.Current = Cursors.Default;
    }
}

private void cmdDelete_Click(object sender, EventArgs e)
{
    if (MessageBox.Show("Want to Delete ?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
    {
        cmd.CommandText = "delete from order_ where InvoiceNo=" + txtInvNo.Text + "";
        cmd.ExecuteNonQuery();

        cmd.CommandText = "delete from orderdet where InvoiceNo=" + txtInvNo.Text + "";
        cmd.ExecuteNonQuery();
        clearf();
    }

}


}
}
