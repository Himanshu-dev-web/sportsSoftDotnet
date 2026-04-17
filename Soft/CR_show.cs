using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using System.Runtime.InteropServices;
using System.Data.OleDb;
using System.Reflection;
namespace Soft
{
    public partial class CR_show : Form
    {
        public String case_condtion { get; set; }
        public String where_condtion { get; set; }
        public String rptName { get; set; }

        public String invType { get; set; }
        public String invType_sub { get; set; }
        public String directprint { get; set; }

        OleDbCommand cmd;
        public CR_show()
        {
            InitializeComponent();
       }
        private void crView()
        {
            var con = InitializeDb.StartConnection();
            cmd=con.CreateCommand(); 
            var st = Assembly.GetExecutingAssembly().Location;
            var path = st.Substring(0, st.IndexOf("bin") - 1);
            ReportDocument rpt = new ReportDocument();
            DataSet ds;
            OleDbDataAdapter adp;
            var _values = case_condtion;
            var add1 = "";
            var add2 = "";
            //var phone = "";
            var pan = "";
            //var fadd1 = "";
            //var fadd2 = "";
            var city = "";
            var gst = "";
            var cname = "";
            

            cmd = new OleDbCommand("select cname,add1,add2,city,gst,pan from setup1", con);
            OleDbDataReader rdr_r = cmd.ExecuteReader();
            if (rdr_r.Read())
            {
                cname = rdr_r["cname"].ToString();
                add1 = rdr_r["add1"].ToString();
                add2 = rdr_r["add2"].ToString();
                city = rdr_r["city"].ToString();
                gst = rdr_r["gst"].ToString();
                pan = rdr_r["pan"].ToString();
            }
            rdr_r.Close();


            switch (_values)
            {
                case "pledger":

                    #region ledger

                    DataTable dt = new DataTable();

                    ds = null;
                    frmSLedger f = new frmSLedger();

                    //cmd = new OleDbCommand("spGetLedgerNew", con);
                    //cmd.CommandType = CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@code", where_condtion);
                    //SqlDataAdapter sda = new SqlDataAdapter(cmd);

                    var _st = "select * from GetPLedger " +
                    " WHERE(party= '" + where_condtion + "') order BY RecDate,RecNo";

                    adp = new OleDbDataAdapter(_st, con);
                    

                    ds = new DataSet();
                    adp.Fill(ds, "GetPLedger");


                    rpt.Load(path + "\\rpt\\" + rptName);

                    rpt.SetDataSource(ds);
                    //crystalReportViewer1.ReportSource = rpt;

                    rpt.DataDefinition.FormulaFields["partyname"].Text = "\"" + GlobalCls.Cname + "\"";
                    crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                    crystalReportViewer1.ReportSource = rpt;


                    break;

                #endregion

                case "sledger":

                    string Qry_1 = "SELECT * FROM Winrpt";
                    adp = new OleDbDataAdapter(Qry_1, con);
                    ds = new DataSet();
                    adp.Fill(ds, "Winrpt");

                    rpt.Load(path + "\\rpt\\sledger.rpt");
                    rpt.SetDataSource(ds);
                    rpt.DataDefinition.FormulaFields["firm"].Text = "\"" + GlobalCls.Cname + "\"";
                    crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                    crystalReportViewer1.ReportSource = rpt;

                    break;
                case "salelist":
                    #region saleregister
                    String Qry="";
                    if (invType_sub == "taxregister")
                    {
                        Qry = "SELECT * FROM sale where invoicedate " + where_condtion;
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "sale");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\saletaxregiter.rpt");
                    }
                    else if (invType_sub == "TaxRegister_wt")
                    {
                        Qry = "SELECT * FROM TaxRegister_Wt where invoicedate " + where_condtion;
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "TaxRegister_Wt");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\TaxRegister_wt.rpt");
                    }
                    else if (invType_sub == "SaleRegister_wt")
                    {
                        Qry = "SELECT * FROM SaleRegister_Wt where invoicedate " + where_condtion;
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "SaleRegister_Wt");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\SaleRegister_wt.rpt");
                   }

                    else if (invType_sub == "PurchaseRegister")
                    {
                        Qry = "SELECT * FROM PurchaseRegister where invoicedate " + where_condtion;
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "PurchaseRegister");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\PurchaseRegister.rpt");
                   }

                    else
                    {
                        Qry = "SELECT * FROM sale_s where invoicedate " + where_condtion;
                        adp = new OleDbDataAdapter(Qry, con);
                        ds = new DataSet();
                        adp.Fill(ds, "sale_s");
                        adp.Dispose();
                        rpt.Load(path + "\\rpt\\saleregiter.rpt");

                    }

                    rpt.SetDataSource(ds);
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname   + "\"";
                    rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";

                    crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                    crystalReportViewer1.ReportSource = rpt;
                    
                    #endregion

                    break;
                
                case "PerInvoice":

                    #region PerInvoice

                    String Qry_r1 = "SELECT * FROM performa where InvoiceNo=" + where_condtion;
                    adp = new OleDbDataAdapter(Qry_r1, con);
                    ds = new DataSet();
                    adp.Fill(ds, "performa");

                    String Qry11 = "SELECT * FROM performadet where InvoiceNo=" + where_condtion;
                    adp = new OleDbDataAdapter(Qry11, con);
                    adp.Fill(ds, "performadet");

                    adp.Dispose();

                    rpt.Load(path + "\\rpt\\PerInvoice.rpt");
                    rpt.SetDataSource(ds);
                    rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber  + "\"";
                    rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS  + "\"";
                    rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname+ "\"";
                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType  + "\"";

                    rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_   + "\"";


                    if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                    {
                        rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                        rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                    }
                    else
                    {
                        rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname  + "\"";
                    }

                    rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                    rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                    rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                    rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                    rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                    rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank  + "\"";


                    if (invType_sub != "invAll")
                    {
                        if (directprint == "y")
                        {
                            rpt.PrintToPrinter(1, true, 0, 0);
                            this.Close(); 
                        }
                        else
                        {
                            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                            crystalReportViewer1.ReportSource = rpt;
                        }

                        
                    }
                    else
                    {
                        
                    var s1_ = "Original for Receipient";
                    var s2_ = "Duplicate for Supplier/Transporter";
                    var s3_ = "Triplicate for Supplier";

    
                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);
                    this.Close(); 

                    }
                    


                
                
                #endregion
                break; 

                case "sinv":
                cmd = new OleDbCommand("select cname,add1,add2,city,gst,pan from setup1", con);
                OleDbDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    cname  = rdr["cname"].ToString();
                    add1 = rdr["add1"].ToString();
                    add2 = rdr["add2"].ToString();
                    city = rdr["city"].ToString();
                    gst = rdr["gst"].ToString();
                    pan = rdr["pan"].ToString();
                }
                    rdr.Close(); 

                #region sale_S

                    var packing = 0.0;
                    var taxvalue = 0.0;

                    String Qry_r = "SELECT * FROM sale where InvoiceNo=" + where_condtion;
                    adp = new OleDbDataAdapter(Qry_r, con);
                    ds = new DataSet();
                    adp.Fill(ds, "sale");

                    foreach (DataRow row_ in ds.Tables[0].Rows)
                    {
                        if (row_["packing"]!=null)
                            packing = Convert.ToDouble(row_["packing"].ToString());

                        if (row_["packing"] != null)
                            taxvalue = Convert.ToDouble(row_["packing"].ToString());
                      
                        if (row_["Cartage"] != null)
                            taxvalue =taxvalue + Convert.ToDouble(row_["Cartage"].ToString());

                        if (row_["Tot_AmtBTax"] != null)
                            taxvalue =taxvalue + Convert.ToDouble(row_["Tot_AmtBTax"].ToString());

                    }
                    

                    String Qry1 = "SELECT * FROM SaleDet where InvoiceNo=" + where_condtion;
                    adp = new OleDbDataAdapter(Qry1, con);
                    adp.Fill(ds, "SaleDet");

                    adp.Dispose();

                    rpt.Load(path + "\\rpt\\invoice.rpt");
                    rpt.SetDataSource(ds);
                    rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber  + "\"";
                    rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS  + "\"";
                    rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname+ "\"";
                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType  + "\"";

                    rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_   + "\"";


                    if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                    {
                        rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                        rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                    }
                    else
                    {
                        rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname  + "\"";
                    }


                    rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                    rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                    rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                    rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                    rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                    rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank  + "\"";
                    rpt.DataDefinition.FormulaFields["packing"].Text = "\"" + string.Format("{0:0.00}", packing) + "\"";
                    rpt.DataDefinition.FormulaFields["taxableamt_"].Text = "\"" + string.Format("{0:0.00}", taxvalue)  + "\"";

                    if (invType_sub != "invAll")
                    {
                        if (directprint == "y")
                        {
                            rpt.PrintToPrinter(1, true, 0, 0);
                            this.Close(); 
                        }
                        else
                        {
                            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                            crystalReportViewer1.ReportSource = rpt;
                        }

                        
                    }
                    else
                    {
                        
                    var s1_ = "Original for Receipient";
                    var s2_ = "Duplicate for Supplier/Transporter";
                    var s3_ = "Triplicate for Supplier";

    
                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_  + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);
                    this.Close(); 

                    }
                    


                
                
                #endregion
                break;


                case "DebitNote":
                cmd = new OleDbCommand("select cname,add1,add2,city,gst,pan from setup1", con);
                OleDbDataReader rdr_ = cmd.ExecuteReader();
                if (rdr_.Read())
                {
                    cname = rdr_["cname"].ToString();
                    add1 = rdr_["add1"].ToString();
                    add2 = rdr_["add2"].ToString();
                    city = rdr_["city"].ToString();
                    gst = rdr_["gst"].ToString();
                    pan = rdr_["pan"].ToString();
                }
                rdr_.Close();

                #region debit

                var packing_ = 0.0;
                var taxvalue_ = 0.0;

                String Qry_r_ = "SELECT * FROM DebitNote where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry_r_, con);
                ds = new DataSet();
                adp.Fill(ds, "DebitNote");

                foreach (DataRow row_ in ds.Tables[0].Rows)
                {
                    if (row_["packing"] != null)
                        packing = Convert.ToDouble(row_["packing"].ToString());


                    if (row_["Cartage"] != null)
                        taxvalue_ = taxvalue_ + Convert.ToDouble(row_["Cartage"].ToString());

                    if (row_["Tot_AmtBTax"] != null)
                        taxvalue_ = taxvalue_ + Convert.ToDouble(row_["Tot_AmtBTax"].ToString());

                }
                    

                String Qry1_ = "SELECT * FROM DebitNoteDet where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry1_, con);
                adp.Fill(ds, "DebitNoteDet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\debitnote.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";
                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_ + "\"";


                if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                    rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                }
                else
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname + "\"";
                }


                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank + "\"";
                rpt.DataDefinition.FormulaFields["packing"].Text = "\"" + string.Format("{0:0.00}", packing_) + "\"";
                rpt.DataDefinition.FormulaFields["taxableamt_"].Text = "\"" + string.Format("{0:0.00}", taxvalue_)  + "\"";

                if (invType_sub != "invAll")
                {
                    if (directprint == "y")
                    {
                        rpt.PrintToPrinter(1, true, 0, 0);
                        this.Close();
                    }
                    else
                    {
                        crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                        crystalReportViewer1.ReportSource = rpt;
                    }


                }
                else
                {

                    var s1_ = "Original for Receipient";
                    var s2_ = "Duplicate for Supplier/Transporter";
                    var s3_ = "Triplicate for Supplier";


                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);

                    rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_ + "\"";
                    rpt.PrintToPrinter(1, true, 0, 0);
                    this.Close();

                }


                #endregion
                break;

                case "sinvs":


               cmd = new OleDbCommand("select cname,add1,add2,city,gst,pan from setup1", con);
                OleDbDataReader rdr1 = cmd.ExecuteReader();
                if (rdr1.Read())
                {
                    cname  = rdr1["cname"].ToString();
                    add1 = rdr1["add1"].ToString();
                    add2 = rdr1["add2"].ToString();
                    city = rdr1["city"].ToString();
                    gst = rdr1["gst"].ToString();
                    pan = rdr1["pan"].ToString();
                }
                    rdr1.Close(); 

                #region sale_s

                String Qry_ = "SELECT * FROM sale_S where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry_, con);
                ds = new DataSet();
                adp.Fill(ds, "sale_S");

                String Qry11_ = "SELECT * FROM SaleDet_S where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry11_, con);
                adp.Fill(ds, "SaleDet_S");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\invoiceS.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";
                
                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_   + "\"";

                if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                    rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                }
                else
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname + "\"";
                }
                
                    rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                    rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                    rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                    rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                    rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                    rpt.DataDefinition.FormulaFields["bank"].Text = "\"" + GlobalCls._bank + "\"";

                    if (invType_sub != "invAll")
                    {
                        if (directprint == "y")
                        {
                            rpt.PrintToPrinter(1, true, 0, 0);
                            this.Close();
                        }
                        else
                        {
                            crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                            crystalReportViewer1.ReportSource = rpt;
                        }
                    }
                    else
                    {
                        var s1_ = "Original for Receipient";
                        var s2_ = "Duplicate for Supplier/Transporter";
                        var s3_ = "Triplicate for Supplier";

                    
                        rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s1_ + "\"";
                        rpt.PrintToPrinter(1, true,0, 0);

                        rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s2_ + "\"";
                        rpt.PrintToPrinter(1, true, 0, 0);

                        
                        rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + s3_ + "\"";
                        rpt.PrintToPrinter(1, true, 0,0);
                        this.Close();
                    }




                #endregion
                break;
                case "dnote" :
                #region dnote

                var Qry_order_ = "SELECT * FROM Order_ where InvoiceNo='" + where_condtion + "'";
                adp = new OleDbDataAdapter(Qry_order_, con);
                ds = new DataSet();
                adp.Fill(ds, "Order_");

                var Qry_odet = "SELECT * FROM Orderdet where InvoiceNo='" + where_condtion + "'";
                adp = new OleDbDataAdapter(Qry_odet, con);
                adp.Fill(ds, "Orderdet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\challan_tonk.rpt");
                rpt.SetDataSource(ds);
                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname   + "\"";
                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                
                crystalReportViewer1.ReportSource = rpt;

                #endregion
                break;

                case "packing":
                #region dnote

                var Qry_packing = "SELECT * FROM Order_ where InvoiceNo='" + where_condtion + "'";
                adp = new OleDbDataAdapter(Qry_packing, con);
                ds = new DataSet();
                adp.Fill(ds, "Order_");

                var Qry_packingdet = "SELECT * FROM Orderdet where InvoiceNo='" + where_condtion + "'";
                adp = new OleDbDataAdapter(Qry_packingdet, con);
                adp.Fill(ds, "Orderdet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\PACKING_tonk.rpt");
                rpt.SetDataSource(ds);
                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname + "\"";
                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";

                crystalReportViewer1.ReportSource = rpt;

                #endregion
                break;


                case "refundv":
                
                #region refundv

                var Qry_refund = "SELECT * FROM RefundVoucher where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry_refund, con);
                ds = new DataSet();
                adp.Fill(ds, "RefundVoucher");

                var Qry_refundd = "SELECT * FROM RefundVoucherD where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry_refundd, con);
                adp.Fill(ds, "RefundVoucherD");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\refundv.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";
                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_   + "\"";
                rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname   + "\"";
                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1   + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";
                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                crystalReportViewer1.ReportSource = rpt;




                #endregion
                break;

                case "chn":
                cmd = new OleDbCommand("select cname,add1,add2,city,gst,pan from setup1", con);
                OleDbDataReader rdr_ch = cmd.ExecuteReader();
                if (rdr_ch.Read())
                {
                    cname = rdr_ch["cname"].ToString();
                    add1 = rdr_ch["add1"].ToString();
                    add2 = rdr_ch["add2"].ToString();
                    city = rdr_ch["city"].ToString();
                    gst = rdr_ch["gst"].ToString();
                    pan = rdr_ch["pan"].ToString();
                }
                rdr_ch.Close();

                #region sale

                String Qry2 = "SELECT * FROM challan where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry2, con);
                ds = new DataSet();
                adp.Fill(ds, "challan");

                String Qry3 = "SELECT * FROM challanDet where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry3, con);
                adp.Fill(ds, "challanDet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\challan.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";
                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";

                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_ + "\"";


                rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname + "\"";
                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";

                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                crystalReportViewer1.ReportSource = rpt;



                #endregion
                break;


                case "req":

                    Qry = "SELECT * FROM ReOrderList where [MonthName]='" + where_condtion + "'";
                    adp = new OleDbDataAdapter(Qry, con);
                    ds = new DataSet();
                    adp.Fill(ds, "ReOrderList");

                    rpt.Load(path + "\\rpt\\reorderList.rpt");
                    rpt.SetDataSource(ds);
                    crystalReportViewer1.ReportSource = rpt;

                    break;

                case "purchase":
                  

            #region purchase

                String Qrypur = "SELECT * FROM purchase where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qrypur, con);
                ds = new DataSet();
                adp.Fill(ds, "purchase");

                String Qry_p = "SELECT * FROM purchasedet where InvoiceNo=" + where_condtion;
                adp = new OleDbDataAdapter(Qry_p, con);
                adp.Fill(ds, "purchasedet");

                adp.Dispose();

                rpt.Load(path + "\\rpt\\purchase.rpt");
                rpt.SetDataSource(ds);
                rpt.DataDefinition.FormulaFields["ac1"].Text = "\"" + GlobalCls.accNumber + "\"";
                rpt.DataDefinition.FormulaFields["ac2"].Text = "\"" + GlobalCls.IFCS + "\"";
                rpt.DataDefinition.FormulaFields["for_comp"].Text = "\"" + GlobalCls.Cname + "\"";
                rpt.DataDefinition.FormulaFields["station_"].Text = "\"" + invType + "\"";
                rpt.DataDefinition.FormulaFields["tin"].Text = "\"" + GlobalCls.unit_ + "\"";

                //rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + cname + "\"";
                if ((GlobalCls.Cname == "FLAMEX HOME APPLIANCES") || (GlobalCls.Cname == "SHAYAN PRODUCTS"))
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls._cm1 + "\"";
                    rpt.DataDefinition.FormulaFields["cname1"].Text = "\"" + GlobalCls._cm2 + "\"";
                }
                else
                {
                    rpt.DataDefinition.FormulaFields["cname"].Text = "\"" + GlobalCls.Cname + "\"";
                }

                rpt.DataDefinition.FormulaFields["add1_"].Text = "\"" + add1 + "\"";
                rpt.DataDefinition.FormulaFields["add2"].Text = "\"" + add2 + "\"";
                rpt.DataDefinition.FormulaFields["city"].Text = "\"" + city + "\"";
                rpt.DataDefinition.FormulaFields["gst"].Text = "\"" + gst + "\"";
                rpt.DataDefinition.FormulaFields["pan"].Text = "\"" + pan + "\"";

                crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
                crystalReportViewer1.ReportSource = rpt;


                #endregion                    
                break;
            }
        }
        private void CR_show_Load(object sender, EventArgs e)
        {
            crView();
        }
    }
}
