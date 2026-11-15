using System;
using System.Data;
using System.Data.SqlClient;
using QLBanMayViTinh.DTO;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.DAL
{
    public class NhanVienDAL : IBaseDAL<NhanVienDTO>
    {
        public DataTable GetAll()
        {
            return DatabaseHelper.ExecuteQuery("SELECT MaNV, TenNV, GioiTinh, DiaChi, DienThoai, NgaySinh FROM NhanVien");
        }

        public NhanVienDTO GetById(string id)
        {
            string sql = "SELECT MaNV, TenNV, GioiTinh, DiaChi, DienThoai, NgaySinh FROM NhanVien WHERE MaNV = @id";
            SqlParameter[] p = { new SqlParameter("@id", id) };
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new NhanVienDTO
            {
                MaNV = r["MaNV"].ToString(),
                TenNV = r["TenNV"].ToString(),
                GioiTinh = r["GioiTinh"] != DBNull.Value ? r["GioiTinh"].ToString() : "Nam",
                DiaChi = r["DiaChi"] != DBNull.Value ? r["DiaChi"].ToString() : "",
                DienThoai = r["DienThoai"] != DBNull.Value ? r["DienThoai"].ToString() : "",
                NgaySinh = r["NgaySinh"] != DBNull.Value ? Convert.ToDateTime(r["NgaySinh"]) : (DateTime?)null
            };
        }

        public bool Insert(NhanVienDTO entity)
        {
            string sql = "INSERT INTO NhanVien (MaNV, TenNV, GioiTinh, DiaChi, DienThoai, NgaySinh) VALUES (@ma, @ten, @gt, @dc, @dt, @ns)";
            SqlParameter[] p = {
                new SqlParameter("@ma", entity.MaNV),
                new SqlParameter("@ten", entity.TenNV),
                new SqlParameter("@gt", (object)entity.GioiTinh ?? DBNull.Value),
                new SqlParameter("@dc", (object)entity.DiaChi ?? DBNull.Value),
                new SqlParameter("@dt", (object)entity.DienThoai ?? DBNull.Value),
                new SqlParameter("@ns", (object)entity.NgaySinh ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        public bool Update(NhanVienDTO entity)
        {
            string sql = "UPDATE NhanVien SET TenNV = @ten, GioiTinh = @gt, DiaChi = @dc, DienThoai = @dt, NgaySinh = @ns WHERE MaNV = @ma";
            SqlParameter[] p = {
                new SqlParameter("@ma", entity.MaNV),
                new SqlParameter("@ten", entity.TenNV),
                new SqlParameter("@gt", (object)entity.GioiTinh ?? DBNull.Value),
                new SqlParameter("@dc", (object)entity.DiaChi ?? DBNull.Value),
                new SqlParameter("@dt", (object)entity.DienThoai ?? DBNull.Value),
                new SqlParameter("@ns", (object)entity.NgaySinh ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM NhanVien WHERE MaNV = @id";
            SqlParameter[] p = { new SqlParameter("@id", id) };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }
    }
}

