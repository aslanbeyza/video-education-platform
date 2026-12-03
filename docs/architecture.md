# Mimari

Tek süreç, tek veritabanı, modül başına bir PostgreSQL şeması. Backend ASP.NET Core minimal API. Arayüz React + Vite. v1 çekirdeği tekil kurs satışıdır. Abonelik, soru-cevap, istek listesi ve sertifika bu çekirdekte yoktur.

Host iş kuralı hesaplamaz. Sıra kurar, sözleşmeleri çağırır, vitrin yanıtını birleştirir. Kuralın sahibi ilgili modüldür.

## Modül haritası

Şema, modülün fiziksel sınırıdır. Kavramlar tablolaşmadan önce burada biter.

| Modül | Şema | Tek sorumluluk | Sahip olduğu kavramlar |
| --- | --- | --- | --- |
| Kimlik | `identity` | Kişinin sisteme kim olarak girdiğini ve rollerini yönetmek | Hesap, kimlik doğrulama bilgisi, rol ataması, oturum |
| Katalog | `catalog` | Eğitimin yapısını, sınıflandırmasını ve yayın yaşamını yönetmek | Kurs, bölüm, ders üst verisi, kategori, yayın durumu, eğitmen vitrini |
| Medya | `media` | Dosyayı yüklemek, işlemek ve oynatma anahtarı üretmek | Medya varlığı, yükleme oturumu, işleme durumu, depolama referansı, oynatma anahtarı |
| Fiyatlandırma | `pricing` | Teklifin bedelini ve indirim hakkını belirlemek | Liste fiyatı, para birimi, fiyat penceresi, kupon, kampanya, teklif, rezervasyon |
| Sipariş | `ordering` | Satın alma niyetini ve ticari kaydı tutmak | Sepet, checkout, sipariş, sipariş kalemi, sipariş durumu |
| Ödeme | `payments` | Tahsilatı ve iadeyi ödeme kuruluşuyla yürütmek | Ödeme girişimi, tahsilat, iade, sağlayıcı referansı |
| Erişim | `enrollment` | Hesabın kursu tüketme hakkını yönetmek | Erişim hakkı, hak sahibi, kaynak referansı, iptal |
| Öğrenme | `learning` | Hak sahibinin tüketim ilerlemesini kaydetmek | İzleme konumu, ders tamamlama, kurs ilerlemesi |
| Değerlendirme | `reviews` | Puan ve yorumu yönetmek | Değerlendirme, puan, yayın durumu, puan özeti |
| Hakediş | `settlements` | Eğitmene düşen payı hesaplamak | Paylaşım anlaşması, tahakkuk, bakiye, ödeme emri |
| Bildirim | `notifications` | Gerçekleşmiş olguyu kullanıcıya iletmek | Bildirim, şablon, kanal tercihi, teslim denemesi |
| Keşif | `discovery` | Liste ve arama için yeniden kurulabilir kopya tutmak | Keşif kaydı |

Keşif kaynak değildir. Başlık, fiyat ve puanın kaynağı sırasıyla Katalog, Fiyatlandırma ve Değerlendirme'dir. Keşif kaydı silinip açık sorgulardan yeniden kurulabilir.

Ders üst verisi dosyayı içermez; medya varlık kimliği taşır. Sepet, Sipariş'in kavramıdır. Sipariş kalemi; başlığı, eğitmen hesap kimliklerini ve ödenen tutarları kendi belgesine kopyalar. Bu anlık görüntüdür. Katalog değişince ödenmiş kalem değişmez.

Kimlik, ASP.NET Core Identity ile `identity` şemasında durur. Host oturum veya JWT üretir. Diğer modüller doğrulanmış hesap kimliğini komutun girdisinde görür.

## Kapalı API

Her modülün açık yüzü `Contracts` projesidir: komut, sorgu, sonuç kodu, olay. Başka bir modül yalnızca bu projeye referans verir.

Sözleşme DTO'su sınırda çağıranın kendi tipine çevrilir. DTO, domain tipi olarak saklanmaz. Sözleşmedeki kimlik `Guid`dir. Modülün içinde kimlik güçlü tiptedir. Para `decimal`dır. Ayrıntı `docs/conventions.md`.

Senkron çağrı, süreç içi arayüzledir. Modüller arasında HTTP yoktur. MediatR modülün içinde kalabilir; modül sınırı olmaz.

Olay, yayıncının kendi şemasındaki giden kutuya iş kaydıyla birlikte yazılır. Commit'ten sonra dağılır. Tüketici, kendi şemasındaki gelen kutusunda olay kimliğini görürse ikinci kez işlemez. v1'de ayrı mesaj kuyruğu yoktur. Yayıncı dinleyen listesini bilmez. Olay geçmiş zamandadır ve sürüm taşır. Uyumsuz yük değişikliği yeni sürümdür.

İki şema aynı transaction'a girmez.

## Yazışmalar

Doğrudan çağrı, kullanıcının beklediği yanıtın parçasıysa ve karar şu anki duruma bağlıysa yapılır. Çağıran soldadır. Sözleşmenin ve kuralın sahibi sağdadır.

| Çağıran | Sahip | Çağrı | Gerekçe |
| --- | --- | --- | --- |
| Sipariş | Fiyatlandırma | Teklif al, kuponu rezerve et, rezervasyonu bırak | Tutarı tek para otoritesi verir. Kupon yarışı fiyatlandırmanın kaydında kapanır. |
| Sipariş | Katalog | Satın alınabilir mi | Yayın durumu satın alma anında okunur. |
| Sipariş | Ödeme | Tahsilat başlat | Kullanıcı ödeme oturumunu bu istekte bekler. Sipariş kuruluşla konuşmaz. |
| Öğrenme | Erişim | Erişim var mı | İlerleme, hakkın şu anki haline bağlıdır. |
| Değerlendirme | Erişim | Erişim var mı | Yorum, hakkı olana açılır. |
| Değerlendirme | Öğrenme | İlerleme özeti | Eşiği değerlendirme uygular. Öğrenme ilerleme olgusunu verir. |

Host'un sıraya dizdiği yolculuklar. Host hesap yapmaz.

| Yolculuk | Sıra |
| --- | --- |
| Yayınla | Fiyatlandırma: aktif fiyat var mı. Varsa Katalog: yayınla. Ücretsiz kurs, tutarı 0 olan kayıtlı fiyattır. |
| Dersi oynat | Erişim: hak var mı. Katalog: dersin varlık kimliği. Medya: kısa ömürlü oynatma anahtarı. |
| Kurs detayı | Katalog, Fiyatlandırma ve Değerlendirme sorguları. Host tek vitrin DTO'su döner. |
| Liste ve arama | Keşif okunur. |
| Keşfi yeniden kur | Host; Katalog, Fiyatlandırma ve Değerlendirme'nin açık sorgularını çağırır ve Keşif'e yazma komutunu verir. |
| Kimlik doğrula | Host, Kimlik sözleşmesini kullanır. Hesap kimliğini sonraki komutlara yazar. |

Olaylar. Yayıncı sözleşmenin sahibidir.

| Yayıncı | Olay | Dinleyen | Dinleyenin kendi işi |
| --- | --- | --- | --- |
| Ödeme | Tahsilat tamamlandı, tahsilat başarısız, iade kuruluşta tamamlandı | Sipariş | Ticari kaydı günceller ve kendi olgusunu yayımlar |
| Sipariş | Sipariş ödendi | Erişim, Hakediş, Bildirim, Fiyatlandırma | Hak tanır, tahakkuk yazar, makbuz iletir, kuponu tüketir |
| Sipariş | Sipariş iptal edildi | Fiyatlandırma, Bildirim | Rezervasyonu bırakır, alıcıya bilgi verir |
| Sipariş | İade tamamlandı | Erişim, Hakediş, Bildirim | Hakkı kaldırır, tahakkuku geri alır, alıcıya bilgi verir |
| Kimlik | Hesap açıldı, eğitmen yetkisi verildi | Bildirim | Karşılama iletir |
| Kimlik | Hesap kapatıldı | Katalog, Bildirim | Eğitmenin yayını kapanır. Satın alınmış hak bu olgunun sonucu değildir |
| Katalog | Kurs yayınlandı, yayından kalktı, müfredat değişti | Keşif | Liste kopyasını günceller |
| Fiyatlandırma | Fiyat değişti | Keşif | Fiyat kopyasını günceller. Açık sepet bu olayla yeniden fiyatlanmaz |
| Erişim | Erişim tanındı, erişim kaldırıldı | Bildirim | Alıcıya bilgi verir. Öğrenme bu olayları dinlemez |
| Öğrenme | Kurs tamamlandı | Bildirim | Tamamlanma bilgisi iletir |
| Değerlendirme | Puan özeti değişti | Keşif | Puan kopyasını günceller |
| Hakediş | Ödeme emri hazır | Bildirim | Eğitmene bilgi verir |

`Sipariş ödendi` yükü siparişin sözleşmesidir: sipariş kimliği, alıcı hesap kimliği, para birimi, kalemler (kurs kimliği, eğitmen hesap kimlikleri, başlık anlık görüntüsü, tutarlar), ödeme anı. Dinleyen eksik alan için sipariş şemasına bakamaz. Alan yetmezse yük genişler veya sahibin açık sorgusu eklenir.

Model birden fazla eğitmen kimliği taşır. v1 arayüzü tek eğitmen ve pay oranı 1 gösterir. Oran, Hakediş'teki anlaşmadadır.

## Yasaklar

- Başka şemaya SQL, view, foreign key, join veya trigger yazılmaz. Her modül kendi migration'ını sahiplenir.
- Başka modülün entity, enum, exception, `DbContext` veya EF eşlemesi referans alınmaz.
- Ortak kütüphanede Kurs, Sipariş, Kullanıcı, Fiyat veya Para entity'si bulunmaz. Ortak alan saat, `Guid` ve sonuç zarfıdır.
- İki şema tek transaction veya `TransactionScope` ile yazılmaz.
- Senkron çağrı halkası kurulmaz. A, B'yi çağırıyorsa B, A'yı çağırmaz.
- Olay, gizli komut olarak kullanılmaz. "Şunu yap" komuttur. "Şu oldu" olaydır.
- Dinleyen, yayıncının aggregate'ini güncellemez ve yayıncının işini geri almaz.
- Karşı modülün iç hata tipine göre dallanılmaz. Sözleşme sonuç kodu döner.
- Host fiyat, vergi, erişim, puan veya pay hesaplamaz.
- Tarayıcı şemaya ve modülün iç tipine erişmez. HTTP uçları `docs/frontend.md` içindeki tek istemciden çağrılır.
- Bir modülün arka plan işi başka şemayı güncellemez.
- Şu an yayında mı, hak var mı, fiyat nedir kararı eski olayla verilmez. Karar, sahibin senkron sorgusudur.
- Canlı yabancı kayda bağ kurulmaz. Saklanan şey opaque kimlik ve kendi belgesine ait ilkel anlık görüntüdür.
- v1'de abonelik, çoklu para birimi, soru-cevap, istek listesi ve sertifika eklenmez. Kapsam değişikliği spec ve Takım Yöneticisi onayı ister. Karar kuralı `AGENTS.md`.
