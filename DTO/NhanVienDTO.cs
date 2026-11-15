using System;

namespace QLBanMayViTinh.DTO
{
    public class NhanVienDTO : BaseEntity
    {
        public string MaNV
        {
            get { return Id; }
            set { Id = value; }
        }

        public string TenNV { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }
        public DateTime? NgaySinh { get; set; }

        public override bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(TenNV))
            {
                errorMessage = "Tên nhân viên không được để trống!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(DienThoai))
            {
                errorMessage = "Số điện thoại nhân viên không được để trống!";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
    }
}

