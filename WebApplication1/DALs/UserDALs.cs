using System.Data.OleDb;
using System.Collections.Generic;
using WebApplication1.Models;
using System;

namespace WebApplication1.DALs
{
    public class UserDALs
    {
        // 請確保此路徑與你電腦上的 mdb 檔案位置一致
        private readonly string _connStr = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\user\source\repos\WebApplication1\WebApplication1\MyAccessDB.mdb";

        public Boolean Authorize(string uid, string password)
        {
            Boolean result = false;
            using (OleDbConnection conn = new OleDbConnection(_connStr))
            {
                conn.Open();
                //string SqlStr = "select * from [Users] where [Name]=@uid and [Password]=@password";
                string SqlStr = "select * from [Users] where [Name]=? and [Password]=?";
                OleDbCommand cmd = new OleDbCommand(SqlStr, conn);
                cmd.Parameters.Add(new OleDbParameter("Name", uid));
                cmd.Parameters.Add(new OleDbParameter("Password", password));
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    if (reader != null && reader.HasRows) { result = true; }
                    else { result = false; }
                }
            }
            return result;
        }

        public List<Message> GetAllMessages()
        {
            List<Message> list = new List<Message>();
            using (OleDbConnection conn = new OleDbConnection(_connStr))
            {
                string sql = "SELECT * FROM [Messages] ORDER BY [P_Date] DESC";
                OleDbCommand cmd = new OleDbCommand(sql, conn);
                conn.Open();
                using (OleDbDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Message
                        {
                            Subject = reader["Subject"].ToString(),
                            MainContent = reader["MainContent"].ToString(),
                            Userid = reader["Userid"].ToString(),
                            P_Date = reader["P_Date"] != DBNull.Value ? Convert.ToDateTime(reader["P_Date"]) : DateTime.Now
                        });
                    }
                }
            }
            return list;
        }

        public bool AddMessage(Message msg)
        {
            using (OleDbConnection conn = new OleDbConnection(_connStr))
            {
                // 確保 SQL 語法正確
                string sql = "INSERT INTO [Messages] ([Subject], [MainContent], [Userid], [P_Date]) VALUES (?, ?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                // 1. 文字欄位 (短文字/備忘)
                cmd.Parameters.Add(new OleDbParameter("Subject", (object)msg.Subject ?? DBNull.Value));
                cmd.Parameters.Add(new OleDbParameter("MainContent", (object)msg.MainContent ?? DBNull.Value));
                cmd.Parameters.Add(new OleDbParameter("Userid", (object)msg.Userid ?? DBNull.Value));

                // 2. 日期欄位修正：直接傳入 DateTime 物件，不要 .ToString()
                // 這樣 OleDb 會自動幫你處理 Access 要求的日期格式
                cmd.Parameters.Add(new OleDbParameter("P_Date", DateTime.Now));

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }
    }
}
