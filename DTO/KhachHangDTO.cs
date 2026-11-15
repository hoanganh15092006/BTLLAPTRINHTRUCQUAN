namespace QLBanMayViTinh.DTO
{
    public class KhachHangDTO : BaseEntity
    {
        public string MaKhach
        {
            get { return Id; }
            set { Id = value; }
        }

        public string TenKhach { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }

        public override bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(TenKhach))
            {
                errorMessage = "Tên khách hàng không được để trống!";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
    }
}

