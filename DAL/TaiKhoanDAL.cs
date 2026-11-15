using System;
using System.Data;
using System.Data.SqlClient;
using QLBanMayViTinh.Classes;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.DAL
{
    public class TaiKhoanDAL : IAuthenticatable
    {
        public bool Login(string username, string password, out string role, out string fullName)
        {
            role = string.Empty;
            fullName = string.Empty;

            string sql = @"SELECT t.MatKhauHash, t.Salt, t.VaiTro, t.TrangThai, ISNULL(nv.TenNV, t.TenDangNhap) AS HoTen
                           FROM tblTaiKhoan t
                           LEFT JOIN NhanVien nv ON t.MaNV = nv.MaNV
                           WHERE t.TenDangNhap = @u";
            SqlParameter[] p = { new SqlParameter("@u", username) };
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);

            if (dt.Rows.Count == 0) return false;

            string dbHash = dt.Rows[0]["MatKhauHash"].ToString();
            string salt = dt.Rows[0]["Salt"].ToString();
            string status = dt.Rows[0]["TrangThai"].ToString();

            if (!string.Equals(status, "Hoạt động", StringComparison.OrdinalIgnoreCase))
                return false;

            if (SecurityHelper.VerifyPassword(password, dbHash, salt))
            {
                role = dt.Rows[0]["VaiTro"].ToString();
                fullName = dt.Rows[0]["HoTen"].ToString();
                return true;
            }
            return false;
        }

        public bool ChangePassword(string username, string oldPass, string newPass, out string error)
        {
            error = string.Empty;
            string sql = "SELECT MatKhauHash, Salt FROM tblTaiKhoan WHERE TenDangNhap = @u";
            SqlParameter[] p = { new SqlParameter("@u", username) };
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);

            if (dt.Rows.Count == 0)
            {
                error = "Tài khoản không tồn tại!";
                return false;
            }

            string dbHash = dt.Rows[0]["MatKhauHash"].ToString();
            string salt = dt.Rows[0]["Salt"].ToString();

            if (!SecurityHelper.VerifyPassword(oldPass, dbHash, salt))
            {
                error = "Mật khẩu cũ không chính xác!";
                return false;
            }

            string newSalt;
            string newHash = SecurityHelper.HashPassword(newPass, out newSalt);

            string sqlUpdate = "UPDATE tblTaiKhoan SET MatKhauHash = @h, Salt = @s WHERE TenDangNhap = @u";
            SqlParameter[] pUpdate = {
                new SqlParameter("@h", newHash),
                new SqlParameter("@s", newSalt),
                new SqlParameter("@u", username)
            };
            return DatabaseHelper.ExecuteNonQuery(sqlUpdate, pUpdate) > 0;
        }

        public bool ResetPassword(string username, string phone, string newPass, out string error)
        {
            error = string.Empty;
            string sql = @"SELECT t.TenDangNhap 
                           FROM tblTaiKhoan t
                           INNER JOIN NhanVien nv ON t.MaNV = nv.MaNV
                           WHERE t.TenDangNhap = @u AND nv.DienThoai = @p";
            SqlParameter[] p = {
                new SqlParameter("@u", username),
                new SqlParameter("@p", phone)
            };
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);

            if (dt.Rows.Count == 0)
            {
                error = "Tên đăng nhập hoặc số điện thoại không khớp!";
                return false;
            }

            string newSalt;
            string newHash = SecurityHelper.HashPassword(newPass, out newSalt);

            string sqlUpdate = "UPDATE tblTaiKhoan SET MatKhauHash = @h, Salt = @s WHERE TenDangNhap = @u";
            SqlParameter[] pUpdate = {
                new SqlParameter("@h", newHash),
                new SqlParameter("@s", newSalt),
                new SqlParameter("@u", username)
            };
            return DatabaseHelper.ExecuteNonQuery(sqlUpdate, pUpdate) > 0;
        }
    }
}

