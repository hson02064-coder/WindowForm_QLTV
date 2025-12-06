using QLyThuVien.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyThuVien
{
    public partial class BooksForm : Form
    {
        private int selectedMaSach = -1;

        public BooksForm()
        {
            InitializeComponent();
            LoadBooks();
        }

        // =============================
        // 1) LOAD DỮ LIỆU
        // =============================
        private void LoadBooks()
        {
            dataGridView1.DataSource = DatabaseHelper.ExecuteQuery("SELECT * FROM Sach");
        }

        // =============================
        // 2) CLICK CHỌN DÒNG → FILL TEXTBOX
        // =============================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedMaSach = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["MaSach"].Value);
                txtTenSach.Text = dataGridView1.Rows[e.RowIndex].Cells["TenSach"].Value.ToString();
                txtTacGia.Text = dataGridView1.Rows[e.RowIndex].Cells["TacGia"].Value.ToString();
                txtTheLoai.Text = dataGridView1.Rows[e.RowIndex].Cells["TheLoai"].Value.ToString();
                txtNamXB.Text = dataGridView1.Rows[e.RowIndex].Cells["NamXB"].Value.ToString();
                txtSoLuong.Text = dataGridView1.Rows[e.RowIndex].Cells["SoLuong"].Value.ToString();
            }
        }

        // =============================
        // 3) THÊM SÁCH
        // =============================
        private void btnThem_Click(object sender, EventArgs e)
        {
            string query = @"INSERT INTO Sach (TenSach, TacGia, TheLoai, NamXB, SoLuong)
                             VALUES (@TenSach, @TacGia, @TheLoai, @NamXB, @SoLuong)";

            SqlParameter[] param =
            {
                new SqlParameter("@TenSach", txtTenSach.Text),
                new SqlParameter("@TacGia", txtTacGia.Text),
                new SqlParameter("@TheLoai", txtTheLoai.Text),
                new SqlParameter("@NamXB", int.Parse(txtNamXB.Text)),
                new SqlParameter("@SoLuong", int.Parse(txtSoLuong.Text)),
            };

            DatabaseHelper.ExecuteNonQuery(query, param);
            MessageBox.Show("Đã thêm sách!");
            LoadBooks();
            ClearBookForm();
        }

        // =============================
        // 4) SỬA SÁCH
        // =============================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedMaSach == -1)
            {
                MessageBox.Show("Hãy chọn 1 dòng để sửa!");
                return;
            }

            string query = @"UPDATE Sach
                             SET TenSach=@TenSach, TacGia=@TacGia, TheLoai=@TheLoai,
                                 NamXB=@NamXB, SoLuong=@SoLuong
                             WHERE MaSach=@MaSach";

            SqlParameter[] param =
            {
                new SqlParameter("@TenSach", txtTenSach.Text),
                new SqlParameter("@TacGia", txtTacGia.Text),
                new SqlParameter("@TheLoai", txtTheLoai.Text),
                new SqlParameter("@NamXB", int.Parse(txtNamXB.Text)),
                new SqlParameter("@SoLuong", int.Parse(txtSoLuong.Text)),
                new SqlParameter("@MaSach", selectedMaSach)
            };

            DatabaseHelper.ExecuteNonQuery(query, param);
            MessageBox.Show("Đã sửa thông tin sách!");
            LoadBooks();
            ClearBookForm();

        }

        // =============================
        // 5) XÓA SÁCH
        // =============================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!");
                return;
            }

            int maSach = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["MaSach"].Value);

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa sách này?\nLưu ý: Tất cả lịch sử mượn-trả liên quan sẽ bị xóa!",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // 1) Xóa lịch sử mượn trả trước
                    string deleteMuonTra = "DELETE FROM MuonTra WHERE MaSach = @MaSach";
                    using (SqlCommand cmd1 = new SqlCommand(deleteMuonTra, conn))
                    {
                        cmd1.Parameters.AddWithValue("@MaSach", maSach);
                        cmd1.ExecuteNonQuery();
                    }

                    // 2) Xóa sách
                    string deleteSach = "DELETE FROM Sach WHERE MaSach = @MaSach";
                    using (SqlCommand cmd2 = new SqlCommand(deleteSach, conn))
                    {
                        cmd2.Parameters.AddWithValue("@MaSach", maSach);
                        cmd2.ExecuteNonQuery();
                    }

                    MessageBox.Show("Xóa sách thành công!", "Thông báo");
                    LoadBooks();
                    ClearBookForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string ten = txtTenSach?.Text?.Trim();
            string tacGia = txtTacGia?.Text?.Trim();

            // If both empty, show full list
            if (string.IsNullOrWhiteSpace(ten) && string.IsNullOrWhiteSpace(tacGia))
            {
                LoadBooks();
                return;
            }

            var parameters = new List<SqlParameter>();
            string query = "SELECT * FROM Sach WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(ten))
            {
                query += " AND TenSach LIKE @TenSach";
                parameters.Add(new SqlParameter("@TenSach", System.Data.SqlDbType.NVarChar, 400) { Value = "%" + ten + "%" });
            }

            if (!string.IsNullOrWhiteSpace(tacGia))
            {
                query += " AND TacGia LIKE @TacGia";
                parameters.Add(new SqlParameter("@TacGia", System.Data.SqlDbType.NVarChar, 400) { Value = "%" + tacGia + "%" });
            }

            query += " ORDER BY MaSach";

            dataGridView1.DataSource = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());

            // Clear inputs after search per request
            txtTenSach.Text = string.Empty;
            txtTacGia.Text = string.Empty;
            txtTenSach.Focus();
        }
        // =============================
        // Helper: clear inputs and reset selection
        // =============================
        private void ClearBookForm()
        {
            selectedMaSach = -1;
            txtTenSach.Text = string.Empty;
            txtTacGia.Text = string.Empty;
            txtTheLoai.Text = string.Empty;
            txtNamXB.Text = string.Empty;
            txtSoLuong.Text = string.Empty;

            txtTenSach.Focus();
        }
    }
}
