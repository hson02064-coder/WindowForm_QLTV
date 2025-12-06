namespace QLyThuVien
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvReports;
        private System.Windows.Forms.ComboBox cboLoaiBaoCao;
        private System.Windows.Forms.Button btnXem;

        private System.Windows.Forms.Label lblLoaiBaoCao;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvReports = new System.Windows.Forms.DataGridView();
            this.cboLoaiBaoCao = new System.Windows.Forms.ComboBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.lblLoaiBaoCao = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvReports
            // 
            this.dgvReports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReports.ColumnHeadersHeight = 29;
            this.dgvReports.Location = new System.Drawing.Point(20, 100);
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.RowHeadersWidth = 51;
            this.dgvReports.Size = new System.Drawing.Size(760, 350);
            this.dgvReports.TabIndex = 0;
            // 
            // cboLoaiBaoCao
            // 
            this.cboLoaiBaoCao.Items.AddRange(new object[] {
            "Sách đang mượn",
            "Sách phổ biến",
            "Bạn đọc quá hạn"});
            this.cboLoaiBaoCao.Location = new System.Drawing.Point(160, 20);
            this.cboLoaiBaoCao.Name = "cboLoaiBaoCao";
            this.cboLoaiBaoCao.Size = new System.Drawing.Size(250, 21);
            this.cboLoaiBaoCao.TabIndex = 1;
            // 
            // btnXem
            // 
            this.btnXem.Location = new System.Drawing.Point(430, 20);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(108, 23);
            this.btnXem.TabIndex = 2;
            this.btnXem.Text = "Xem báo cáo";
            this.btnXem.Click += new System.EventHandler(this.btnXem_Click_1);
            // 
            // lblLoaiBaoCao
            // 
            this.lblLoaiBaoCao.Location = new System.Drawing.Point(20, 20);
            this.lblLoaiBaoCao.Name = "lblLoaiBaoCao";
            this.lblLoaiBaoCao.Size = new System.Drawing.Size(100, 23);
            this.lblLoaiBaoCao.TabIndex = 3;
            this.lblLoaiBaoCao.Text = "Chọn loại báo cáo:";
            // 
            // ReportsForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.dgvReports);
            this.Controls.Add(this.cboLoaiBaoCao);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.lblLoaiBaoCao);
            this.Name = "ReportsForm";
            this.Text = "Báo cáo Thống kê";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
