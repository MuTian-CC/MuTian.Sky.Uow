using Autofac;
using Microsoft.Extensions.DependencyModel;
using MuTian.Sky.Uow.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Uow
{
    public class MuTianUowModule:Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<UnitOfWorkManager>().As<IUnitOfWorkManager>().InstancePerLifetimeScope().PropertiesAutowired();
            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope().PropertiesAutowired();
            builder.RegisterGeneric(typeof(MuTianDbContext<>)).InstancePerDependency().PropertiesAutowired();
            builder.RegisterType<UnitOfWorkActionFilter>().InstancePerDependency().PropertiesAutowired();
        }
    }
}
