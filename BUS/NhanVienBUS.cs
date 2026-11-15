using System.Data;
using QLBanMayViTinh.DAL;
using QLBanMayViTinh.DTO;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.BUS
{
    public class NhanVienBUS : IBaseBUS<NhanVienDTO>
    {
        private readonly NhanVienDAL _dal = new NhanVienDAL();

        public DataTable LayDanhSach()
        {
            return _dal.GetAll();
        }

        public NhanVienDTO LayTheoMa(string id)
        {
            return _dal.GetById(id);
        }

        public bool Them(NhanVienDTO entity, out string error)
        {
            if (!entity.Validate(out error))
                return false;

            if (_dal.GetById(entity.MaNV) != null)
            {
                error = "Mã nhân viên đã tồn tại!";
                return false;
            }

            return _dal.Insert(entity);
        }

        public bool Sua(NhanVienDTO entity, out string error)
        {
            if (!entity.Validate(out error))
                return false;

            if (_dal.GetById(entity.MaNV) == null)
            {
                error = "Không tìm thấy thông tin nhân viên!";
                return false;
            }

            return _dal.Update(entity);
        }

        public bool Xoa(string id, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(id))
            {
                error = "Mã nhân viên không hợp lệ!";
                return false;
            }
            return _dal.Delete(id);
        }
    }
}

