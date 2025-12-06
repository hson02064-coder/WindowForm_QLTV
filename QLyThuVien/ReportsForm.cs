using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyThuVien
{
    public partial class ReportsForm : Form
    {
        private string connectionString =
            @"Data Source=DESKTOP-8IB3OJP\SQLEXPRESS;Initial Catalog=QLyThuVien;Integrated Security=True";

        public ReportsForm()
        {
            InitializeComponent();
            btnXem.Click += BtnXem_Click;
        }

        private void BtnXem_Click(object sender, EventArgs e)
        {
            if (cboLoaiBaoCao.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn loại báo cáo!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            switch (cboLoaiBaoCao.SelectedIndex)
            {
                case 0:
                    LoadSachDangMuon();
                    break;
                case 1:
                    LoadSachPhoBien();
                    break;
                case 2:
                    LoadBanDocQuaHan();
                    break;
            }
        }

        // ======================================================
        // 1) Báo cáo sách đang mượn
        // ======================================================
        private void LoadSachDangMuon()
        {
            string query = @"
                SELECT m.MaMT, b.TenBD, s.TenSach, m.NgayMuon, m.NgayTra, m.TinhTrang
                FROM MuonTra m
                JOIN BanDoc b ON m.MaBD = b.MaBD
                JOIN Sach s ON m.MaSach = s.MaSach
                WHERE m.TinhTrang = N'Đang mượn'";

            LoadReport(query);
        }

        // ======================================================
        // 2) Báo cáo sách phổ biến (mượn nhiều nhất)
        // ======================================================
        private void LoadSachPhoBien()
        {
            string query = @"
                SELECT s.MaSach, s.TenSach, COUNT(m.MaMT) AS SoLanMuon
                FROM Sach s
                LEFT JOIN MuonTra m ON s.MaSach = m.MaSach
                GROUP BY s.MaSach, s.TenSach
                ORDER BY SoLanMuon DESC";

            LoadReport(query);
        }

        // ======================================================
        // 3) Báo cáo bạn đọc mượn quá hạn
        // (Ngày trả NULL và ngày mượn quá 30 ngày)
        // ======================================================
        private void LoadBanDocQuaHan()
        {
            string query = @"
               SELECT m.MaMT, b.TenBD, b.SDT, s.TenSach, m.NgayMuon, m.NgayTra,
                       DATEDIFF(DAY, m.NgayMuon, m.NgayTra) AS SoNgayTre
                FROM MuonTra m
                JOIN BanDoc b ON m.MaBD = b.MaBD
                JOIN Sach s ON m.MaSach = s.MaSach
                WHERE m.NgayTra IS NOT NULL AND m.TinhTrang = N'Đang mượn'
                  AND DATEDIFF(DAY, m.NgayMuon, m.NgayTra) > 30";

            LoadReport(query);
        }

        // ❇ HÀM DÙNG CHUNG ĐỂ LOAD BÁO CÁO
        private void LoadReport(string query)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvReports.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXem_Click_1(object sender, EventArgs e)
        {

        }
    }
}
