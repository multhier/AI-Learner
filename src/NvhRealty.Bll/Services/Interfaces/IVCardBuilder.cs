using NvhRealty.Model.Entities;

namespace NvhRealty.Bll.Services.Interfaces;

/// <summary>Danışman için vCard (.vcf) üretir ("Click to Add V-Card").</summary>
public interface IVCardBuilder
{
    string Build(Agent agent);
}
