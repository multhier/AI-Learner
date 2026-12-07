using WebKoy.Bll.Dtos;

namespace WebKoy.Bll.Services.Interfaces;

public interface IBrowseService
{
    Task<HomeDto> GetHomeAsync();
    Task<BrowseResultDto> BrowseAsync(string? sort, string? tag, string? search, int page);
}
