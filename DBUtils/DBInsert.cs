using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DBUtils
{

    public class DBInsert
    {
        public void Insert(string col1Value, int col2Value, string col3Value)
        {
            var dc = new DBCon();
            var dt = dc.ExecuteSelect("Select_Meisai", new[] {
                new SqlParameter("@id", 123)
            });


        }
    }


}
