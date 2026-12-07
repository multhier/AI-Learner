namespace WebKoy.Bll.Abstractions;

/// <summary>Dosya isteklerini (hits) toplu olarak sayar; her istekte veritabanına yazmaz.</summary>
public interface IHitCounter
{
    void Record(int siteId);
}
