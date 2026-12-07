using Microsoft.AspNetCore.SignalR;
using WebKoy.Core.Exceptions;

namespace WebKoy.Web.Hubs;

internal static class HubErrors
{
    /// <summary>İş kuralı hatasını istemciye okunabilir mesajla iletir (diğer hatalar gizli kalır).</summary>
    public static async Task<T> Guard<T>(Func<Task<T>> action)
    {
        try { return await action(); }
        catch (BusinessException ex) { throw new HubException(ex.Message); }
    }
}
