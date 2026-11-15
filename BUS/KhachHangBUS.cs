using System.Data;
using QLBanMayViTinh.DAL;
using QLBanMayViTinh.DTO;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.BUS
{
    public class KhachHangBUS : IBaseBUS<KhachHangDTO>
    {
        private readonly KhachHangDAL _dal = new KhachHangDAL();

        public DataTable LayDanhSach()
        {
            return _dal.GetAll();
        }

        public KhachHangDTO LayTheoMa(string id)
        {
            return _dal.GetById(id);
        }

        public bool Them(KhachHangDTO entity, out string error)
        {
            if (!entity.Validate(out error))
                return false;

            if (_dal.GetById(entity.MaKhach) != null)
            {
                error = "Mã khách hàng đã tồn tại!";
                return false;
            }

            return _dal.Insert(entity);
        }

        public bool Sua(KhachHangDTO entity, out string error)
        {
            if (!entity.Validate(out error))
                return false;

            if (_dal.GetById(entity.MaKhach) == null)
            {
                error = "Không tìm thấy thông tin khách hàng!";
                return false;
            }

            return _dal.Update(entity);
        }

        public bool Xoa(string id, out string error)
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(id))
            {
                error = "Mã khách hàng không hợp lệ!";
                return false;
            }
            return _dal.Delete(id);
        }
    }
}

