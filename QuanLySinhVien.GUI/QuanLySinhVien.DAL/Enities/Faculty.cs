using System.Collections.Generic;
using System.Data.SqlClient;

namespace QuanLySinhVien.DAL.Entities
{
    public class Faculty
    {
        public int FacultyID { get; set; }
        public string FacultyName { get; set; }
        public List<Faculty> GetAll()
        {
            var list = new List<Faculty>();
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT FacultyID, FacultyName FROM Faculty", conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Faculty
                            {
                                FacultyID = (int)reader["FacultyID"],
                                FacultyName = reader["FacultyName"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}