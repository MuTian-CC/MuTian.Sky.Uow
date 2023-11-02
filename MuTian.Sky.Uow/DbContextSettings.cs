using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Uow
{
    public class DbContextSettings
    {
        public static List<Type> DbContextTypes;

        public static void Init()
        {
            DbContextTypes = new List<Type>();

            var compilationLibrarys = DependencyContext
            .Default
            .RuntimeLibraries
            .Where(c => !c.Serviceable && c.Type != "package" && c.Type == "project");

            foreach (var lib in compilationLibrarys)
            {
                var types = AssemblyLoadContext.Default
                   .LoadFromAssemblyName(new AssemblyName(lib.Name))
                   .GetTypes()
                   .Where(x => x.GetTypeInfo().BaseType != null && !x.IsAbstract && x.IsAssignableTo(typeof(DbContext)))
                   .ToList();
                foreach (var type in types)
                {
                    DbContextTypes.Add(type);
                }
            }
        }
    }
}
