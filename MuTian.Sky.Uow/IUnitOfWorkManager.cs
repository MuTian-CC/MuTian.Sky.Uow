using MuTian.Sky.Core.Dependency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Uow
{
    public interface IUnitOfWorkManager : IDependencyScoped
    {
        IUnitOfWork CurrentUnitOfWork { get; set; }
    }
}
