using Themis.Core.Davalar;
using Themis.Core.Varliklar;

namespace Themis.Core.Arayuzler;

/// <summary>Her varlık türü için ortak veri erişimi. İş katmanı veritabanını değil bunu tanır.</summary>
public interface IDepo<T> where T : Varlik
{
    Task<List<T>> ListeleAsync();
    Task<T?> BulAsync(int id);
    Task EkleAsync(T varlik);
    Task GuncelleAsync(T varlik);
    Task SilAsync(int id);
}

/// <summary>Davaları müvekkil, avukat, duruşma gibi bağlı kayıtlarıyla birlikte getirir.</summary>
public interface IDavaDeposu : IDepo<Dava>;
