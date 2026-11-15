using System;
using QLBanMayViTinh.Interfaces;

namespace QLBanMayViTinh.DTO
{
    public abstract class BaseEntity : IEntity, IValidatable
    {
        public virtual string Id { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public abstract bool Validate(out string errorMessage);
    }
}

