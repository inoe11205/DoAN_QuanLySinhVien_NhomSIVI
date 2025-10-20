using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QuanLySinhVien.DAL.Entities
{
    public class Student
    {
        public string StudentID { get; set; }
        public string FullName { get; set; }
        public float AverageScore { get; set; }
        public int FacultyID { get; set; }
        public int MajorID { get; set; } // -1 = chưa đăng ký chuyên ngành
        public string Avatar { get; set; }
        public string DisplayMajorName { get; set; } // Dùng để hiển thị trong DGV
        public string FacultyName { get; set; }
        public List<Student> GetAllWithDisplayNames()
        {
            var list = new List<Student>();
            string query = @"
                SELECT 
                    s.StudentID, s.FullName, s.AverageScore, s.FacultyID, s.MajorID, s.Avatar,
                    f.FacultyName,
                    CASE 
                        WHEN s.MajorID = -1 THEN N'Chưa có'
                        WHEN m.Name IS NULL THEN N'Chưa có'
                        ELSE m.Name
                    END AS DisplayMajorName
                FROM Student s
                JOIN Faculty f ON s.FacultyID = f.FacultyID
                LEFT JOIN Major m ON s.FacultyID = m.FacultyID AND s.MajorID = m.MajorID";

            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Student
                            {
                                StudentID = reader["StudentID"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                AverageScore = float.Parse(reader["AverageScore"].ToString()),
                                FacultyID = (int)reader["FacultyID"],
                                MajorID = (int)reader["MajorID"],
                                Avatar = reader["Avatar"]?.ToString() ?? "",
                                FacultyName = reader["FacultyName"].ToString(),
                                DisplayMajorName = reader["DisplayMajorName"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public bool Exists(string studentId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM Student WHERE StudentID = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", studentId);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public void Save(Student student)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                string sql = Exists(student.StudentID)
                    ? "UPDATE Student SET FullName=@fn, AverageScore=@as, FacultyID=@fid, MajorID=@mid, Avatar=@av WHERE StudentID=@id"
                    : "INSERT INTO Student (StudentID, FullName, AverageScore, FacultyID, MajorID, Avatar) VALUES (@id, @fn, @as, @fid, @mid, @av)";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", student.StudentID);
                    cmd.Parameters.AddWithValue("@fn", student.FullName);
                    cmd.Parameters.AddWithValue("@as", student.AverageScore);
                    cmd.Parameters.AddWithValue("@fid", student.FacultyID);
                    cmd.Parameters.AddWithValue("@mid", student.MajorID);
                    cmd.Parameters.AddWithValue("@av", student.Avatar ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Delete(string studentId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Student WHERE StudentID = @id", conn);
                cmd.Parameters.AddWithValue("@id", studentId);
                cmd.ExecuteNonQuery();
            }
        }
        public List<Student> GetWithoutMajor()
        {
            var list = new List<Student>();
            using (var conn = DbHelper.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT s.*, f.FacultyName FROM Student s " +
                    "JOIN Faculty f ON s.FacultyID = f.FacultyID " +
                    "WHERE s.MajorID IS NULL OR s.MajorID <= 0", conn);

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Student
                    {
                        StudentID = reader["StudentID"].ToString(),
                        FullName = reader["FullName"].ToString(),
                        FacultyID = Convert.ToInt32(reader["FacultyID"]),
                        FacultyName = reader["FacultyName"].ToString(),
                        AverageScore = Convert.ToSingle(reader["AverageScore"]),
                        MajorID = reader["MajorID"] == DBNull.Value ? -1 : Convert.ToInt32(reader["MajorID"]),
                        DisplayMajorName = "Chưa có"
                    });
                }
            }
            return list;
        }

    }
}