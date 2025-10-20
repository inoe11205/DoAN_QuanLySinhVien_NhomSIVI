using QuanLySinhVien.BUS;
using QuanLySinhVien.DAL;
using QuanLySinhVien.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySinhVien.GUI
{
    public partial class QuanLySinhVien : Form
    {
        private readonly StudentBUS _studentBus = new StudentBUS();
        private readonly FacultyBUS _facultyBus = new FacultyBUS();
        private readonly MajorBUS _majorBus = new MajorBUS();

        // Lưu trạng thái chuyên ngành đã chọn
        private int _selectedMajorId = -1;
        private string _selectedMajorName = "Chưa có";
        private string _avatarPath = "";

        public QuanLySinhVien()
        {
            InitializeComponent();
            LoadData();
            this.btnthem.Click += new System.EventHandler(this.btnthem_Click);
            this.btnxoa.Click += new System.EventHandler(this.btnxoa_Click);
            this.cbbkhoa.SelectedIndexChanged += cbbkhoa_SelectedIndexChanged;

        }

        private void LoadData()
        {
            LoadKhoa();
            ResetChuyenNganhUI();
            LoadDGV();
        }

        private void LoadKhoa()
        {
            try
            {
                var faculties = _facultyBus.GetAll();
                cbbkhoa.DataSource = faculties;
                cbbkhoa.DisplayMember = "FacultyName";
                cbbkhoa.ValueMember = "FacultyID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách khoa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetChuyenNganhUI()
        {
            _selectedMajorId = -1;
            _selectedMajorName = "Chưa có";
        }

        private void LoadDGV()
        {
            try
            {
                // Xóa dữ liệu cũ
                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();

                // Tạo cột có tên
                dataGridView1.Columns.Add("clnmassv", "MSSV");
                dataGridView1.Columns.Add("clnhoten", "Họ Tên");
                dataGridView1.Columns.Add("clnkhoa", "Khoa");
                dataGridView1.Columns.Add("clnGPA", "GPA");
                dataGridView1.Columns.Add("clnchuyennganh", "Chuyên ngành");
                dataGridView1.Columns.Add("clnavt", "Ảnh"); // ← Tên cột phải khớp

                var students = _studentBus.GetAllWithDisplayNames();
                foreach (var s in students)
                {
                    dataGridView1.Rows.Add(
                        s.StudentID,
                        s.FullName,
                        s.FacultyName,
                        s.AverageScore,
                        s.DisplayMajorName,
                        s.Avatar  // ← Chỉ lưu tên file, không lưu đường dẫn đầy đủ
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách sinh viên: " + ex.Message);
            }
        }

        private const string IMAGES_FOLDER = @"D:\QuanLySinhVien.GUI\Images";
        // === SỰ KIỆN NÚT ===

        private void btnthemanh_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "Chọn ảnh đại diện";
                    ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        string selectedPath = ofd.FileName;
                        string extension = Path.GetExtension(selectedPath);
                        string studentId = txtmssv.Text.Trim();

                        if (string.IsNullOrEmpty(studentId))
                        {
                            MessageBox.Show("Vui lòng nhập MSSV trước khi chọn ảnh!",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // === Đường dẫn thư mục cố định ===
                        string imagesDir = IMAGES_FOLDER;

                        // Tạo thư mục nếu chưa tồn tại
                        if (!Directory.Exists(imagesDir))
                            Directory.CreateDirectory(imagesDir);

                        // Đặt tên file theo mẫu {MSSV}.{ext}
                        string fileName = $"{studentId}{extension}";
                        string destPath = Path.Combine(imagesDir, fileName);

                        // === Xóa ảnh cũ nếu có ===
                        if (!string.IsNullOrEmpty(_avatarPath))
                        {
                            string oldPath = Path.Combine(imagesDir, _avatarPath);
                            if (File.Exists(oldPath) && !string.Equals(oldPath, destPath, StringComparison.OrdinalIgnoreCase))
                            {
                                try { File.Delete(oldPath); }
                                catch { /* bỏ qua lỗi nếu file đang dùng */ }
                            }
                        }

                        // === Sao chép ảnh mới vào thư mục Images ===
                        File.Copy(selectedPath, destPath, true);

                        // === Hiển thị ảnh lên PictureBox (không khóa file) ===
                        using (var fs = new FileStream(destPath, FileMode.Open, FileAccess.Read))
                        {
                            pbavt.Image = Image.FromStream(fs);
                        }
                        pbavt.SizeMode = PictureBoxSizeMode.Zoom;

                        // === Chỉ lưu tên file để ghi vào DB ===
                        _avatarPath = fileName;

                        MessageBox.Show($"Đã thêm ảnh vào: {destPath}",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm ảnh: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                string mssv = txtmssv.Text.Trim();
                string hoten = txthoten.Text.Trim();
                string dtbText = txtdtb.Text.Trim();

                if (string.IsNullOrEmpty(mssv) || string.IsNullOrEmpty(hoten))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ MSSV và Họ tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!float.TryParse(dtbText, out float dtb) || dtb < 0 || dtb > 10)
                {
                    MessageBox.Show("GPA phải là số từ 0 đến 10!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int facultyId = (int)cbbkhoa.SelectedValue;

                var student = new Student
                {
                    StudentID = mssv,
                    FullName = hoten,
                    AverageScore = dtb,
                    FacultyID = facultyId,
                    MajorID = _selectedMajorId, // -1 nếu chưa chọn
                    Avatar = _avatarPath
                };

                _studentBus.Save(student);
                MessageBox.Show("Lưu sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDGV();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn một sinh viên để xóa!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy MSSV và tên file Avatar từ dòng đang chọn
                string mssv = "";
                string avatarFile = "";

                if (dataGridView1.Columns.Contains("StudentID"))
                {
                    mssv = dataGridView1.SelectedRows[0].Cells["StudentID"].Value?.ToString();
                }
                else if (dataGridView1.Columns.Contains("clnmassv"))
                {
                    mssv = dataGridView1.SelectedRows[0].Cells["clnmassv"].Value?.ToString();
                }

                if (dataGridView1.Columns.Contains("clnavt"))
                {
                    avatarFile = dataGridView1.SelectedRows[0].Cells["clnavt"].Value?.ToString();
                }

                if (string.IsNullOrWhiteSpace(mssv))
                {
                    MessageBox.Show("Không thể xác định MSSV để xóa!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Xác nhận trước khi xóa
                var confirm = MessageBox.Show(
                    $"Bạn có chắc muốn xóa sinh viên có MSSV: {mssv}?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.No)
                    return;

                // === Xóa sinh viên trong DB ===
                _studentBus.Delete(mssv);

                // === Xóa ảnh tương ứng trong thư mục D: ===
                if (!string.IsNullOrEmpty(avatarFile))
                {
                    string imagesDir = IMAGES_FOLDER;
                    string fullPath = Path.Combine(imagesDir, avatarFile);

                    if (File.Exists(fullPath))
                    {
                        try
                        {
                            File.Delete(fullPath);
                            Console.WriteLine($"Đã xóa ảnh: {fullPath}");
                        }
                        catch (Exception exDel)
                        {
                            MessageBox.Show($"Không thể xóa ảnh {avatarFile}: {exDel.Message}",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }

                MessageBox.Show("Đã xóa sinh viên và ảnh tương ứng!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                

                // Làm mới lại danh sách và xóa dữ liệu nhập
                LoadDGV();
                ClearInputs();
                pbavt.Image = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa sinh viên: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void RefreshStudentList()
        {
            LoadDGV();
        }


        // === MENU ===

        private void đăngKýChuyênNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new DangKyChuyenNganh(this); // truyền form hiện tại vào
            form.ShowDialog(); // dùng ShowDialog để đợi đến khi form con đóng lại
        }


        // === HIỂN THỊ DỮ LIỆU KHI CHỌN DÒNG ===
        private void cbbkhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbkhoa.Focused) // chỉ khi người dùng đổi thật, không phải khi load
            {
                _selectedMajorId = -1;
                _selectedMajorName = "Chưa có";
                MessageBox.Show("Đổi khoa => chuyên ngành được đặt lại thành 'Chưa có'.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            var row = dataGridView1.SelectedRows[0];
            txtmssv.Text = row.Cells["clnmassv"].Value?.ToString() ?? "";
            txthoten.Text = row.Cells["clnhoten"].Value?.ToString() ?? "";
            txtdtb.Text = row.Cells["clnGPA"].Value?.ToString() ?? "";

            // Chọn Khoa
            string khoaName = row.Cells["clnkhoa"].Value?.ToString();
            if (!string.IsNullOrEmpty(khoaName))
            {
                
                var faculties = _facultyBus.GetAll();
                var selected = faculties.FirstOrDefault(f => f.FacultyName == khoaName);
                if (selected != null)
                    cbbkhoa.SelectedValue = selected.FacultyID;
            }

            // === HIỂN THỊ ẢNH ===
            string avatarFile = row.Cells["clnavt"].Value?.ToString();
            if (!string.IsNullOrEmpty(avatarFile))
            {
                string imagesDir = IMAGES_FOLDER; // ← Không ghi đè bằng BaseDirectory
                string fullPath = Path.Combine(imagesDir, avatarFile);

                //string fullPath = Path.Combine(IMAGES_FOLDER, avatarFile);
                if (File.Exists(fullPath))
                {
                    try
                    {
                        // Dùng FileStream để tránh khóa file
                        using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                        {
                            pbavt.Image = Image.FromStream(fs);
                        }
                        pbavt.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải ảnh: " + ex.Message);
                        pbavt.Image = null;
                    }
                }
                else
                {
                    pbavt.Image = null;
                }
            }
            else
            {
                pbavt.Image = null;
            }
        }



        private void ClearInputs()
        {
            txtmssv.Clear();
            txthoten.Clear();
            txtdtb.Clear();
            _avatarPath = "";
            pbavt.Image = null;
            LoadKhoa();
            ResetChuyenNganhUI();
        }

        private void cbcheckchuyennganh_CheckedChanged(object sender, EventArgs e)
        {
            if (cbcheckchuyennganh.Checked)
            {
                var chuaCo = _studentBus.GetWithoutMajor();
                dataGridView1.Rows.Clear();
                foreach (var s in chuaCo)
                {
                    dataGridView1.Rows.Add(
                        s.StudentID, s.FullName, s.FacultyName, s.AverageScore, s.DisplayMajorName
                    );
                }
            }
            else LoadDGV();

        }

        private void quảnLýHọcPhíToolStripMenuItem_Click(object sender, EventArgs e)
        {
            QuanLyHocPhi form = new QuanLyHocPhi();
            form.ShowDialog();
        }
    }
}