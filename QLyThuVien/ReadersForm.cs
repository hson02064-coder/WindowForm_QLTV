using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyThuVien
{
    public partial class ReadersForm : Form
    {
        string connStr = @"Server=DESKTOP-8IB3OJP\SQLEXPRESS;Database=QLyThuVien;Integrated Security=True";

        public ReadersForm()
        {
            InitializeComponent();
            LoadReaders();
            SetupEvents();
        }

        private void SetupEvents()
        {
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            dgvReaders.CellClick += DgvReaders_CellClick;
        }

        // ===================== LOAD DỮ LIỆU =====================
        private void LoadReaders()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    // Count only current loans (TinhTrang = N'Đang mượn')
                    string query = @"
                        SELECT b.MaBD, b.TenBD, b.DiaChi, b.SDT,
                               COUNT(m.MaMT) AS SoSachDangMuon
                        FROM BanDoc b
                        LEFT JOIN MuonTra m
                          ON b.MaBD = m.MaBD
                          AND m.TinhTrang = N'Đang mượn'
                        GROUP BY b.MaBD, b.TenBD, b.DiaChi, b.SDT
                        ORDER BY b.MaBD";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvReaders.DataSource = dt;
                    // Optional: set friendly column headers
                    if (dgvReaders.Columns.Contains("MaBD"))
                        dgvReaders.Columns["MaBD"].HeaderText = "Mã Bạn Đọc";
                    if (dgvReaders.Columns.Contains("TenBD"))
                        dgvReaders.Columns["TenBD"].HeaderText = "Tên Bạn Đọc";
                    if (dgvReaders.Columns.Contains("DiaChi"))
                        dgvReaders.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                    if (dgvReaders.Columns.Contains("SDT"))
                        dgvReaders.Columns["SDT"].HeaderText = "SĐT";
                    if (dgvReaders.Columns.Contains("SoSachDangMuon"))
                    {
                        dgvReaders.Columns["SoSachDangMuon"].HeaderText = "Số sách đang mượn";
                        dgvReaders.Columns["SoSachDangMuon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // ===================== CLICK CHỌN DÒNG =====================
        private void DgvReaders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtTen.Text = dgvReaders.Rows[e.RowIndex].Cells["TenBD"].Value?.ToString();
                txtDiaChi.Text = dgvReaders.Rows[e.RowIndex].Cells["DiaChi"].Value?.ToString();
                txtSDT.Text = dgvReaders.Rows[e.RowIndex].Cells["SDT"].Value?.ToString();
            }
        }

        // ===================== THÊM =====================
        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "INSERT INTO BanDoc (TenBD, DiaChi, SDT) VALUES (@Ten, @DiaChi, @SDT)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Ten", txtTen.Text);
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm thành công!");
                LoadReaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // ===================== SỬA =====================
        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (dgvReaders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Hãy chọn người cần sửa.");
                return;
            }

            int id = Convert.ToInt32(dgvReaders.SelectedRows[0].Cells["MaBD"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "UPDATE BanDoc SET TenBD=@Ten, DiaChi=@DiaChi, SDT=@SDT WHERE MaBD=@ID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Ten", txtTen.Text);
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                    cmd.Parameters.AddWithValue("@ID", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sửa thành công!");
                LoadReaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // ===================== XÓA =====================
        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvReaders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Hãy chọn người cần xóa.");
                return;
            }

            int id = Convert.ToInt32(dgvReaders.SelectedRows[0].Cells["MaBD"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = "DELETE FROM BanDoc WHERE MaBD=@ID";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ID", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa thành công!");
                LoadReaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void ReadersForm_Load(object sender, EventArgs e)
        {

        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            
        }
    }
}
