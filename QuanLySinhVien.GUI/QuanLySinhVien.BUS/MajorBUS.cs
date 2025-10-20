using System.Collections.Generic;

namespace QuanLySinhVien.BUS
{
    public class MajorBUS
    {
        private readonly QuanLySinhVien.DAL.Entities.Major _dal = new QuanLySinhVien.DAL.Entities.Major();

        
        public List<QuanLySinhVien.DAL.Entities.Major> GetByFaculty(int facultyId) => _dal.GetByFaculty(facultyId);

        public void Save(QuanLySinhVien.DAL.Entities.Major major)
        {
           
            major.MajorID = _dal.GetNextMajorId(major.FacultyID);
            _dal.Save(major);
        }
    }
}
