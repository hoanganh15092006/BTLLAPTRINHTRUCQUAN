using System;

namespace QLBanMayViTinh.DTO
{
    public class HoaDonBanDTO : BaseEntity
    {
        public string SoHDB
        {
            get { return Id; }
            set { Id = value; }
        }

        public string MaNV { get; set; }
        public DateTime NgayBan { get; set; } = DateTime.Now;
        public string MaKhach { get; set; }
        public double TongTien { get; set; }

        public override bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(SoHDB))
            {
                errorMessage = "Số hóa đơn bán không được để trống!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(MaNV))
            {
                errorMessage = "Chưa chọn nhân viên lập hóa đơn!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(MaKhach))
            {
                errorMessage = "Chưa chọn khách hàng!";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
    }
}

