using System.Data;

namespace QLBanMayViTinh.Interfaces
{
    public interface IBaseBUS<T>
    {
        DataTable LayDanhSach();
        bool Them(T entity, out string error);
        bool Sua(T entity, out string error);
        bool Xoa(string id, out string error);
    }
}

