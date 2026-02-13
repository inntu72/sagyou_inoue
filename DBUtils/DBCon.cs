using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Xml.Linq;

namespace DBUtils
{
    public class DBCon
    {

        // TODO:適宜変更
        private const string xmlPath = @"C:\Users\sugita.motoki\Documents\Visual Studio 2013\Projects\Teams通知発砲スケルトンさん\InvoiceUpRemind\sql.xml";

        // xmlファイルの情報格納用
        private XElement rootElement;

        /// <summary>
        /// DB接続文字列を設定
        /// </summary>
        /// <param name="xmlPath">sqlを記入するxmlファイルのパス</param>
        public XElement ConSetting()
        {

            try
            {
                XElement root = LoadXml(xmlPath);
                //XElement connElement = root.Element("connectionStrings");

                rootElement = root;
                return rootElement;

            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// xmlファイルの設定
        /// </summary>
        /// <param name="path">sqlを記入するxmlファイルパス</param>
        private XElement LoadXml(string xmlPath)
        {

            try
            {

                XDocument doc = XDocument.Load(xmlPath);
                XElement root = doc.Element("root");
                if (root == null)
                {
                    // TODO:エラー処理どうする
                    //throw new InvalidOperationException("XMLのルート要素が見つかりません。");
                }
                return root;
            }
            catch (Exception)
            {
                throw;
            }
        }


        private string LoadSql(string sqlType)
        {
            // DB 接続設定（XML）を読み込む
            DBCon dc = new DBCon();

            XElement root = dc.ConSetting();
            try
            {
                XElement sqlElem = root.Element(sqlType);
                return sqlElem.Value.Trim();
            }
            catch (Exception)
            {
                // TODO:エラー処理どうする
                //throw new InvalidOperationException("指定されたSQLタイプが見つかりません。");
                return null;
            }

        }


        // SELECT用
        public DataTable ExecuteSelect(string sqlType, SqlParameter[] sqlParams)
        {
            string sql = LoadSql(sqlType);
            using var con = new SqlConnection("connectionStrings");
            con.Open();

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddRange(sqlParams);

            using var adapter = new SqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }


        // INSERT / UPDATE / DELETE 用
        public int ExecuteNonQuery(string sqlType, SqlParameter[] sqlParams)
        {
            string sql = LoadSql(sqlType);
            using var con = new SqlConnection("connectionStrings");
            con.Open();

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddRange(sqlParams);

            using var tran = con.BeginTransaction();

            try
            {

                int result = cmd.ExecuteNonQuery();
                tran.Commit();

                return result;
            }
            catch (Exception)

            {
                tran.Rollback();
                return 0;
            }

        }
    }
}
