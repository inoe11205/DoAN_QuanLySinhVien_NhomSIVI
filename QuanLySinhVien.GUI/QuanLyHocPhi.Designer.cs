namespace QuanLySinhVien.GUI
{
    partial class QuanLyHocPhi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvhocphi = new System.Windows.Forms.DataGridView();
            this.clnchonng = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.cbhe = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbhocky = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnthongbao = new System.Windows.Forms.Button();
            this.btnxuattong = new System.Windows.Forms.Button();
            this.btnchuadong = new System.Windows.Forms.Button();
            this.btndadong = new System.Windows.Forms.Button();
            this.btnall = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvhocphi)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvhocphi
            // 
            this.dgvhocphi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvhocphi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnchonng});
            this.dgvhocphi.Location = new System.Drawing.Point(12, 159);
            this.dgvhocphi.Name = "dgvhocphi";
            this.dgvhocphi.RowHeadersWidth = 51;
            this.dgvhocphi.RowTemplate.Height = 24;
            this.dgvhocphi.Size = new System.Drawing.Size(944, 237);
            this.dgvhocphi.TabIndex = 0;
            this.dgvhocphi.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvhocphi_CellContentClick);
            // 
            // clnchonng
            // 
            this.clnchonng.HeaderText = "Chọn";
            this.clnchonng.MinimumWidth = 6;
            this.clnchonng.Name = "clnchonng";
            this.clnchonng.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clnchonng.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.clnchonng.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(326, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Quản Lý Học Phí";
            // 
            // cbhe
            // 
            this.cbhe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbhe.FormattingEnabled = true;
            this.cbhe.Location = new System.Drawing.Point(358, 64);
            this.cbhe.Name = "cbhe";
            this.cbhe.Size = new System.Drawing.Size(166, 24);
            this.cbhe.TabIndex = 2;
            this.cbhe.SelectedIndexChanged += new System.EventHandler(this.cbhe_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(267, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(25, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Hệ";
            // 
            // cbhocky
            // 
            this.cbhocky.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbhocky.FormattingEnabled = true;
            this.cbhocky.Location = new System.Drawing.Point(358, 104);
            this.cbhocky.Name = "cbhocky";
            this.cbhocky.Size = new System.Drawing.Size(166, 24);
            this.cbhocky.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(267, 107);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Học kỳ";
            // 
            // btnthongbao
            // 
            this.btnthongbao.Location = new System.Drawing.Point(51, 415);
            this.btnthongbao.Name = "btnthongbao";
            this.btnthongbao.Size = new System.Drawing.Size(87, 23);
            this.btnthongbao.TabIndex = 6;
            this.btnthongbao.Text = "Thông báo";
            this.btnthongbao.UseVisualStyleBackColor = true;
            this.btnthongbao.Click += new System.EventHandler(this.btnThongBao_Click);
            // 
            // btnxuattong
            // 
            this.btnxuattong.Location = new System.Drawing.Point(163, 415);
            this.btnxuattong.Name = "btnxuattong";
            this.btnxuattong.Size = new System.Drawing.Size(75, 23);
            this.btnxuattong.TabIndex = 7;
            this.btnxuattong.Text = "Xuất tổng";
            this.btnxuattong.UseVisualStyleBackColor = true;
            this.btnxuattong.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // btnchuadong
            // 
            this.btnchuadong.Location = new System.Drawing.Point(270, 415);
            this.btnchuadong.Name = "btnchuadong";
            this.btnchuadong.Size = new System.Drawing.Size(129, 23);
            this.btnchuadong.TabIndex = 8;
            this.btnchuadong.Text = "Chọn chưa đóng";
            this.btnchuadong.UseVisualStyleBackColor = true;
            this.btnchuadong.Click += new System.EventHandler(this.btnChuaDong_Click);
            // 
            // btndadong
            // 
            this.btndadong.Location = new System.Drawing.Point(421, 415);
            this.btndadong.Name = "btndadong";
            this.btndadong.Size = new System.Drawing.Size(129, 23);
            this.btndadong.TabIndex = 9;
            this.btndadong.Text = "Chọn đã đóng";
            this.btndadong.UseVisualStyleBackColor = true;
            this.btndadong.Click += new System.EventHandler(this.btnDaDong_Click);
            // 
            // btnall
            // 
            this.btnall.Location = new System.Drawing.Point(579, 415);
            this.btnall.Name = "btnall";
            this.btnall.Size = new System.Drawing.Size(130, 23);
            this.btnall.TabIndex = 10;
            this.btnall.Text = "Chọn tất cả";
            this.btnall.UseVisualStyleBackColor = true;
            this.btnall.Click += new System.EventHandler(this.btnall_Click);
            // 
            // QuanLyHocPhi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(999, 450);
            this.Controls.Add(this.btnall);
            this.Controls.Add(this.btndadong);
            this.Controls.Add(this.btnchuadong);
            this.Controls.Add(this.btnxuattong);
            this.Controls.Add(this.btnthongbao);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbhocky);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbhe);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvhocphi);
            this.Name = "QuanLyHocPhi";
            this.Text = "QuanLyHocPhi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvhocphi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvhocphi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbhe;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbhocky;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnthongbao;
        private System.Windows.Forms.Button btnxuattong;
        private System.Windows.Forms.Button btnchuadong;
        private System.Windows.Forms.Button btndadong;
        private System.Windows.Forms.DataGridViewCheckBoxColumn clnchonng;
        private System.Windows.Forms.Button btnall;
    }
}