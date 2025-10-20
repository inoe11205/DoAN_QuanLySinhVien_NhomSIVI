using QuanLySinhVien.DAL.Entities;
using System;
using System.Collections.Generic;

namespace QuanLySinhVien.BUS
{
    public class StudentBUS
    {
        private readonly QuanLySinhVien.DAL.Entities.Student _dal = new QuanLySinhVien.DAL.Entities.Student();

        public List<QuanLySinhVien.DAL.Entities.Student> GetAllWithDisplayNames() => _dal.GetAllWithDisplayNames();

        public void Save(QuanLySinhVien.DAL.Entities.Student student)
        {
            if (string.IsNullOrWhiteSpace(student.StudentID))
                throw new ArgumentException("Mã sinh viên không được để trống.");
            if (string.IsNullOrWhiteSpace(student.FullName))
                throw new ArgumentException("Họ tên không được để trống.");
            if (student.AverageScore < 0 || student.AverageScore > 10)
                throw new ArgumentException("GPA phải từ 0 đến 10.");

            _dal.Save(student);
        }
        public void Delete(string studentId)
        {
            _dal.Delete(studentId);
        }
        public List<Student> GetWithoutMajor()
        {
            return _dal.GetWithoutMajor();
        }

    }
}
