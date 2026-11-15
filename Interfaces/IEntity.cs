using System;

namespace QLBanMayViTinh.Interfaces
{
    public interface IEntity
    {
        string Id { get; }
        DateTime CreatedDate { get; set; }
    }
}

