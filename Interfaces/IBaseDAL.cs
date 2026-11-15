using System.Data;

namespace QLBanMayViTinh.Interfaces
{
    public interface IBaseDAL<T>
    {
        DataTable GetAll();
        T GetById(string id);
        bool Insert(T entity);
        bool Update(T entity);
        bool Delete(string id);
    }
}

