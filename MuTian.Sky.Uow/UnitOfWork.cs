using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Data;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MuTian.Sky.Uow.Attributes;

namespace MuTian.Sky.Uow
{
    public class UnitOfWork : IUnitOfWork, IAsyncDisposable
    {
        private bool IsBeginTransaction { set; get; }
        private bool IsBeginUnitControl { set; get; }

        private bool _isAllowSaveChanges = true;
        private bool IsInit { set; get; }
        private List<DbContext> DbContexts { set; get; }
        public IServiceProvider ServiceProvider { get; }
        public UnitOfWork(IServiceProvider serviceProvider)
        {
            ServiceProvider = serviceProvider;
        }

        public void CheckAndInitDbContexts()
        {
            if (!IsInit)
            {
                Init();
            }
        }

        public bool IsAllowSaveChanges()
        {
            return _isAllowSaveChanges;
        }

        /// <summary>
        /// 这段代码直接放构造函数中在DI时候会导致循环引用注入的异常
        /// </summary>
        private void Init()
        {
            if (DbContextSettings.DbContextTypes != null && DbContextSettings.DbContextTypes.Count > 0)
            {
                DbContexts = new List<DbContext>();
                foreach (var type in DbContextSettings.DbContextTypes)
                {
                    if (type.CustomAttributes.FirstOrDefault(c => c.AttributeType == typeof(NoUnitOfWorkAttribute)) != null)
                    {
                        continue;
                    }

                    var instance = ServiceProvider.GetRequiredService(type);
                    if (instance != null && instance is DbContext)
                    {
                        DbContexts.Add((DbContext)instance);
                    }
                }
            }
            IsInit = true;
        }

        /// <summary>
        /// 获取对应上下文
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public DbContext? GetDbContext<T>()
        {
            CheckAndInitDbContexts();
            if (DbContexts == null || DbContexts.Count == 0)
            {
                return null;
            }
            return DbContexts.FirstOrDefault(c => c.GetType() == typeof(T));
        }

        /// <summary>
        /// 如果需要开启事务，isBeginUnitControl必须为true
        /// </summary>
        /// <param name="isBeginUnitControl"></param>
        /// <param name="isBeginTransaction"></param>
        public void BeginUow(bool isBeginTransaction = true, bool isBeginUnitControl = true)
        {
            IsBeginTransaction = isBeginTransaction;
            IsBeginUnitControl = isBeginUnitControl;
            if (!IsBeginUnitControl && IsBeginTransaction)
            {
                IsBeginTransaction = false;
            }
            if (IsBeginUnitControl && IsBeginTransaction || IsBeginUnitControl)
            {
                _isAllowSaveChanges = false;
            }
            else
            {
                _isAllowSaveChanges = true;
            }
        }

        /// <summary>
        /// 事务提交处理
        /// </summary>
        /// <returns></returns>
        public async Task<int> CommitAsync(IsolationLevel level = IsolationLevel.ReadCommitted, int timeOut = 30, CancellationToken cancellationToken = default)
        {
            int result = 0;
            if (!IsBeginTransaction)
            {
                return result;
            }
            CheckAndInitDbContexts();
            if (DbContexts != null && DbContexts.Count > 0)
            {
                _isAllowSaveChanges = true;
                try
                {
                    foreach (DbContext dbContext in DbContexts)
                    {
                        if (!dbContext.ChangeTracker.HasChanges())
                        {
                            continue;
                        }

                        using var transaction = await dbContext.Database.BeginTransactionAsync(level, cancellationToken);
                        dbContext.Database.SetCommandTimeout(timeOut);
                        try
                        {
                            result += await dbContext.SaveChangesAsync();
                            await transaction.CommitAsync();
                        }
                        catch
                        {
                            await transaction.RollbackAsync();
                            throw;
                        }
                    }
                }
                finally
                {
                    DetachedAllDbContextEntries();
                    _isAllowSaveChanges = false;
                }
            }
            return result;
        }


        /// <summary>
        /// 将所有实体状态改为未跟踪
        /// </summary>
        private void DetachedAllDbContextEntries()
        {
            foreach (DbContext dbContext in DbContexts)
            {
                dbContext.ChangeTracker.Entries()
                    .Where(e => e.State != EntityState.Detached)
                    .ToList()
                    .ForEach(e => e.State = EntityState.Detached);
            }
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <returns></returns>
        public async Task<int> AllDbContextSaveChangesAsync()
        {
            int result = 0;
            if (!IsBeginUnitControl)
            {
                return result;
            }
            CheckAndInitDbContexts();
            if (DbContexts != null && DbContexts.Count > 0)
            {
                try
                {
                    _isAllowSaveChanges = true;
                    foreach (DbContext dbContext in DbContexts)
                    {
                        if (!dbContext.ChangeTracker.HasChanges())
                        {
                            continue;
                        }
                        result += await dbContext.SaveChangesAsync();
                    }
                }
                finally
                {
                    _isAllowSaveChanges = false;
                    DetachedAllDbContextEntries();
                }
            }
            return result;
        }

        /// <summary>
        /// 释放
        /// </summary>
        /// <returns></returns>
        public async ValueTask DisposeAsync()
        {
            GC.SuppressFinalize(this);
        }
    }
}
