using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyThuVien.Helper
{
    public class DatabaseHelper
    {
        private static string connectionString = @"Data Source=DESKTOP-8IB3OJP\SQLEXPRESS;Initial Catalog = QLyThuVien; Integrated Security = True";

        public static void EnsureDatabaseAndSchema()
        {
            try
            {
                var builder = new SqlConnectionStringBuilder(connectionString);
                string dbName = builder.InitialCatalog;

                // Connect to master to create database if missing
                var masterBuilder = new SqlConnectionStringBuilder(connectionString) { InitialCatalog = "master" };
                using (var conn = new SqlConnection(masterBuilder.ConnectionString))
                {
                    conn.Open();
                    string createDb = $@"
IF DB_ID(N'{dbName}') IS NULL
BEGIN
    CREATE DATABASE [{dbName}];
END";
                    using (var cmd = new SqlCommand(createDb, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                // Create tables if missing (uses NVARCHAR for Unicode)
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string createTables = @"
IF OBJECT_ID(N'dbo.BanDoc', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.BanDoc
    (
        MaBD INT IDENTITY(1,1) PRIMARY KEY,
        TenBD NVARCHAR(200) NOT NULL,
        DiaChi NVARCHAR(300) NULL,
        SDT NVARCHAR(50) NULL
    );
END

IF OBJECT_ID(N'dbo.Sach', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sach
    (
        MaSach INT IDENTITY(1,1) PRIMARY KEY,
        TenSach NVARCHAR(200) NOT NULL,
        TacGia NVARCHAR(200) NULL,
        TheLoai NVARCHAR(200) NULL,
        NamXB INT NULL,
        SoLuong INT NULL
    );
END

IF OBJECT_ID(N'dbo.MuonTra', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MuonTra
    (
        MaMT INT IDENTITY(1,1) PRIMARY KEY,
        MaBD INT NOT NULL,
        MaSach INT NOT NULL,
        NgayMuon DATETIME NOT NULL,
        NgayTra DATETIME NULL,
        TinhTrang NVARCHAR(300) NULL,
        SoNgayTre INT NULL,
        TienPhat DECIMAL(18,2) NULL,
        CONSTRAINT FK_MuonTra_BanDoc FOREIGN KEY (MaBD) REFERENCES dbo.BanDoc(MaBD),
        CONSTRAINT FK_MuonTra_Sach FOREIGN KEY (MaSach) REFERENCES dbo.Sach(MaSach)
    );
END

-- Thêm cột SoNgayTre nếu chưa tồn tại
IF OBJECT_ID(N'dbo.MuonTra', 'U') IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.MuonTra') AND name = 'SoNgayTre')
    BEGIN
        ALTER TABLE dbo.MuonTra ADD SoNgayTre INT NULL;
    END
END

-- Thêm cột TienPhat nếu chưa tồn tại
IF OBJECT_ID(N'dbo.MuonTra', 'U') IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.MuonTra') AND name = 'TienPhat')
    BEGIN
        ALTER TABLE dbo.MuonTra ADD TienPhat DECIMAL(18,2) NULL;
    END
END";
                    using (var cmd = new SqlCommand(createTables, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tạo cơ sở dữ liệu/điều kiện: " + ex.Message, "Lỗi Database",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public static SqlConnection GetConnection()
        {
            try
            {
                var conn = new SqlConnection(connectionString);
                conn.Open();
                conn.Close();
                return new SqlConnection(connectionString);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối SQL:\n" + ex.Message,
                    "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
                return null;
            }
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (var conn = GetConnection())
                {
                    if (conn == null) return dt;

                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);

                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn: " + ex.Message);
            }

            return dt;
        }

        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    if (conn == null) return 0;

                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);

                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi: " + ex.Message);
                return 0;
            }
        }
    }
}
