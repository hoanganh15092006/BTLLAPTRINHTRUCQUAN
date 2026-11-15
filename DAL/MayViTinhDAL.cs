using System;
using System.Data;
using System.Data.SqlClient;
using QLBanMayViTinh.DTO;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.DAL
{
    public class MayViTinhDAL : IBaseDAL<MayViTinhDTO>
    {
        public DataTable GetAll()
        {
            string sql = @"SELECT m.MaMay, m.TenMay, l.TenLoai, h.TenHangSX, c.TenChip, r.TenRAM, 
                                  o.TenOCung, m.SoLuong, m.DonGiaNhap, m.DonGiaBan, m.Anh, m.GhiChu
                           FROM MayViTinh m
                           LEFT JOIN LoaiMay l ON m.MaLoai = l.MaLoai
                           LEFT JOIN HangSanXuat h ON m.MaHangSX = h.MaHangSX
                           LEFT JOIN Chip c ON m.MaChip = c.MaChip
                           LEFT JOIN RAM r ON m.MaRAM = r.MaRAM
                           LEFT JOIN OCung o ON m.MaOCung = o.MaOCung";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public MayViTinhDTO GetById(string id)
        {
            string sql = "SELECT * FROM MayViTinh WHERE MaMay = @id";
            SqlParameter[] p = { new SqlParameter("@id", id) };
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new MayViTinhDTO
            {
                MaMay = r["MaMay"].ToString(),
                TenMay = r["TenMay"].ToString(),
                MaLoai = r["MaLoai"].ToString(),
                MaHangSX = r["MaHangSX"].ToString(),
                MaChip = r["MaChip"].ToString(),
                MaRAM = r["MaRAM"].ToString(),
                MaOCung = r["MaOCung"].ToString(),
                SoLuong = Convert.ToInt32(r["SoLuong"]),
                DonGiaNhap = Convert.ToDouble(r["DonGiaNhap"]),
                DonGiaBan = Convert.ToDouble(r["DonGiaBan"]),
                Anh = r["Anh"] != DBNull.Value ? (byte[])r["Anh"] : null,
                GhiChu = r["GhiChu"] != DBNull.Value ? r["GhiChu"].ToString() : ""
            };
        }

        public bool Insert(MayViTinhDTO entity)
        {
            string sql = @"INSERT INTO MayViTinh (MaMay, TenMay, MaLoai, MaHangSX, MaChip, MaRAM, MaOCung, 
                                                 SoLuong, DonGiaNhap, DonGiaBan, Anh, GhiChu)
                           VALUES (@ma, @ten, @loai, @hang, @chip, @ram, @ocung, 
                                   @sl, @giaNhap, @giaBan, @anh, @ghiChu)";
            SqlParameter[] p = {
                new SqlParameter("@ma", entity.MaMay),
                new SqlParameter("@ten", entity.TenMay),
                new SqlParameter("@loai", (object)entity.MaLoai ?? DBNull.Value),
                new SqlParameter("@hang", (object)entity.MaHangSX ?? DBNull.Value),
                new SqlParameter("@chip", (object)entity.MaChip ?? DBNull.Value),
                new SqlParameter("@ram", (object)entity.MaRAM ?? DBNull.Value),
                new SqlParameter("@ocung", (object)entity.MaOCung ?? DBNull.Value),
                new SqlParameter("@sl", entity.SoLuong),
                new SqlParameter("@giaNhap", entity.DonGiaNhap),
                new SqlParameter("@giaBan", entity.DonGiaBan),
                new SqlParameter("@anh", (object)entity.Anh ?? DBNull.Value),
                new SqlParameter("@ghiChu", (object)entity.GhiChu ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        public bool Update(MayViTinhDTO entity)
        {
            string sql = @"UPDATE MayViTinh SET 
                               TenMay = @ten, MaLoai = @loai, MaHangSX = @hang, MaChip = @chip, 
                               MaRAM = @ram, MaOCung = @ocung, SoLuong = @sl, DonGiaNhap = @giaNhap, 
                               DonGiaBan = @giaBan, Anh = @anh, GhiChu = @ghiChu
                           WHERE MaMay = @ma";
            SqlParameter[] p = {
                new SqlParameter("@ma", entity.MaMay),
                new SqlParameter("@ten", entity.TenMay),
                new SqlParameter("@loai", (object)entity.MaLoai ?? DBNull.Value),
                new SqlParameter("@hang", (object)entity.MaHangSX ?? DBNull.Value),
                new SqlParameter("@chip", (object)entity.MaChip ?? DBNull.Value),
                new SqlParameter("@ram", (object)entity.MaRAM ?? DBNull.Value),
                new SqlParameter("@ocung", (object)entity.MaOCung ?? DBNull.Value),
                new SqlParameter("@sl", entity.SoLuong),
                new SqlParameter("@giaNhap", entity.DonGiaNhap),
                new SqlParameter("@giaBan", entity.DonGiaBan),
                new SqlParameter("@anh", (object)entity.Anh ?? DBNull.Value),
                new SqlParameter("@ghiChu", (object)entity.GhiChu ?? DBNull.Value)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM MayViTinh WHERE MaMay = @id";
            SqlParameter[] p = { new SqlParameter("@id", id) };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }
    }
}

