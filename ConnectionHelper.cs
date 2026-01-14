using System;
using System.Data.SQLite;
using System.IO;
using System.Data;
using System.Data.SqlClient;
//using System.Threading.Tasks;
using EIDAutoPoppulate.Debug;

namespace EIDAutoPoppulate.DataAccess
{
    public class ConnectionHelper
    {
        public static SQLiteConnection sqlCon()
        {
            try
            {
                //SQLiteConnection sCon = new SQLiteConnection("Data Source=" + AppDomain.CurrentDomain.BaseDirectory + "/ExcelID.db3;Version=3;New=False;Compress=True;Password=;");
                SQLiteConnection sCon = new SQLiteConnection("Data Source=" + System.Windows.Forms.Application.StartupPath + "\\Config.db3;Version=3;New=False;Compress=True;");
                sCon.Open();
                //sCon.ChangePassword("");
                return sCon;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return null;
            }
        }
        public static bool ExecuteNonQuery(string QueryString)
        {
            try
            {
                using (SQLiteConnection con = sqlCon())
                {
                    using (SQLiteCommand sCmd = new SQLiteCommand(QueryString, con))
                    {
                        sCmd.ExecuteNonQuery();
                        sCmd.Connection.Close();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return false;
            }
        }
        public  static bool ExecuteNonQuery(SQLiteCommand cmd)
        {
            try
            {
                cmd.Connection = sqlCon();
              cmd.ExecuteNonQuery();
             
                cmd.Connection.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static DataTable ExecuteDataTable(string QueryString)
        {
            
            DataTable dt = new DataTable();
            try
            {
                SQLiteConnection cn=sqlCon();
                SQLiteDataAdapter sda = new SQLiteDataAdapter(QueryString, cn);
                sda.Fill(dt);
                cn.Close();
            }
            catch (Exception ex)
            {
                logs.WriteLines("E123: "+ex.Message);
                logs.WriteLines("E123: "+QueryString);
               // LogHelper.log.Error(ex.Message);
            }
            return dt;
        }
       
        public static DataSet ExecuteDataSet(string QueryString)
        {
            DataSet ds = new DataSet();
            try
            {
                SQLiteConnection cn = sqlCon();
                SQLiteDataAdapter sda = new SQLiteDataAdapter(QueryString, cn);
                sda.Fill(ds);
                cn.Close();
            }
            catch (Exception ex)
            {
                //LogHelper.log.Error(ex.Message);  
            }
            return ds;
        }
        public static SQLiteCommand NewSqlLiteCommand(string querystring)
        {
            return new SQLiteCommand(querystring, sqlCon());
        }
        public static DataSet ExecuteDataSet(SQLiteCommand cmd)
        {
            DataSet ds = new DataSet();
            try
            {
                SQLiteDataAdapter sda = new SQLiteDataAdapter(cmd);
                sda.Fill(ds);
                cmd.Connection.Close();
            }
            catch (Exception ex)
            {
               // LogHelper.log.Error(ex.Message);
            }
            return ds;
        }
    }
}
