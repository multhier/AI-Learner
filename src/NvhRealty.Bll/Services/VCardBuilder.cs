using System.Text;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services;

public sealed class VCardBuilder : IVCardBuilder
{
    public string Build(Agent a)
    {
        static string Esc(string? s) => (s ?? "").Replace("\\", "\\\\").Replace(",", "\\,").Replace(";", "\\;").Replace("\r", "").Replace("\n", " ");
        var sb = new StringBuilder();
        sb.Append("BEGIN:VCARD\r\nVERSION:3.0\r\n");
        sb.Append($"N:{Esc(a.LastName)};{Esc(a.FirstName)};;;\r\n");
        sb.Append($"FN:{Esc(a.FullName)}\r\n");
        if (!string.IsNullOrEmpty(a.Title)) sb.Append($"TITLE:{Esc(a.Title)}\r\n");
        if (!string.IsNullOrEmpty(a.Phone)) sb.Append($"TEL;TYPE=WORK,VOICE:{Esc(a.Phone)}\r\n");
        if (!string.IsNullOrEmpty(a.Email)) sb.Append($"EMAIL:{Esc(a.Email)}\r\n");
        sb.Append("END:VCARD\r\n");
        return sb.ToString();
    }
}
