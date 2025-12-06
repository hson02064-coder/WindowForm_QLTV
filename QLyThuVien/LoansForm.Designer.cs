using System.Windows.Forms;

namespace QLyThuVien
{
    partial class LoansForm
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dataGridView1;
        private ComboBox cboSach;
        private ComboBox cboBanDoc;
        private DateTimePicker dtMuon;
        private DateTimePicker dtTra;
        private TextBox txtTinhTrang;
        private TextBox txtMaMT;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;

        private Label lblMaMT;
        private Label lblBanDoc;
        private Label lblSach;
        private Label lblNgayMuon;
        private Label lblNgayTra;
        private Label lblTinhTrang;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cboSach = new System.Windows.Forms.ComboBox();
            this.cboBanDoc = new System.Windows.Forms.ComboBox();
            this.dtMuon = new System.Windows.Forms.DateTimePicker();
            this.dtTra = new System.Windows.Forms.DateTimePicker();
            this.txtTinhTrang = new System.Windows.Forms.TextBox();
            this.txtMaMT = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.lblMaMT = new System.Windows.Forms.Label();
            this.lblBanDoc = new System.Windows.Forms.Label();
            this.lblSach = new System.Windows.Forms.Label();
            this.lblNgayMuon = new System.Windows.Forms.Label();
            this.lblNgayTra = new System.Windows.Forms.Label();
            this.lblTinhTrang = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeight = 29;
            this.dataGridView1.Location = new System.Drawing.Point(20, 180);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(760, 300);
            this.dataGridView1.TabIndex = 0;
            // 
            // cboSach
            // 
            this.cboSach.Location = new System.Drawing.Point(150, 90);
            this.cboSach.Name = "cboSach";
            this.cboSach.Size = new System.Drawing.Size(200, 21);
            this.cboSach.TabIndex = 1;
            // 
            // cboBanDoc
            // 
            this.cboBanDoc.Location = new System.Drawing.Point(150, 55);
            this.cboBanDoc.Name = "cboBanDoc";
            this.cboBanDoc.Size = new System.Drawing.Size(200, 21);
            this.cboBanDoc.TabIndex = 2;
            // 
            // dtMuon
            // 
            this.dtMuon.Location = new System.Drawing.Point(150, 125);
            this.dtMuon.Name = "dtMuon";
            this.dtMuon.Size = new System.Drawing.Size(200, 20);
            this.dtMuon.TabIndex = 3;
            // 
            // dtTra
            // 
            this.dtTra.Location = new System.Drawing.Point(150, 160);
            this.dtTra.Name = "dtTra";
            this.dtTra.Size = new System.Drawing.Size(200, 20);
            this.dtTra.TabIndex = 4;
            // 
            // txtTinhTrang
            // 
            this.txtTinhTrang.Location = new System.Drawing.Point(500, 20);
            this.txtTinhTrang.Name = "txtTinhTrang";
            this.txtTinhTrang.Size = new System.Drawing.Size(250, 20);
            this.txtTinhTrang.TabIndex = 5;
            // 
            // txtMaMT
            // 
            this.txtMaMT.Location = new System.Drawing.Point(150, 20);
            this.txtMaMT.Name = "txtMaMT";
            this.txtMaMT.Size = new System.Drawing.Size(200, 20);
            this.txtMaMT.TabIndex = 6;
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(400, 60);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 7;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click_1);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(400, 100);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 8;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click_1);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(400, 140);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 9;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click_1);
            // 
            // lblMaMT
            // 
            this.lblMaMT.Location = new System.Drawing.Point(20, 20);
            this.lblMaMT.Name = "lblMaMT";
            this.lblMaMT.Size = new System.Drawing.Size(100, 23);
            this.lblMaMT.TabIndex = 10;
            this.lblMaMT.Text = "Mã mượn trả:";
            // 
            // lblBanDoc
            // 
            this.lblBanDoc.Location = new System.Drawing.Point(20, 55);
            this.lblBanDoc.Name = "lblBanDoc";
            this.lblBanDoc.Size = new System.Drawing.Size(100, 23);
            this.lblBanDoc.TabIndex = 11;
            this.lblBanDoc.Text = "Bạn đọc:";
            // 
            // lblSach
            // 
            this.lblSach.Location = new System.Drawing.Point(20, 90);
            this.lblSach.Name = "lblSach";
            this.lblSach.Size = new System.Drawing.Size(100, 23);
            this.lblSach.TabIndex = 12;
            this.lblSach.Text = "Sách:";
            // 
            // lblNgayMuon
            // 
            this.lblNgayMuon.Location = new System.Drawing.Point(20, 125);
            this.lblNgayMuon.Name = "lblNgayMuon";
            this.lblNgayMuon.Size = new System.Drawing.Size(100, 23);
            this.lblNgayMuon.TabIndex = 13;
            this.lblNgayMuon.Text = "Ngày mượn:";
            // 
            // lblNgayTra
            // 
            this.lblNgayTra.Location = new System.Drawing.Point(20, 160);
            this.lblNgayTra.Name = "lblNgayTra";
            this.lblNgayTra.Size = new System.Drawing.Size(100, 23);
            this.lblNgayTra.TabIndex = 14;
            this.lblNgayTra.Text = "Ngày trả:";
            // 
            // lblTinhTrang
            // 
            this.lblTinhTrang.Location = new System.Drawing.Point(400, 20);
            this.lblTinhTrang.Name = "lblTinhTrang";
            this.lblTinhTrang.Size = new System.Drawing.Size(100, 23);
            this.lblTinhTrang.TabIndex = 15;
            this.lblTinhTrang.Text = "Tình trạng:";
            // 
            // LoansForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cboSach);
            this.Controls.Add(this.cboBanDoc);
            this.Controls.Add(this.dtMuon);
            this.Controls.Add(this.dtTra);
            this.Controls.Add(this.txtTinhTrang);
            this.Controls.Add(this.txtMaMT);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.lblMaMT);
            this.Controls.Add(this.lblBanDoc);
            this.Controls.Add(this.lblSach);
            this.Controls.Add(this.lblNgayMuon);
            this.Controls.Add(this.lblNgayTra);
            this.Controls.Add(this.lblTinhTrang);
            this.Name = "LoansForm";
            this.Text = "Quản lý Mượn/Trả";
            this.Load += new System.EventHandler(this.LoansForm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
