using System;
using System.Data;
using System.Data.SqlClient;
using QLBanMayViTinh.DTO;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.DAL
{
    public class KhachHangDAL : IBaseDAL<KhachHangDTO>
    {
        public DataTable GetAll()
        {
            return DatabaseHelper.ExecuteQuery("SELECT MaKhach, TenKhach, DiaChi, DienThoai FROM KhachHang");
        }

        public KhachHangDTO GetById(string id)
        {
            string sql = "SELECT MaKhach, TenKhach, DiaChi, DienThoai FROM KhachHang WHERE MaKhach = @id";
            SqlParameter[] p = { new SqlParameter("@id", id) };
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new KhachHangDTO
            {
                MaKhach = r["MaKhach"].ToString(),
                TenKhach = r["TenKhach"].ToString(),
                DiaChi = r["DiaChi"] != DBNull.Value ? r["DiaChi"].ToString() : "",
                DienThoai = r["DienThoai"] != DBNull.Value ? r["DienThoai"].ToString() : ""
            };
        }

        public bool Insert(KhachHangDTO entity)
        {
            string sql = "INSERT INTO KhachHang (MaKhach, TenKhach, DiaChi, DienThoai) VALUES (@ma, @ten, @dc, @dt)";
            SqlParameter[] p = {
                new SqlParameter("@ma", entity.MaKhach),
                new SqlParameter("@ten", entity.TenKhach),
                new SqlParameter("@dc", (object)entity.DiaChi ?? DBNull.Value),
                new SqlParameter("@dt", (object)entity.DienThoai ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        public bool Update(KhachHangDTO entity)
        {
            string sql = "UPDATE KhachHang SET TenKhach = @ten, DiaChi = @dc, DienThoai = @dt WHERE MaKhach = @ma";
            SqlParameter[] p = {
                new SqlParameter("@ma", entity.MaKhach),
                new SqlParameter("@ten", entity.TenKhach),
                new SqlParameter("@dc", (object)entity.DiaChi ?? DBNull.Value),
                new SqlParameter("@dt", (object)entity.DienThoai ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM KhachHang WHERE MaKhach = @id";
            SqlParameter[] p = { new SqlParameter("@id", id) };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }
    }
}

