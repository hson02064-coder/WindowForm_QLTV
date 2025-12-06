using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyThuVien
{
    public partial class LoansForm : Form
    {
        // CHỈNH CONNECTION STRING CHO ĐÚNG SQL CỦA BẠN
        private string connStr =
            @"Data Source=DESKTOP-8IB3OJP\SQLEXPRESS;Initial Catalog=QLyThuVien;Integrated Security=True";

        public LoansForm()
        {
            InitializeComponent();
            this.Load += LoansForm_Load;
        }

        private SqlConnection GetConn()
        {
            return new SqlConnection(connStr);
        }

        // ============================================
        // 1) FORM LOAD
        // ============================================
        private void LoansForm_Load(object sender, EventArgs e)
        {
            LoadBanDoc();
            LoadSach();
            LoadMuonTra();

            dataGridView1.CellClick += dataGridView1_CellClick;

            // Show next MaMT estimate before user adds
            GetNextMaMT();

        }

        // ============================================
        // Helper: get next MaMT (estimate) and show in txtMaMT
        // ============================================
        private void GetNextMaMT()
        {
            try
            {
                using (SqlConnection conn = GetConn())
                {
                    conn.Open();

                    // Preferred: use IDENTITY info. If table is identity-managed this returns next identity.
                    string sql = @"
SELECT 
    CASE 
        WHEN IDENT_CURRENT('dbo.MuonTra') IS NULL THEN 1
        ELSE CONVERT(INT, IDENT_CURRENT('dbo.MuonTra')) + CONVERT(INT, IDENT_INCR('dbo.MuonTra'))
    END AS NextId";

                    object result = new SqlCommand(sql, conn).ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int nextId))
                    {
                        txtMaMT.Text = nextId.ToString();
                        return;
                    }

                    // Fallback: compute from MAX(MaMT) + 1
                    object maxObj = new SqlCommand("SELECT ISNULL(MAX(MaMT), 0) + 1 FROM MuonTra", conn).ExecuteScalar();
                    if (maxObj != null && int.TryParse(maxObj.ToString(), out int fallback))
                    {
                        txtMaMT.Text = fallback.ToString();
                    }
                }
            }
            catch
            {
                // On error, leave txtMaMT unchanged (avoid throwing from UI)
            }
        }


        // ============================================
        // 2) LOAD BẢNG BẠN ĐỌC
        // ============================================
        private void LoadBanDoc()
        {
            using (SqlConnection conn = GetConn())
            {
                conn.Open();
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT MaBD, TenBD FROM BanDoc", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboBanDoc.DataSource = dt;
                cboBanDoc.DisplayMember = "TenBD";
                cboBanDoc.ValueMember = "MaBD";
            }
        }

        // ============================================
        // 3) LOAD BẢNG SÁCH
        // ============================================
        private void LoadSach()
        {
            using (SqlConnection conn = GetConn())
            {
                conn.Open();
                SqlDataAdapter da =
                    new SqlDataAdapter("SELECT MaSach, TenSach FROM Sach", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboSach.DataSource = dt;
                cboSach.DisplayMember = "TenSach";
                cboSach.ValueMember = "MaSach";
            }
        }

        // ============================================
        // 4) LOAD BẢNG MƯỢN TRẢ ( kèm tính phạt)
        // ============================================
        private void LoadMuonTra()
        {
            using (SqlConnection conn = GetConn())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT MaMT, MaBD, MaSach, NgayMuon, NgayTra, TinhTrang, SoNgayTre, TienPhat  FROM MuonTra",
                    conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                // Add computed column Phat (int - VND) for display
                if (!dt.Columns.Contains("Phat"))
                    dt.Columns.Add("Phat", typeof(int));

                // Tính toán và hiển thị SoNgayTre và TienPhat từ database hoặc tính toán lại nếu NULL
                foreach (DataRow row in dt.Rows)
                {
                    DateTime ngayMuon = row["NgayMuon"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["NgayMuon"]);
                    DateTime? ngayTra = row["NgayTra"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["NgayTra"]);

                    // Sử dụng giá trị từ database nếu có, nếu không thì tính toán lại
                    int soNgayTre = 0;
                    if (row["SoNgayTre"] != DBNull.Value && row["SoNgayTre"] != null)
                    {
                        soNgayTre = Convert.ToInt32(row["SoNgayTre"]);
                    }
                    else
                    {
                        // Tính toán lại nếu giá trị NULL
                        if (ngayTra.HasValue)
                        {
                            soNgayTre = (int)(ngayTra.Value.Date - ngayMuon.Date).TotalDays;
                        }
                        else
                        {
                            // If not returned yet, compute against today
                            soNgayTre = (int)(DateTime.Now.Date - ngayMuon.Date).TotalDays;
                        }
                        if (soNgayTre < 0) soNgayTre = 0;
                    }

                    // Sử dụng giá trị TienPhat từ database nếu có, nếu không thì tính toán lại
                    decimal tienPhat = 0;
                    if (row["TienPhat"] != DBNull.Value && row["TienPhat"] != null)
                    {
                        tienPhat = Convert.ToDecimal(row["TienPhat"]);
                    }
                    else
                    {
                        // Tính toán lại nếu giá trị NULL
                        tienPhat = ComputePenaltyByDays(soNgayTre);
                    }

                    // Hiển thị trong cột Phat (int) cho DataGridView
                    row["Phat"] = (int)tienPhat;
                }

                dataGridView1.DataSource = dt;

                // Đặt tên cột
                if (dataGridView1.Columns.Contains("MaMT")) dataGridView1.Columns["MaMT"].HeaderText = "Mã Mượn Trả";
                if (dataGridView1.Columns.Contains("MaBD")) dataGridView1.Columns["MaBD"].HeaderText = "Mã Bạn Đọc";
                if (dataGridView1.Columns.Contains("MaSach")) dataGridView1.Columns["MaSach"].HeaderText = "Mã Sách";
                if (dataGridView1.Columns.Contains("NgayMuon")) dataGridView1.Columns["NgayMuon"].HeaderText = "Ngày Mượn";
                if (dataGridView1.Columns.Contains("NgayTra")) dataGridView1.Columns["NgayTra"].HeaderText = "Ngày Trả";
                if (dataGridView1.Columns.Contains("TinhTrang")) dataGridView1.Columns["TinhTrang"].HeaderText = "Tình Trạng";
                if (dataGridView1.Columns.Contains("SoNgayTre"))
                {
                    dataGridView1.Columns["SoNgayTre"].HeaderText = "Số ngày";
                    dataGridView1.Columns["SoNgayTre"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dataGridView1.Columns.Contains("Phat"))
                {
                    dataGridView1.Columns["Phat"].HeaderText = "Phạt (VND)";
                    dataGridView1.Columns["Phat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dataGridView1.Columns["Phat"].DefaultCellStyle.Format = "N0";
                }
            }

            // After loading grid, update the next ID shown
            GetNextMaMT();
        }

        // Helper: compute penalty amount by days overdue
        private decimal ComputePenaltyByDays(int days)
        {
            if (days >= 1 && days <= 15) return 30000;
            if (days >= 15 && days <= 30) return 50000;
            if (days >= 30) return 100000;
            // beyond defined ranges => 0 (change here if you want other rules)
            return 0;
        }



        // ============================================
        // 5) CLICK BẢNG → ĐỔ DỮ LIỆU RA FORM ( kèm hiển thị phạt nếu có)
        // ============================================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            txtMaMT.Text = row.Cells["MaMT"].Value.ToString();
            cboBanDoc.SelectedValue = row.Cells["MaBD"].Value.ToString();
            cboSach.SelectedValue = row.Cells["MaSach"].Value.ToString();

            dtMuon.Value = Convert.ToDateTime(row.Cells["NgayMuon"].Value);

            if (row.Cells["NgayTra"].Value == DBNull.Value)
                dtTra.Value = DateTime.Now;
            else
                dtTra.Value = Convert.ToDateTime(row.Cells["NgayTra"].Value);

            txtTinhTrang.Text = row.Cells["TinhTrang"].Value.ToString();

            // Show computed days and penalty in UI if columns available
            int days = 0;
            int phat = 0;
            if (row.DataGridView.Columns.Contains("SoNgayTre") && row.Cells["SoNgayTre"].Value != DBNull.Value)
                days = Convert.ToInt32(row.Cells["SoNgayTre"].Value);
            if (row.DataGridView.Columns.Contains("Phat") && row.Cells["Phat"].Value != DBNull.Value)
                phat = Convert.ToInt32(row.Cells["Phat"].Value);

            // If there's a control named txtPhat on the form, set it. Otherwise show a tooltip-like MessageBox (silent fallback).
            var txtPhatCtrls = this.Controls.Find("txtPhat", true);
            if (txtPhatCtrls.Length > 0 && txtPhatCtrls[0] is TextBox txtPhat)
            {
                txtPhat.Text = phat.ToString("N0");
            }
            else
            {
                // optional: don't annoy user every click; here we set a small label if exists
                var lblPhatCtrls = this.Controls.Find("lblPhat", true);
                if (lblPhatCtrls.Length > 0 && lblPhatCtrls[0] is Label lblPhat)
                {
                    lblPhat.Text = phat > 0 ? phat.ToString("N0") + " VND" : "0";
                }
                // else: no UI element to show, do nothing (avoid MessageBox on every click)
            }
        }

        // ============================================
        // 6) THÊM
        // ============================================
        private void btnThem_Click(object sender, EventArgs e)
        {

        }

        // ============================================
        // 7) SỬA
        // ============================================
        private void btnSua_Click(object sender, EventArgs e)
        {

        }

        // ============================================
        // 8) XÓA
        // ============================================
        private void btnXoa_Click(object sender, EventArgs e)
        {

        }

        private void LoansForm_Load_1(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (txtMaMT.Text == "")
            {
                MessageBox.Show("Chưa chọn dòng để xóa!");
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
                                              MessageBoxButtons.YesNo);
            if (dr == DialogResult.No) return;

            using (SqlConnection conn = GetConn())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM MuonTra WHERE MaMT=@MaMT", conn);

                cmd.Parameters.AddWithValue("@MaMT", txtMaMT.Text);
                cmd.ExecuteNonQuery();
            }

            LoadMuonTra();
            MessageBox.Show("Xóa thành công!");
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (txtMaMT.Text == "")
            {
                MessageBox.Show("Chưa chọn dòng để sửa!");
                return;
            }

            // Tính toán SoNgayTre và TienPhat
            DateTime ngayMuon = dtMuon.Value;
            DateTime? ngayTra = null;
            if (dtTra.Enabled && dtTra.Value != DateTime.MinValue)
            {
                ngayTra = dtTra.Value;
            }

            int soNgayTre = 0;
            if (ngayTra.HasValue)
            {
                soNgayTre = (int)(ngayTra.Value.Date - ngayMuon.Date).TotalDays;
            }
            else
            {
                soNgayTre = (int)(DateTime.Now.Date - ngayMuon.Date).TotalDays;
            }
            if (soNgayTre < 0) soNgayTre = 0;

            decimal tienPhat = ComputePenaltyByDays(soNgayTre);

            using (SqlConnection conn = GetConn())
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"UPDATE MuonTra SET 
                        MaBD=@MaBD,
                        MaSach=@MaSach,
                        NgayMuon=@NgayMuon,
                        NgayTra=@NgayTra,
                        TinhTrang=@TinhTrang,
                        SoNgayTre=@SoNgayTre,
                        TienPhat=@TienPhat
                      WHERE MaMT=@MaMT",
                    conn);

                cmd.Parameters.AddWithValue("@MaMT", txtMaMT.Text);
                cmd.Parameters.AddWithValue("@MaBD", cboBanDoc.SelectedValue);
                cmd.Parameters.AddWithValue("@MaSach", cboSach.SelectedValue);
                cmd.Parameters.AddWithValue("@NgayMuon", dtMuon.Value);
                
                if (dtTra.Enabled == false || dtTra.Value == DateTime.MinValue)
                    cmd.Parameters.AddWithValue("@NgayTra", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@NgayTra", dtTra.Value);
                
                cmd.Parameters.AddWithValue("@TinhTrang", txtTinhTrang.Text);
                cmd.Parameters.AddWithValue("@SoNgayTre", soNgayTre);
                cmd.Parameters.AddWithValue("@TienPhat", tienPhat);

                cmd.ExecuteNonQuery();
            }

            LoadMuonTra();
            MessageBox.Show("Sửa thành công!");
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Tính toán SoNgayTre và TienPhat
                DateTime ngayMuon = dtMuon.Value;
                DateTime? ngayTra = null;
                if (dtTra.Enabled && dtTra.Value != DateTime.MinValue)
                {
                    ngayTra = dtTra.Value;
                }

                int soNgayTre = 0;
                if (ngayTra.HasValue)
                {
                    soNgayTre = (int)(ngayTra.Value.Date - ngayMuon.Date).TotalDays;
                }
                else
                {
                    soNgayTre = (int)(DateTime.Now.Date - ngayMuon.Date).TotalDays;
                }
                if (soNgayTre < 0) soNgayTre = 0;

                decimal tienPhat = ComputePenaltyByDays(soNgayTre);

                using (SqlConnection conn = GetConn())
                {
                    conn.Open();

                    string sql = @"
INSERT INTO MuonTra (MaBD, MaSach, NgayMuon, NgayTra, TinhTrang, SoNgayTre, TienPhat)
VALUES (@MaBD, @MaSach, @NgayMuon, @NgayTra, @TinhTrang, @SoNgayTre, @TienPhat);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@MaBD", System.Data.SqlDbType.Int).Value = Convert.ToInt32(cboBanDoc.SelectedValue);
                        cmd.Parameters.Add("@MaSach", System.Data.SqlDbType.Int).Value = Convert.ToInt32(cboSach.SelectedValue);
                        cmd.Parameters.Add("@NgayMuon", System.Data.SqlDbType.DateTime).Value = dtMuon.Value;

                        // If dtTra is optional/nullable, send DBNull when not set
                        if (dtTra.Enabled == false || dtTra.Value == DateTime.MinValue)
                            cmd.Parameters.Add("@NgayTra", System.Data.SqlDbType.DateTime).Value = DBNull.Value;
                        else
                            cmd.Parameters.Add("@NgayTra", System.Data.SqlDbType.DateTime).Value = dtTra.Value;

                        cmd.Parameters.Add("@TinhTrang", System.Data.SqlDbType.NVarChar, 300).Value = txtTinhTrang.Text ?? string.Empty;
                        cmd.Parameters.Add("@SoNgayTre", System.Data.SqlDbType.Int).Value = soNgayTre;
                        cmd.Parameters.Add("@TienPhat", System.Data.SqlDbType.Decimal).Value = tienPhat;
                        cmd.Parameters["@TienPhat"].Precision = 18;
                        cmd.Parameters["@TienPhat"].Scale = 2;

                        object result = cmd.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int newMaMT))
                        {
                            txtMaMT.Text = newMaMT.ToString();
                        }
                    }
                }

                LoadMuonTra();
                MessageBox.Show("Thêm mượn trả thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}