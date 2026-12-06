using Sozluk.Bll.Dtos;

namespace Sozluk.Web.Models;

public class EntryListViewModel
{
    public string Heading { get; set; } = "";
    public IReadOnlyList<EntryDto> Entries { get; set; } = Array.Empty<EntryDto>();
}
