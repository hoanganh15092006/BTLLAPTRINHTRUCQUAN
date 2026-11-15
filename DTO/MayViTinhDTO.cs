using System;

namespace QLBanMayViTinh.DTO
{
    public class MayViTinhDTO : BaseEntity
    {
        public string MaMay
        {
            get { return Id; }
            set { Id = value; }
        }

        public string TenMay { get; set; }
        public string MaLoai { get; set; }
        public string MaHangSX { get; set; }
        public string MaChip { get; set; }
        public string MaRAM { get; set; }
        public string MaOCung { get; set; }
        public string MaDungLuong { get; set; }
        public string MaTocDo { get; set; }
        public string MaManHinh { get; set; }
        public string MaCoMH { get; set; }
        public string MaChuot { get; set; }
        public string MaBanPhim { get; set; }
        public string MaUSB { get; set; }
        public string MaOCD { get; set; }
        public string MaLoa { get; set; }

        public int SoLuong { get; set; }
        public double DonGiaNhap { get; set; }
        public double DonGiaBan { get; set; }
        public byte[] Anh { get; set; }
        public string GhiChu { get; set; }

        public override bool Validate(out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(TenMay))
            {
                errorMessage = "Tên máy vi tính không được để trống!";
                return false;
            }
            if (DonGiaNhap < 0)
            {
                errorMessage = "Đơn giá nhập không được âm!";
                return false;
            }
            if (DonGiaBan < 0)
            {
                errorMessage = "Đơn giá bán không được âm!";
                return false;
            }
            if (SoLuong < 0)
            {
                errorMessage = "Số lượng tồn kho không được âm!";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }
    }
}

