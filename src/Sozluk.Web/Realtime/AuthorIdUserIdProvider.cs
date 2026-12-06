using Microsoft.AspNetCore.SignalR;
using Sozluk.Web.Extensions;

namespace Sozluk.Web.Realtime;

/// <summary>SignalR'da Clients.User(x) için kullanıcı kimliği olarak Author Id'yi kullanır.</summary>
public sealed class AuthorIdUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection) => connection.User?.AuthorId()?.ToString();
}
