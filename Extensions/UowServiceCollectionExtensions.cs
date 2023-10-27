using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;
using MuTian.Sky.Uow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Uow.Extensions
{
    public static class UowServiceCollectionExtensions
    {
        public static IServiceCollection AddUow(this IServiceCollection services)
        {
            DbContextSettings.Init();
            return services;
        }
    }
}
