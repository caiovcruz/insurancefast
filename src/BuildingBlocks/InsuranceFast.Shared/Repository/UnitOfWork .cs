using InsuranceFast.Shared.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InsuranceFast.Shared.Repository
{
    public sealed class UnitOfWork<TContext> : IUnitOfWork
        where TContext : DbContext
    {
        private readonly TContext _context;

        public UnitOfWork(TContext context)
        {
            _context = context;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
