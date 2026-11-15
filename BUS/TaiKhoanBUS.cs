using QLBanMayViTinh.DAL;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.BUS
{
    public class TaiKhoanBUS
    {
        private readonly IAuthenticatable _auth = new TaiKhoanDAL();

        public bool DangNhap(string username, string password, out string role, out string fullName)
        {
            return _auth.Login(username, password, out role, out fullName);
        }

        public bool DoiMatKhau(string username, string oldPass, string newPass, out string error)
        {
            if (string.IsNullOrWhiteSpace(newPass) || newPass.Length < 6)
            {
                error = "Mật khẩu mới phải có tối thiểu 6 ký tự!";
                return false;
            }
            return _auth.ChangePassword(username, oldPass, newPass, out error);
        }

        public bool QuenMatKhau(string username, string phone, string newPass, out string error)
        {
            if (string.IsNullOrWhiteSpace(newPass) || newPass.Length < 6)
            {
                error = "Mật khẩu mới phải có tối thiểu 6 ký tự!";
                return false;
            }
            return _auth.ResetPassword(username, phone, newPass, out error);
        }
    }
}

