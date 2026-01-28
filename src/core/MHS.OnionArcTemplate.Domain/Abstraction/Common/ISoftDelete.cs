namespace MHS.OnionArcTemplate.Domain.Abstraction.Common
{
    public interface ISoftDelete
    {
        public bool IsDeleted { get; set; }
    }
}
