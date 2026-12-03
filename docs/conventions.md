# Konvansiyonlar

İş kuralları `docs/domain.md`. Modül sınırı `docs/architecture.md`. Bu belge adlandırma, katman, hata ve parayı sabitler.

## Adlandırma

İş dili Türkçe, kod İngilizcedir. Eşleme `docs/domain.md` sözlüğündedir.

| Yer | Biçim | Örnek |
| --- | --- | --- |
| Modül projesi | PascalCase, dört parça | `Catalog.Contracts`, `Catalog.Domain`, `Catalog.Application`, `Catalog.Infrastructure` |
| Test projesi | Modülün yanında | `Catalog.Tests` |
| Şema | Modül kod adının küçük hali | `catalog` |
| Komut | Emir kipi | `PublishCourse` |
| Sorgu | Soru veya durum | `ArePurchasable`, `HasAccess` |
| Olay | Geçmiş zaman | `OrderPaid` |
| Sözleşme arayüzü | `I` öneki, Contracts içinde | `IPricingQuotes` |
| HTTP yolu | `/api/{modül}/...`, küçük harf | `/api/catalog/courses` |
| Sonuç kodu | `{modül}.{neden}`, küçük harf ve alt çizgi | `pricing.coupon_expired` |
| Spec dalı | `feature/<spec-no>-<ad>` | `feature/0001-sayfalama` |

Endpoint'ler minimal API'dir. MVC controller yoktur. Her modülün uçları, Host'un çağırdığı tek bir `Map…Endpoints` genişlemesinden bağlanır. Handler incedir: sözleşmeyi çağırır, sonuç kodunu HTTP durumuna çevirir.

Tablo adları şemanın içindedir, snake_case ve çoğuldur, yalnızca o modülün migration'ında geçer. Başka modül tablo adı yazmaz.

Contracts kimliği `Guid`dir. Modül içinde kimlik güçlü tiptedir ve o sınırın dışına çıkmaz.

## Katmanlar

```
src/Host/
src/BuildingBlocks/
src/Modules/<Modül>/<Modül>.Contracts/
src/Modules/<Modül>/<Modül>.Domain/
src/Modules/<Modül>/<Modül>.Application/
src/Modules/<Modül>/<Modül>.Infrastructure/
src/Modules/<Modül>/<Modül>.Tests/
client/
```

| Katman | İş |
| --- | --- |
| Host | Kimlik doğrulama, DI, endpoint bağlama, vitrin birleştirme, keşif yeniden kurma sırası |
| Contracts | Komut, sorgu, olay, sonuç kodu |
| Domain | Aggregate ve kural |
| Application | Kullanım senaryosu. Dış modülün yalnızca Contracts arayüzünü çağırır |
| Infrastructure | Kendi şeması, EF, giden kutu, gelen kutu, kuruluş bağdaştırıcısı |
| BuildingBlocks | Saat, `Guid` yardımcıları, sonuç zarfı |

Host fiyat, vergi, erişim, puan ve pay hesaplamaz. BuildingBlocks içine Kurs, Sipariş, Kullanıcı, Fiyat veya Para koyulmaz.

Referans yönü: Application, kendi Domain'ine ve başka modülün Contracts'ına bakar. Infrastructure, kendi Application ve Domain'ine bakar. Hiçbir modül başka modülün Domain veya Infrastructure projesine bakmaz. Host, Contracts ve Application kayıtlarına bakar.

## Hata yönetimi

Domain exception modül sınırını geçmez. Sözleşme, kapalı listedeki sonuç kodunu döner.

HTTP eşlemesi yalnızca o modülün endpoint katmanındadır.

| Sonuç | HTTP |
| --- | --- |
| Doğrulama | 400 |
| Kayıt yok | 404 |
| Çakışma, tükenmiş rezervasyon | 409 |
| İş kuralı reddi | 422 |
| Beklenmeyen | 500 |

Gövde `code` taşır. Yığın, exception metni ve şema ayrıntısı gövdeye girmez. 500 gövdesi iç nedeni anlatmaz.

Arayüz bu kodu kullanıcı cümlesine çevirir. Çeviri tablosu `docs/frontend.md` kuralına uyar. Bilinmeyen kod, genel bir cümle olur.

## Para ve yüzde

Para tutarı ve yüzde her zaman `decimal`dır. `float` ve `double` para, yüzde, vergi, pay ve kupon hesabında kullanılmaz.

Tutar, sözleşme sınırında iki kuruş basamağına yuvarlanır. Orta nokta sıfırdan uzağa yuvarlanır: `MidpointRounding.AwayFromZero`.

Yüzde, 0 ile 1 kapalı aralığında orandır. `0.15` yüzde 15'tir. Payın tamamı `1`dir. Oran dört kuruş basamağıyla saklanır. Oran, tutarın iki basamaklı yuvarlamasına sokulmaz.

Para birimi ISO kodu olarak `string`dir. v1 tek birimdir. Birim kodu onaylı ticari spec'ten gelir. Onaysız `TRY` veya `USD` sabiti eklenmez. Karar kuralı `AGENTS.md`.

Ortak bir Money entity'si yoktur. Tutar `decimal`, birim `string` olarak sözleşmede durur. Sipariş, teklifteki tutarları kendi kalemine aynen yazar.
