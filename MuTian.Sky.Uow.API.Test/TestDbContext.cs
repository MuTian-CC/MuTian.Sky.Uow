using Microsoft.EntityFrameworkCore;
using MuTian.Sky.Core.Dependency;

namespace MuTian.Sky.Uow.API.Test
{
    public class TestDbContext : MuTianDbContext<TestDbContext>,IDependencyScoped
    {
        public DbSet<User> Users { get; set; }
        public TestDbContext()
        {
        }
        public TestDbContext(DbContextOptions<TestDbContext> options) : base(options)
        {

        }
    }
}
