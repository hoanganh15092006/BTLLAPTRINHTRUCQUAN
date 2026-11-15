using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using QLBanMayViTinh.DAL;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.BUS
{
    public class BaoCaoBUS : IExportable
    {
        public DataTable ThongKeDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT NgayBan, COUNT(SoHDB) AS SoHoaDon, SUM(TongTien) AS TongDoanhThu
                           FROM tblHoaDonBan
                           WHERE NgayBan >= @tu AND NgayBan <= @den
                           GROUP BY NgayBan
                           ORDER BY NgayBan DESC";
            SqlParameter[] p = {
                new SqlParameter("@tu", tuNgay),
                new SqlParameter("@den", denNgay)
            };
            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public DataTable Top5MayViTinhBanChay()
        {
            string sql = @"SELECT TOP 5 m.TenMay, SUM(ct.SoLuong) AS TongDaBan, SUM(ct.ThanhTien) AS TongTien
                           FROM tblChiTietHDBan ct
                           INNER JOIN MayViTinh m ON ct.MaMay = m.MaMay
                           GROUP BY m.TenMay
                           ORDER BY TongDaBan DESC";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public DataTable DanhSachSapHetHang(int nguong = 5)
        {
            string sql = @"SELECT MaMay, TenMay, SoLuong, DonGiaBan
                           FROM MayViTinh
                           WHERE SoLuong <= @nguong
                           ORDER BY SoLuong ASC";
            SqlParameter[] p = { new SqlParameter("@nguong", nguong) };
            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public bool ExportToExcel(string filePath, out string error)
        {
            error = string.Empty;
            try
            {
                DataTable dt = Top5MayViTinhBanChay();
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("Tên Máy Vi Tính,Tổng Đã Bán,Tổng Doanh Thu");
                foreach (DataRow r in dt.Rows)
                {
                    sb.AppendLine(string.Format("\"{0}\",{1},{2}",
                        r["TenMay"].ToString().Replace("\"", "\"\""),
                        r["TongDaBan"],
                        r["TongTien"]));
                }

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}

