namespace Sozluk.Core.Entities;

/// <summary>Fiziksel olarak silinmeyip işaretlenen entity'ler.</summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}
