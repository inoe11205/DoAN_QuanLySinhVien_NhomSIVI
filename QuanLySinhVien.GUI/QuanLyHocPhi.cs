    using ClosedXML.Excel; // Cài thêm qua NuGet
    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.IO;
    using System.Net;
    using System.Net.Mail;
    using System.Windows.Forms;

    namespace QuanLySinhVien.GUI
    {
        public partial class QuanLyHocPhi : Form
        {
            private readonly string connectionString =
                "Server=LENHAN\\SQLEXPRESS;Database=QuanLySinhVien;Trusted_Connection=True;";

            private DataTable hocPhiTable;

            public QuanLyHocPhi()
            {
                InitializeComponent();
                LoadHe();
                LoadHocKy();
                LoadHocPhiData();
            }

            // === LOAD HỆ ===
            private void LoadHe()
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT HeID, HeName FROM He", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Thêm dòng "Tất cả" để xem toàn bộ
                    DataRow allRow = dt.NewRow();
                    allRow["HeID"] = 0;
                    allRow["HeName"] = "Tất cả";
                    dt.Rows.InsertAt(allRow, 0);

                    cbhe.DataSource = dt;
                    cbhe.DisplayMember = "HeName";
                    cbhe.ValueMember = "HeID";
                }
            }

            // === LOAD HỌC KỲ ===
            private void LoadHocKy()
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT HocKyID, TenHocKy + ' - ' + NamHoc AS HienThi FROM HocKy", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cbhocky.DataSource = dt;
                    cbhocky.DisplayMember = "HienThi";
                    cbhocky.ValueMember = "HocKyID";
                }
            }

        // === LOAD DỮ LIỆU HỌC PHÍ ===
        private void LoadHocPhiData(string tinhTrang = "", int heId = 0)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = @"
                SELECT 
                    hp.StudentID, 
                    hp.HoTen, 
                    ISNULL(s.HeID, 0) AS HeID, 
                    ISNULL(h.HeName, 'Chưa phân hệ') AS HeName, 
                    hp.Email, 
                    hp.SDT, 
                    hp.HocPhi, 
                    hp.TinhTrang
                FROM HocPhiSinhVien hp
                INNER JOIN Student s ON hp.StudentID = s.StudentID
                LEFT JOIN He h ON s.HeID = h.HeID
                WHERE 1=1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(tinhTrang))
                        {
                            query += " AND hp.TinhTrang = @tinhTrang";
                            cmd.Parameters.AddWithValue("@tinhTrang", tinhTrang);
                        }
                        if (heId > 0) // Chỉ lọc nếu chọn hệ cụ thể
                        {
                            query += " AND s.HeID = @heId";
                            cmd.Parameters.AddWithValue("@heId", heId);
                        }

                        cmd.CommandText = query;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        hocPhiTable = dt;
                        dgvhocphi.DataSource = dt;
                        dgvhocphi.AutoGenerateColumns = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tải dữ liệu học phí:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // === SỰ KIỆN CHỌN HỆ (lọc tự động) ===
        private void cbhe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbhe.SelectedValue == null || cbhe.SelectedIndex == -1) return;

            // Kiểm tra giá trị hợp lệ
            if (int.TryParse(cbhe.SelectedValue.ToString(), out int heId))
            {
                LoadHocPhiData("", heId);
            }
        }

        // === NÚT "ĐÃ ĐÓNG" ===
        private void btnDaDong_Click(object sender, EventArgs e)
            {
                int heId = Convert.ToInt32(cbhe.SelectedValue);
                LoadHocPhiData("Đã đóng", heId);
            }

            // === NÚT "CHƯA ĐÓNG" ===
            private void btnChuaDong_Click(object sender, EventArgs e)
            {
                int heId = Convert.ToInt32(cbhe.SelectedValue);
                LoadHocPhiData("Chưa đóng", heId);
            }

        // === NÚT "THÔNG BÁO" ===
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        private void btnThongBao_Click(object sender, EventArgs e)
        {
            if (dgvhocphi.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để gửi mail!", "Thông báo");
                return;
            }

            bool hasSelected = false;
            foreach (DataGridViewRow row in dgvhocphi.Rows)
            {
                var chkCell = row.Cells["clnchonng"] as DataGridViewCheckBoxCell;
                if (chkCell?.Value != null && chkCell.Value is bool isChecked && isChecked)
                {
                    hasSelected = true;
                    string email = row.Cells["Email"].Value?.ToString();
                    string ten = row.Cells["HoTen"].Value?.ToString();
                    string tinhTrang = row.Cells["TinhTrang"].Value?.ToString();

                    if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
                    {
                        MessageBox.Show($"Email không hợp lệ cho {ten}: {email}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        continue;
                    }

                    string subject = "Thông báo học phí";
                    string body = (tinhTrang == "Chưa đóng")
                        ? $"Xin chào {ten},\n\nBạn hiện chưa hoàn tất học phí. Vui lòng nộp sớm để tránh bị khóa đăng ký học phần."
                        : $"Xin chào {ten},\n\nNhà trường xác nhận bạn đã hoàn tất học phí. Cảm ơn bạn!";

                    try
                    {
                        SendEmail(email, subject, body);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi gửi email cho {ten}: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            if (!hasSelected)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 sinh viên để gửi thông báo!", "Thông báo");
                return;
            }

            MessageBox.Show("Đã gửi mail đến các sinh viên được chọn!", "Thành công");
        }

        private void SendEmail(string to, string subject, string body)
        {
            // ⚠️ === THAY THẾ BẰNG THÔNG TIN CỦA BẠN ===
            string fromEmail = "turtle2773@gmail.com";       // ← Gmail của bạn
            string appPassword = "lqcpynxdxsrclynq";        // ← App Password 16 ký tự (không có khoảng trắng!)

            using (var mail = new MailMessage())
            {
                mail.From = new MailAddress(fromEmail);
                mail.To.Add(to);
                mail.Subject = subject;
                mail.Body = body;

                using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(fromEmail, appPassword.Replace(" ", ""));
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }

        // === NÚT "TÍNH TỔNG & XUẤT EXCEL" ===
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (hocPhiTable == null || hocPhiTable.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                return;
            }

            // Tính tổng
            decimal tongDaDong = 0, tongChuaDong = 0;
            foreach (DataRow row in hocPhiTable.Rows)
            {
                decimal hocPhi = Convert.ToDecimal(row["HocPhi"]);
                if (row["TinhTrang"].ToString() == "Đã đóng")
                    tongDaDong += hocPhi;
                else
                    tongChuaDong += hocPhi;
            }

            // Lấy tên học kỳ từ ComboBox (nếu có chọn)
            string hocKyText = "TatCa";
            if (cbhocky.SelectedValue != null)
            {
                // Giả sử DisplayMember là "HienThi" → giá trị hiển thị như "Học kỳ 1A - 2024-2025"
                hocKyText = cbhocky.Text;
            }

            // Loại bỏ ký tự không hợp lệ trong tên file
            string invalidChars = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            foreach (char c in invalidChars)
            {
                hocKyText = hocKyText.Replace(c.ToString(), "");
            }

            // Tạo tên file
            string fileName = $"DanhSachHocPhi_{hocKyText}.xlsx";
            string folderPath = @"D:\QuanLySinhVien.GUI";
            string filePath = Path.Combine(folderPath, fileName);

            // Tạo thư mục nếu chưa có
            Directory.CreateDirectory(folderPath);

            // Xuất Excel
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add(hocPhiTable, "HocPhi");
                    ws.Cell(hocPhiTable.Rows.Count + 3, 1).Value = "Tổng đã đóng:";
                    ws.Cell(hocPhiTable.Rows.Count + 3, 2).Value = tongDaDong;
                    ws.Cell(hocPhiTable.Rows.Count + 4, 1).Value = "Tổng chưa đóng:";
                    ws.Cell(hocPhiTable.Rows.Count + 4, 2).Value = tongChuaDong;

                    workbook.SaveAs(filePath);
                }

                MessageBox.Show($"Đã xuất file Excel tại:\n{filePath}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất file: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvhocphi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnall_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvhocphi.Rows)
            {
                if (row.IsNewRow) continue; // bỏ qua dòng trống
                var checkBoxCell = row.Cells["clnchonng"] as DataGridViewCheckBoxCell;
                if (checkBoxCell != null)
                    checkBoxCell.Value = true;
            }
            dgvhocphi.Refresh();
        }
    }
    }
