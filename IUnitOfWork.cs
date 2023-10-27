using Microsoft.EntityFrameworkCore;
using MuTian.Sky.Core.Dependency;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Uow
{
    public interface IUnitOfWork : IDependencyScoped
    {
        //Task BeginTransactionAsync(int timeOut = 30, CancellationToken cancellationToken = default);
        void BeginUow(bool isBeginTransaction = true, bool isBeginUnitControl = true);
        void CheckAndInitDbContexts();
        Task<int> CommitAsync(IsolationLevel level = IsolationLevel.ReadCommitted, int timeOut = 30, CancellationToken cancellationToken = default);
        ValueTask DisposeAsync();
        DbContext? GetDbContext<T>();
        bool IsAllowSaveChanges();
        Task<int> AllDbContextSaveChangesAsync();
    }
}
