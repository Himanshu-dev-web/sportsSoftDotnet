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
    public partial class frmSaleRpt : Form
    {
        OleDbCommand cmd;

        public frmSaleRpt()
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

        private void cmdPrint_Click(object sender, EventArgs e)
        {

            string  vFDate, vTDate;
            vFDate = Convert.ToDateTime(txtDtFrom.Text).ToShortDateString();
            vTDate = Convert.ToDateTime(txtDtTo.Text).ToShortDateString();

            
            
            CR_show cr = new CR_show();
            cr.case_condtion = "salelist";

            if (cborpt.Text == "Purchase Register")
            {
                if (cboparty.Text == "")
                    cr.where_condtion = "Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And   Format(#" + vTDate + "#, 'mm/dd/yyyy') ";
                else
                    cr.where_condtion = "Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And   Format(#" + vTDate + "#, 'mm/dd/yyyy') and PName='" + cboparty.Text + "'";
            }
            else
            {
                if (cboparty.Text == "")
                    cr.where_condtion = "Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And   Format(#" + vTDate + "#, 'mm/dd/yyyy') ";
                else
                    cr.where_condtion = "Between  Format(#" + vFDate + "#, 'mm/dd/yyyy') And   Format(#" + vTDate + "#, 'mm/dd/yyyy') and Name_BillTo='" + cboparty.Text + "'";

            }



            cr.invType = "salelist";

            if (cborpt.Text == "Tax Invoice Register")
              cr.invType_sub = "taxregister";
            else if (cborpt.Text == "Sale Invoice Register")
                cr.invType_sub = "saleregister";
            else if (cborpt.Text == "Tax Register with Tax")
                cr.invType_sub = "TaxRegister_wt";
            else if (cborpt.Text == "Sale Register with Tax")
                cr.invType_sub = "SaleRegister_wt";
            else if (cborpt.Text == "Purchase Register")
                cr.invType_sub = "PurchaseRegister"; 

 

            if (cr.invType != "")
            {
                Cursor.Current = Cursors.WaitCursor;
                cr.Show();
                Cursor.Current = Cursors.Default;
            }

        }
    }
}
