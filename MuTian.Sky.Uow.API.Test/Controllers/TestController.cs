using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MuTian.Sky.Uow.Attributes;

namespace MuTian.Sky.Uow.API.Test.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        public TestController(IUnitOfWorkManager UnitOfWorkManager)
        {
            DbContext = UnitOfWorkManager.CurrentUnitOfWork.GetDbContext<TestDbContext>() as TestDbContext;
            UnitOfWork = UnitOfWorkManager.CurrentUnitOfWork;
        }

        public TestDbContext DbContext { get; }
        public IUnitOfWork UnitOfWork { get; }

        [HttpGet]
        public string TestUow()
        {
            var u1 = new User { Id = Guid.NewGuid(), Name = "李四" };
            DbContext.Users.Add(u1);
            DbContext.SaveChanges();
            var u2 = new User { Id = Guid.NewGuid(), Name = "wangwu" };
            DbContext.Users.Add(u2);
            DbContext.SaveChanges();
            var l = DbContext.ChangeTracker.HasChanges();
            return "1";
        }

        [HttpGet]
        [UowConfigAtrribute(IsDisabled = true)]
        public string TestDisabledUow()
        {
            var u1 = new User { Id = Guid.NewGuid(), Name = "李四" };
            DbContext.Users.Add(u1);
            DbContext.SaveChanges();
            var u2 = new User { Id = Guid.NewGuid(), Name = "wangwu" };
            DbContext.Users.Add(u2);
            DbContext.SaveChanges();
            var l = DbContext.ChangeTracker.HasChanges();
            return "1";
        }

        [HttpGet]
        public async Task<string> TestUowSaveChanges()
        {
            var u1 = new User { Id = Guid.NewGuid(), Name = "李四" };
            DbContext.Users.Add(u1);
            await UnitOfWork.AllDbContextSaveChangesAsync();
            var u2 = new User { Id = Guid.NewGuid(), Name = "wangwu" };
            DbContext.Users.Add(u2);
            DbContext.SaveChanges();
            var l = DbContext.ChangeTracker.HasChanges();
            return "1";
        }
    }
}
