using NvhRealty.Model.Enums;

namespace NvhRealty.Bll.Models;

/// <summary>İletişim / danışman / ilan formu isteği.</summary>
public sealed record ContactRequest(string Name, string Email, string? Phone, string Message, int? AgentId, int? ListingId);

/// <summary>"Mülkünü Listele" formu isteği.</summary>
public sealed record OwnerRequest(string Name, string Email, string? Phone, string PropertyAddress, ListingType ListingType, string? Message);

/// <summary>Kariyer başvurusu isteği.</summary>
public sealed record CareerRequest(string FirstName, string LastName, string Email, string? Phone, LicenseStatus LicenseStatus, string? Message);
