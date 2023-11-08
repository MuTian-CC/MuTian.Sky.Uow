using Autofac;
using Microsoft.Extensions.DependencyModel;
using MuTian.Sky.Uow.Filters;
using MuTian.Sky.Uow.Interfaces;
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
            builder.RegisterType<UnitOfWorkActionFilter>().InstancePerDependency().PropertiesAutowired();
            var compileLibraries = DependencyContext.Default.CompileLibraries
                .Where(x => !x.Serviceable && x.Type == "project")
                .ToList();
            List<System.Reflection.Assembly> assemblies = new();
            foreach (var compliation in compileLibraries)
            {
                assemblies.Add(AssemblyLoadContext.Default.LoadFromAssemblyName(new System.Reflection.AssemblyName(compliation.Name)));
            }
            var assembliesArray = assemblies.ToArray();
            builder.RegisterAssemblyTypes(assembliesArray)
                .Where(x => !x.IsAbstract && x.IsAssignableTo<IMuTianDbContext>())
                .AsSelf()
                .AsImplementedInterfaces()
                .InstancePerDependency()
                .PropertiesAutowired();
        }
    }
}
