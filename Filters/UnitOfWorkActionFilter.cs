using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using MuTian.Sky.Core.Dependency;
using MuTian.Sky.Uow.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Uow.Filters
{
    public class UnitOfWorkActionFilter : IAsyncActionFilter, IDependencyTransient
    {
        public IUnitOfWorkManager UnitOfWorkManager { get; set; }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var uowConfigAtrribute = GetUnitOfWorkAtrribute(context);
            if (uowConfigAtrribute != null && uowConfigAtrribute.IsDisabled == false)
            {
                //var uow = context.HttpContext.RequestServices.GetRequiredService<IUnitOfWork>();
                if (uowConfigAtrribute.IsTransaction)
                {
                    UnitOfWorkManager.CurrentUnitOfWork.BeginUow();
                    await next();
                    await UnitOfWorkManager.CurrentUnitOfWork.CommitAsync();
                }
                else
                {
                    UnitOfWorkManager.CurrentUnitOfWork.BeginUow(false);
                    await next();
                    await UnitOfWorkManager.CurrentUnitOfWork.AllDbContextSaveChangesAsync();
                }
            }
            else if (uowConfigAtrribute == null)
            {
                UnitOfWorkManager.CurrentUnitOfWork.BeginUow();
                await next();
                await UnitOfWorkManager.CurrentUnitOfWork.CommitAsync();
            }
            else
            {
                UnitOfWorkManager.CurrentUnitOfWork.BeginUow(false, false);
                await next();
            }
        }

        public UowConfigAtrribute? GetUnitOfWorkAtrribute(ActionExecutingContext context)
        {
            object attribute = context.ActionDescriptor.EndpointMetadata.FirstOrDefault(c => c.GetType() == typeof(UowConfigAtrribute));
            if (attribute != null)
            {
                return (UowConfigAtrribute)attribute;
            }
            attribute = ((ControllerActionDescriptor)context.ActionDescriptor).ControllerTypeInfo.CustomAttributes.FirstOrDefault(c => c.AttributeType == typeof(UowConfigAtrribute));
            if (attribute != null)
            {
                return (UowConfigAtrribute)attribute;
            }
            return null;
        }
    }
}
