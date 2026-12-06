using Microsoft.AspNetCore.Mvc.ModelBinding;
using NvhRealty.Core.Results;

namespace NvhRealty.Web.Infrastructure;

public static class ControllerResultExtensions
{
    /// <summary>Servisten gelen hata mesajlarını form doğrulama hatası olarak gösterir.</summary>
    public static void AddErrors(this ModelStateDictionary modelState, OperationResult result, string key = "")
    {
        foreach (var e in result.Errors) modelState.AddModelError(key, e);
    }
}
