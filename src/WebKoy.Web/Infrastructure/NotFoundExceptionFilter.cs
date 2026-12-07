using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WebKoy.Core.Exceptions;

namespace WebKoy.Web.Infrastructure;

/// <summary>Bll'den gelen <see cref="NotFoundException"/>'ı 404 yanıtına çevirir.</summary>
public class NotFoundExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not NotFoundException) return;
        context.Result = new NotFoundResult();
        context.ExceptionHandled = true;
    }
}
