
using MHS.OnionArcTemplate.Domain.Abstraction.Repository;
using MHS.OnionArcTemplate.Persistence.Data;

namespace MHS.OnionArcTemplate.Persistence.Repository.Common
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        // Dispose method to clean up resources
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
