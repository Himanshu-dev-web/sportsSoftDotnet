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
    public partial class frmLogin : Form
    {
        OleDbCommand cmd;
        public frmLogin()
        {
            InitializeComponent();
        }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            var con = InitializeDb.StartConnection();
            cmd = con.CreateCommand();

            cmd.CommandText = "SELECT * FROM loginpassword where usrname='" + txtUName.Text + "' and usrpassword='" + txtPass.Text + "'";
            var dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                GlobalCls._username = txtUName.Text;
                GlobalCls._password = txtPass.Text;   

                this.Close();
            }

        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();  
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void frmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                SendKeys.Send("{tab}");
        }

    }
}
