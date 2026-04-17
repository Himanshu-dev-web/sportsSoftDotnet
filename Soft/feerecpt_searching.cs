using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Soft
{
    public partial class feerecpt_searching : Form
    {
        string choice1;

        public feerecpt_searching(string choice, string likeval)
        {
            InitializeComponent();
            searchitem(choice, likeval);
            txt_name.Text = likeval;
        }

        public feerecpt_searching(string choice)
        {
            InitializeComponent();
            searchitem(choice, "");
        }
        public void searchitem(string choice, string likeval)
        {
            choice1 = choice;
            main maincls = new main();
            string str2 = "";
            if (likeval == "")
                str2 = "";
            else
                str2 = " like '" + likeval + "%'";
            switch (choice1)
            {
                case "sale":
                    {
                        string str1 = str2 == "" ? "" : "invoiceno" + str2;
                        dataGridView1.DataSource = maincls.SelectQry("sale", "invoiceno,invoiceDate,TotalValue,Name_BillTo", str1, "InvoiceNo");
                        dataGridView1.DataMember = "sale";
                    }; break;

                case "DebitNote":
                    {
                        string str1 = str2 == "" ? "" : "invoiceno" + str2;
                        dataGridView1.DataSource = maincls.SelectQry("DebitNote", "invoiceno,invoiceDate,TotalValue,Name_BillTo", str1, "InvoiceNo");
                        dataGridView1.DataMember = "DebitNote";
                    }; break;

                case "challan":
                    {
                        string str1 = str2 == "" ? "" : "invoiceno" + str2;
                        dataGridView1.DataSource = maincls.SelectQry("challan", "invoiceno,invoiceDate,TotalValue,Name_BillTo", str1, "InvoiceNo");
                        dataGridView1.DataMember = "challan";
                    }; break;

                case "sale_s":
                    {
                        string str1 = str2 == "" ? "" : "invoiceno" + str2;
                        dataGridView1.DataSource = maincls.SelectQry("sale_s", "invoiceno,invoiceDate,TotalValue,Name_BillTo", str1, "InvoiceNo");
                        dataGridView1.DataMember = "sale_s";
                    }; break;

                case "receipt":
                    {
                        string str1 = str2 == "" ? "" : "recno" + str2;
                        dataGridView1.DataSource = maincls.SelectQry("receipt", "RecNo,Dates,CustomerName,Amount", str1, "RecNo");
                        dataGridView1.DataMember = "receipt";
                    }; break;


                case "ItemMaster_Colour":
                    {
                        string str1 = str2 == "" ? "" : "id" + str2;
                        dataGridView1.DataSource = maincls.SelectQry("ItemMaster_Colour", "ISize,Colour,Code,ItemName,ID", str1, "ID");
                        dataGridView1.DataMember = "ItemMaster_Colour";
                    }; break;

            }
            dataGridView1.Refresh();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void feerecpt_searching_Load(object sender, EventArgs e)
        {
            txt_name.SelectionStart = txt_name.ToString().Length;
            txt_name.Focus();
            int boundWidth = Screen.PrimaryScreen.Bounds.Width;
            int boundHeight = Screen.PrimaryScreen.Bounds.Height;
            int x = boundWidth - this.Width;
            int y = boundHeight - this.Height;
            this.Location = new Point(x - 100, y - 100);
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            getdata();
        }
        private void txt_name_TextChanged(object sender, EventArgs e)
        {
            main mcls = new main();
            if (txt_name.Text != "")
            {
                searchitem(choice1, (txt_name.Text));
            }
            if (txt_name.Text == "")
            {
                main maincls = new main();
                switch (choice1)
                {
                    case "sale":
                        {
                            dataGridView1.DataSource = maincls.SelectQry("sale", "InvoiceNo,InvoiceDate,TotalValue,Name_BillTo", "", "InvoiceNo");
                            dataGridView1.DataMember = "sale";
                        }; break;

                    case "DebitNote":
                        {
                            dataGridView1.DataSource = maincls.SelectQry("DebitNote", "InvoiceNo,InvoiceDate,TotalValue,Name_BillTo", "", "InvoiceNo");
                            dataGridView1.DataMember = "DebitNote";
                        }; break;

                    case "challan":
                        {
                            dataGridView1.DataSource = maincls.SelectQry("challan", "InvoiceNo,InvoiceDate,TotalValue,Name_BillTo", "", "InvoiceNo");
                            dataGridView1.DataMember = "challan";
                        }; break;

                    case "sale_s":
                        {
                            dataGridView1.DataSource = maincls.SelectQry("sale_s", "InvoiceNo,InvoiceDate,TotalValue,Name_BillTo", "", "InvoiceNo");
                            dataGridView1.DataMember = "sale_s";
                        }; break;
                    case "receipt":
                        {
                            dataGridView1.DataSource = maincls.SelectQry("receipt", "RecNo,Dates,CustomerName,Amount", "", "RecNo");
                            dataGridView1.DataMember = "receipt";
                        }; break;

                }

            }
        }

        private void getdata()
        {
            GlobalCls._variable1 = dataGridView1.SelectedCells[0].Value.ToString();
            GlobalCls._variable2 = dataGridView1.SelectedCells[1].Value.ToString();
            GlobalCls._variable3 = dataGridView1.SelectedCells[2].Value.ToString();
            GlobalCls._variable4 = dataGridView1.SelectedCells[3].Value.ToString();
            this.Close();
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.ToString() == "Return")
                getdata();
        }

        private void txt_name_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar.ToString() == "\r")
                dataGridView1.Focus();
        }

    }
}
