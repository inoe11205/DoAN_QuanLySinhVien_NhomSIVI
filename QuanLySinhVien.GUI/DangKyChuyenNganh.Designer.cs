namespace QuanLySinhVien.GUI
{
    partial class DangKyChuyenNganh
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
            this.label1 = new System.Windows.Forms.Label();
            this.cbkhoachuacn = new System.Windows.Forms.ComboBox();
            this.cbnganhcn = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.clnchon = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Clnmssvchuacn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnhotenchuacn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnKhoacn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnGPAchuacn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btndkychuyennganh = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvhocphi)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvhocphi
            // 
            this.dgvhocphi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvhocphi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnchon,
            this.Clnmssvchuacn,
            this.clnhotenchuacn,
            this.clnKhoacn,
            this.clnGPAchuacn});
            this.dgvhocphi.Location = new System.Drawing.Point(48, 174);
            this.dgvhocphi.Name = "dgvhocphi";
            this.dgvhocphi.RowHeadersWidth = 51;
            this.dgvhocphi.RowTemplate.Height = 24;
            this.dgvhocphi.Size = new System.Drawing.Size(1043, 295);
            this.dgvhocphi.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(474, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Đăng ký chuyên ngành";
            // 
            // cbkhoachuacn
            // 
            this.cbkhoachuacn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbkhoachuacn.FormattingEnabled = true;
            this.cbkhoachuacn.Location = new System.Drawing.Point(425, 79);
            this.cbkhoachuacn.Name = "cbkhoachuacn";
            this.cbkhoachuacn.Size = new System.Drawing.Size(253, 24);
            this.cbkhoachuacn.TabIndex = 2;
            // 
            // cbnganhcn
            // 
            this.cbnganhcn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbnganhcn.FormattingEnabled = true;
            this.cbnganhcn.Location = new System.Drawing.Point(425, 123);
            this.cbnganhcn.Name = "cbnganhcn";
            this.cbnganhcn.Size = new System.Drawing.Size(253, 24);
            this.cbnganhcn.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(323, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Khoa ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(314, 126);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Chuyên ngành";
            // 
            // clnchon
            // 
            this.clnchon.HeaderText = "Chọn";
            this.clnchon.MinimumWidth = 6;
            this.clnchon.Name = "clnchon";
            this.clnchon.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.clnchon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.clnchon.Width = 125;
            // 
            // Clnmssvchuacn
            // 
            this.Clnmssvchuacn.HeaderText = "MSSV";
            this.Clnmssvchuacn.MinimumWidth = 6;
            this.Clnmssvchuacn.Name = "Clnmssvchuacn";
            this.Clnmssvchuacn.Width = 150;
            // 
            // clnhotenchuacn
            // 
            this.clnhotenchuacn.HeaderText = "Họ tên";
            this.clnhotenchuacn.MinimumWidth = 6;
            this.clnhotenchuacn.Name = "clnhotenchuacn";
            this.clnhotenchuacn.Width = 200;
            // 
            // clnKhoacn
            // 
            this.clnKhoacn.HeaderText = "Khoa";
            this.clnKhoacn.MinimumWidth = 6;
            this.clnKhoacn.Name = "clnKhoacn";
            this.clnKhoacn.Width = 150;
            // 
            // clnGPAchuacn
            // 
            this.clnGPAchuacn.HeaderText = "GPA";
            this.clnGPAchuacn.MinimumWidth = 6;
            this.clnGPAchuacn.Name = "clnGPAchuacn";
            this.clnGPAchuacn.Width = 125;
            // 
            // btndkychuyennganh
            // 
            this.btndkychuyennganh.Location = new System.Drawing.Point(144, 484);
            this.btndkychuyennganh.Name = "btndkychuyennganh";
            this.btndkychuyennganh.Size = new System.Drawing.Size(75, 23);
            this.btndkychuyennganh.TabIndex = 6;
            this.btndkychuyennganh.Text = "Đăng ký";
            this.btndkychuyennganh.UseVisualStyleBackColor = true;
            // 
            // DangKyChuyenNganh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1166, 530);
            this.Controls.Add(this.btndkychuyennganh);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbnganhcn);
            this.Controls.Add(this.cbkhoachuacn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvhocphi);
            this.Name = "DangKyChuyenNganh";
            this.Text = "DangKyChuyenNganh";
            ((System.ComponentModel.ISupportInitialize)(this.dgvhocphi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvhocphi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbkhoachuacn;
        private System.Windows.Forms.ComboBox cbnganhcn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewCheckBoxColumn clnchon;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clnmssvchuacn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnhotenchuacn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnKhoacn;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnGPAchuacn;
        private System.Windows.Forms.Button btndkychuyennganh;
    }
}