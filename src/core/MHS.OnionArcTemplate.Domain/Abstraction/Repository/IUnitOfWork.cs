namespace MHS.OnionArcTemplate.Domain.Abstraction.Repository
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();
    }
}
