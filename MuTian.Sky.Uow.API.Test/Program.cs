
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using MuTian.Sky.Core.Extensions;
using MuTian.Sky.Uow.Filters;
using MuTian.Sky.Uow.Extensions;
using MuTian.Sky.Core;

namespace MuTian.Sky.Uow.API.Test
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
            builder.Host.ConfigureContainer<ContainerBuilder>(config =>
            {
                config.RegisterModule<MuTianAutomaticInjectionModule>();
                config.RegisterModule<MuTianUowModule>();
            });
            // Add services to the container.
            builder.Services.AddDbContext<TestDbContext>(opt => {
                opt.UseSqlServer(builder.Configuration["DbConnectionStrings:Default"]);
            });
            builder.Services.AddControllers(c => c.Filters.AddService<UnitOfWorkActionFilter>()) ;
            builder.Services.AddUow();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}