using System.Collections.Generic;

namespace QuanLySinhVien.BUS
{
   
    public class FacultyBUS
    {
       
        private readonly QuanLySinhVien.DAL.Entities.Faculty _dal = new QuanLySinhVien.DAL.Entities.Faculty();

       
        public List<QuanLySinhVien.DAL.Entities.Faculty> GetAll() => _dal.GetAll();
    }
}
