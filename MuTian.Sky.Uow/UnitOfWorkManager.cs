using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Uow
{
    public class UnitOfWorkManager : IUnitOfWorkManager
    {
        public IUnitOfWork CurrentUnitOfWork { get; set; }


    }
}
