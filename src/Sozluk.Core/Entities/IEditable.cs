namespace Sozluk.Core.Entities;

/// <summary>Kullanıcı tarafından düzenlenebilen entity'ler (son düzenleme zamanı tutulur).</summary>
public interface IEditable
{
    DateTime? UpdatedAt { get; set; }
}
