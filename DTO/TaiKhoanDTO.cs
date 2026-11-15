namespace QLBanMayViTinh.DTO
{
    public class TaiKhoanDTO : BaseEntity
    {
        public string TenDangNhap
        {
            get { return Id; }
            set { Id = value; }
        }

        public string MatKhauHash { get; set; }
        public string Salt { get; set; }
        public string MaNV { get; set; }
        public string VaiTro { get; set; } = "BanHang";
        public string TrangThai { get; set; } = "Hoạt động";

        public override bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(TenDangNhap))
            {
                errorMessage = "Tên đăng nhập không được để trống!";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
    }
}

