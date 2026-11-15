namespace QLBanMayViTinh.Interfaces
{
    public interface IAuthenticatable
    {
        bool Login(string username, string password, out string role, out string fullName);
        bool ChangePassword(string username, string oldPass, string newPass, out string error);
        bool ResetPassword(string username, string phone, string newPass, out string error);
    }
}

