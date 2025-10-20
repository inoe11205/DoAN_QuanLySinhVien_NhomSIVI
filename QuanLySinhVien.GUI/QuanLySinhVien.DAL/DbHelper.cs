using System;
using System.Configuration;
using System.Data.SqlClient;

namespace QuanLySinhVien.DAL
{
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["MyDB"]?.ConnectionString;
                if (string.IsNullOrWhiteSpace(cs))
                    throw new InvalidOperationException("Connection string 'MyDB' không tồn tại trong App.config / web.config.");
                return cs;
            }
        }

        public static SqlConnection GetConnection() => new SqlConnection(ConnectionString);
    }
}
