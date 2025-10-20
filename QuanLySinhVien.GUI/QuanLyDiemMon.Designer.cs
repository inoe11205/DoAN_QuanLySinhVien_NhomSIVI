namespace QuanLySinhVien.GUI
{
    partial class QuanLyDiemMon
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dgvmon = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.cbmonkhoa = new System.Windows.Forms.ComboBox();
            this.cbmon = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnluudiem = new System.Windows.Forms.Button();
            this.clnmssvmon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnhotenmon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clnmonhoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.clndtbmon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmon)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(653, 335);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(8, 8);
            this.dataGridView1.TabIndex = 0;
            // 
            // dgvmon
            // 
            this.dgvmon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvmon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.clnmssvmon,
            this.clnhotenmon,
            this.clnmonhoc,
            this.clndtbmon});
            this.dgvmon.Location = new System.Drawing.Point(30, 185);
            this.dgvmon.Name = "dgvmon";
            this.dgvmon.RowHeadersWidth = 51;
            this.dgvmon.RowTemplate.Height = 24;
            this.dgvmon.Size = new System.Drawing.Size(1258, 324);
            this.dgvmon.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(535, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Quản lý điểm";
            // 
            // cbmonkhoa
            // 
            this.cbmonkhoa.FormattingEnabled = true;
            this.cbmonkhoa.Location = new System.Drawing.Point(538, 81);
            this.cbmonkhoa.Name = "cbmonkhoa";
            this.cbmonkhoa.Size = new System.Drawing.Size(266, 24);
            this.cbmonkhoa.TabIndex = 3;
            // 
            // cbmon
            // 
            this.cbmon.FormattingEnabled = true;
            this.cbmon.Location = new System.Drawing.Point(538, 141);
            this.cbmon.Name = "cbmon";
            this.cbmon.Size = new System.Drawing.Size(266, 24);
            this.cbmon.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(395, 81);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Khoa";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(395, 144);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Môn";
            // 
            // btnluudiem
            // 
            this.btnluudiem.Location = new System.Drawing.Point(103, 515);
            this.btnluudiem.Name = "btnluudiem";
            this.btnluudiem.Size = new System.Drawing.Size(75, 23);
            this.btnluudiem.TabIndex = 7;
            this.btnluudiem.Text = "Lưu điểm";
            this.btnluudiem.UseVisualStyleBackColor = true;
            // 
            // clnmssvmon
            // 
            this.clnmssvmon.HeaderText = "MSSV";
            this.clnmssvmon.MinimumWidth = 6;
            this.clnmssvmon.Name = "clnmssvmon";
            this.clnmssvmon.Width = 175;
            // 
            // clnhotenmon
            // 
            this.clnhotenmon.HeaderText = "Họ tên";
            this.clnhotenmon.MinimumWidth = 6;
            this.clnhotenmon.Name = "clnhotenmon";
            this.clnhotenmon.Width = 200;
            // 
            // clnmonhoc
            // 
            this.clnmonhoc.HeaderText = "Môn học";
            this.clnmonhoc.MinimumWidth = 6;
            this.clnmonhoc.Name = "clnmonhoc";
            this.clnmonhoc.Width = 200;
            // 
            // clndtbmon
            // 
            this.clndtbmon.HeaderText = "Trung bình môn";
            this.clndtbmon.MinimumWidth = 6;
            this.clndtbmon.Name = "clndtbmon";
            this.clndtbmon.Width = 175;
            // 
            // QuanLyDiemMon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1318, 562);
            this.Controls.Add(this.btnluudiem);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbmon);
            this.Controls.Add(this.cbmonkhoa);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvmon);
            this.Controls.Add(this.dataGridView1);
            this.Name = "QuanLyDiemMon";
            this.Text = "QuanLyDiemMon";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvmon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dgvmon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbmonkhoa;
        private System.Windows.Forms.ComboBox cbmon;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnmssvmon;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnhotenmon;
        private System.Windows.Forms.DataGridViewTextBoxColumn clnmonhoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn clndtbmon;
        private System.Windows.Forms.Button btnluudiem;
    }
}