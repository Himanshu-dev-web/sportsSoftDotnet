using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;

namespace Soft
{
    public static class GlobalCls
    {
        public static String EnqNo { get; set; }
        public static String EnqCStatus { get; set; }
        public static Boolean isfirm { get; set; }
        public static Boolean isPayment { get; set; }
        public static String value1_ { get; set; }
        public static String CGST { get; set; }
        public static String SGST { get; set; }
        public static String IGST { get; set; }

        public static DataTable DTLedger { get; set; }
        public static String Cname { get; set; }

        public static DateTime fdate { get; set; }
        public static DateTime tdate { get; set; }

        public static String accNumber { get; set; }
        public static String IFCS { get; set; }

        public static String PAN { get; set; }

        //Variable for amount to word
        public static int val1 { get; set; }
        public static int k_ { get; set; }
        public static string word_ { get; set; }

        public static string amtword_ { get; set; }

        public static String unit_ { get; set; }
        public static String rem1_ { get; set; }
        public static String rem2_ { get; set; }

        public static String _variable1 { get; set; }
        public static String _variable2 { get; set; }
        public static String _variable3 { get; set; }
        public static String _variable4 { get; set; }


        public static String _username { get; set; }
        public static String _password { get; set; }

        public static String _bank { get; set; }
        public static String _cm1 { get; set; }
        public static String _cm2 { get; set; }

        public static String rptFolder { get; set; }

        public static String _multitax { get; set; }

        
        


    }
}
