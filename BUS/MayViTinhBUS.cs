using System.Data;
using QLBanMayViTinh.DAL;
using QLBanMayViTinh.DTO;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.BUS
{
    public class MayViTinhBUS : IBaseBUS<MayViTinhDTO>
    {
        private readonly MayViTinhDAL _dal = new MayViTinhDAL();

        public DataTable LayDanhSach()
        {
            return _dal.GetAll();
        }

        public MayViTinhDTO LayTheoMa(string id)
        {
            return _dal.GetById(id);
        }

        public double TinhGiaBanDeXuat(double giaNhap)
        {
            return giaNhap * 1.10;
        }

        public bool Them(MayViTinhDTO entity, out string error)
        {
            if (!entity.Validate(out error))
                return false;

            if (_dal.GetById(entity.MaMay) != null)
            {
                error = "Mã máy vi tính đã tồn tại trong hệ thống!";
                return false;
            }

            return _dal.Insert(entity);
        }

        public bool Sua(MayViTinhDTO entity, out string error)
        {
            if (!entity.Validate(out error))
                return false;

            if (_dal.GetById(entity.MaMay) == null)
            {
                error = "Không tìm thấy máy vi tính cần sửa!";
                return false;
            }

            return _dal.Update(entity);
        }

        public bool Xoa(string id, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(id))
            {
                error = "Mã máy không hợp lệ!";
                return false;
            }
            return _dal.Delete(id);
        }
    }
}

