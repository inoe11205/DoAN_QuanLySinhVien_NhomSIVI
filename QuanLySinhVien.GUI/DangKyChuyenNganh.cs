using QuanLySinhVien.BUS;
using QuanLySinhVien.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySinhVien.GUI
{
    public partial class DangKyChuyenNganh : Form
    {
        private readonly FacultyBUS _facultyBus = new FacultyBUS();
        private readonly MajorBUS _majorBus = new MajorBUS();
        private readonly StudentBUS _studentBus = new StudentBUS();
        private readonly QuanLySinhVien _mainForm;  // form cha
        private List<Student> _students = new List<Student>();

        public DangKyChuyenNganh(QuanLySinhVien mainForm = null)
        {
            InitializeComponent();
            _mainForm = mainForm;
            LoadKhoa();

            cbkhoachuacn.SelectedIndexChanged += Cbkhoa_SelectedIndexChanged;
            btndkychuyennganh.Click += Btndkychuyennganh_Click;
        }

        private void LoadKhoa()
        {
            cbkhoachuacn.DataSource = _facultyBus.GetAll();
            cbkhoachuacn.DisplayMember = "FacultyName";
            cbkhoachuacn.ValueMember = "FacultyID";
            cbkhoachuacn.SelectedIndex = -1;
        }

        private void Cbkhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbkhoachuacn.SelectedValue == null) return;
            int facultyId = (int)cbkhoachuacn.SelectedValue;
            LoadStudentsWithoutMajor(facultyId);
            LoadMajors(facultyId);
        }

        private void LoadStudentsWithoutMajor(int facultyId)
        {
            var all = _studentBus.GetWithoutMajor();
            _students = all.Where(s => s.FacultyID == facultyId).ToList();

            dgvhocphi.Rows.Clear();
            foreach (var s in _students)
            {
                dgvhocphi.Rows.Add(false, s.StudentID, s.FullName, s.FacultyName, s.AverageScore);
            }
        }

        private void LoadMajors(int facultyId)
        {
            cbnganhcn.DataSource = _majorBus.GetByFaculty(facultyId);
            cbnganhcn.DisplayMember = "Name";
            cbnganhcn.ValueMember = "MajorID";
            cbnganhcn.SelectedIndex = -1;
        }
      

        private void Btndkychuyennganh_Click(object sender, EventArgs e)
        {
            if (cbnganhcn.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn chuyên ngành!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedMajorId = (int)cbnganhcn.SelectedValue;
            int countUpdated = 0;

            foreach (DataGridViewRow row in dgvhocphi.Rows)
            {
                bool isChecked = Convert.ToBoolean(row.Cells["clnchon"].Value);
                if (isChecked)
                {
                    string studentId = row.Cells["Clnmssvchuacn"].Value.ToString();
                    var student = _students.FirstOrDefault(s => s.StudentID == studentId);
                    if (student != null)
                    {
                        student.MajorID = selectedMajorId;
                        _studentBus.Save(student);
                        countUpdated++;
                    }
                }
            }

            if (countUpdated > 0)
            {
                MessageBox.Show($"Đã đăng ký chuyên ngành cho {countUpdated} sinh viên!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Gọi form chính cập nhật lại danh sách
                _mainForm?.RefreshStudentList();

                // Đóng form sau khi hoàn tất
                this.Close();
            }
            else
            {
                MessageBox.Show("Bạn chưa chọn sinh viên nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
