using System;

namespace QLBanMayViTinh.DTO
{
    public class HoaDonNhapDTO : BaseEntity
    {
        public string SoHDN
        {
            get { return Id; }
            set { Id = value; }
        }

        public string MaNV { get; set; }
        public DateTime NgayNhap { get; set; } = DateTime.Now;
        public string MaNCC { get; set; }
        public double TongTien { get; set; }

        public override bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(SoHDN))
            {
                errorMessage = "Số hóa đơn nhập không được để trống!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(MaNV))
            {
                errorMessage = "Chưa chọn nhân viên nhập hàng!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(MaNCC))
            {
                errorMessage = "Chưa chọn nhà cung cấp!";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
    }
}

