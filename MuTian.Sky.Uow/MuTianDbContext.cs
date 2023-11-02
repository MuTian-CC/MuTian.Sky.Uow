using Microsoft.EntityFrameworkCore;
using MuTian.Sky.Core.Dependency;
using MuTian.Sky.Uow.Attributes;

namespace MuTian.Sky.Uow
{
    [NoUnitOfWork]
    public class MuTianDbContext<TDbContext> : DbContext, IDependencyTransient where TDbContext : DbContext
    {
        public IUnitOfWorkManager UnitOfWorkManager { get; set; }
        public MuTianDbContext()
        {

        }
        public MuTianDbContext(DbContextOptions<TDbContext> options) : base(options)
        {

        }

        public override int SaveChanges()
        {
            if (UnitOfWorkManager.CurrentUnitOfWork.IsAllowSaveChanges())
            {
                return base.SaveChanges();
            }
            return default;
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            if (UnitOfWorkManager.CurrentUnitOfWork.IsAllowSaveChanges())
            {
                return base.SaveChanges(acceptAllChangesOnSuccess);
            }
            return default;
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            if (UnitOfWorkManager.CurrentUnitOfWork.IsAllowSaveChanges())
            {
                return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
            }
            return Task.FromResult<int>(default);
        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            if (UnitOfWorkManager.CurrentUnitOfWork.IsAllowSaveChanges())
            {
                return base.SaveChangesAsync(cancellationToken);
            }
            return Task.FromResult<int>(default);
        }
    }
}
