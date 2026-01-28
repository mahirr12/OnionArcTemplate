using MHS.OnionArcTemplate.Domain.Abstraction.Common;

namespace MHS.OnionArcTemplate.Domain.Entities
{
    public class BaseEntity : ISoftDelete, IAuditableEntity
    {
        public Guid Id { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public int? LastModifiedBy { get; set; }
        public bool IsDeleted { get; set; }
    }
}
