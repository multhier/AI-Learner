using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NvhRealty.Bll.Services.Interfaces;
using NvhRealty.Dal.Context;
using NvhRealty.Model.Entities;

namespace NvhRealty.Tests;

public class ListingServiceTests : IClassFixture<AppFactory>
{
    private readonly AppFactory _factory;
    public ListingServiceTests(AppFactory factory) => _factory = factory;

    [Fact]
    public async Task Saving_form_posted_listing_replaces_photos_and_keeps_created_at()
    {
        _ = _factory.Server;
        Listing original;
        using (var scope = _factory.Services.CreateScope())
            original = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Listings.AsNoTracking().FirstAsync();

        // Formdan gelen (izlenmeyen) nesne: CreatedAt boş gelir.
        using (var scope = _factory.Services.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IListingService>();
            var posted = new Listing
            {
                Id = original.Id, Address = original.Address, NeighborhoodId = original.NeighborhoodId, AgentId = original.AgentId,
                ListingType = original.ListingType, Status = original.Status, PropertyType = original.PropertyType,
                Price = original.Price + 1000, Bedrooms = original.Bedrooms, Bathrooms = original.Bathrooms, ListedOn = original.ListedOn
            };
            var result = await service.SaveAsync(posted, new[] { "/img/listing-1.svg", "/img/listing-2.svg" });
            Assert.True(result.Succeeded, string.Join(", ", result.Errors));
        }

        using (var scope = _factory.Services.CreateScope())
        {
            var saved = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Listings.AsNoTracking()
                .Include(l => l.Photos).FirstAsync(l => l.Id == original.Id);
            Assert.Equal(original.Price + 1000, saved.Price);
            Assert.Equal(original.CreatedAt, saved.CreatedAt);
            Assert.NotNull(saved.UpdatedAt);
            Assert.Equal(new[] { "/img/listing-1.svg", "/img/listing-2.svg" }, saved.Photos.OrderBy(p => p.SortOrder).Select(p => p.Url));
        }
    }

    [Fact]
    public async Task Saving_with_unknown_neighborhood_fails()
    {
        _ = _factory.Server;
        using var scope = _factory.Services.CreateScope();
        var result = await scope.ServiceProvider.GetRequiredService<IListingService>()
            .SaveAsync(new Listing { Address = "1 Test St", NeighborhoodId = 999_999, Price = 1 }, Array.Empty<string>());
        Assert.False(result.Succeeded);
    }
}
