using System.Collections.Generic;
using System.Data.SqlClient;

namespace QuanLySinhVien.DAL.Entities
{
    public class Major
    {
        public int FacultyID { get; set; }
        public int MajorID { get; set; }
        public string Name { get; set; }
        public List<Major> GetByFaculty(int facultyId)
        {
            var list = new List<Major>();
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT FacultyID, MajorID, Name FROM Major WHERE FacultyID = @fid", conn))
                {
                    cmd.Parameters.AddWithValue("@fid", facultyId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Major
                            {
                                FacultyID = (int)reader["FacultyID"],
                                MajorID = (int)reader["MajorID"],
                                Name = reader["Name"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Save(Major major)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    INSERT INTO Major (FacultyID, MajorID, Name) 
                    VALUES (@fid, @mid, @name)", conn))
                {
                    cmd.Parameters.AddWithValue("@fid", major.FacultyID);
                    cmd.Parameters.AddWithValue("@mid", major.MajorID);
                    cmd.Parameters.AddWithValue("@name", major.Name);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public int GetNextMajorId(int facultyId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT ISNULL(MAX(MajorID), 0) + 1 
                    FROM Major 
                    WHERE FacultyID = @fid", conn))
                {
                    cmd.Parameters.AddWithValue("@fid", facultyId);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }
    }
}