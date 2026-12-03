# Dil ve iş kuralları

Spec ve kod bu sözlüğü kullanır. Yeni terim önce buraya öneriyle gelir. Onaysız terim koda girmez. Karar kuralı `AGENTS.md`.

Kod adları İngilizcedir. İş dili Türkçedir. Eşleme aşağıdaki sözlüktedir. Mimari sınır `docs/architecture.md`. Para gösterimi `docs/conventions.md`.

## Sözlük

| İş dili | Kod | Anlam |
| --- | --- | --- |
| Hesap | `Account` | Sisteme giren kişi. Öğrenci ve eğitmen ayrı hesap türü değildir; rol atamasıdır. |
| Rol ataması | `RoleAssignment` | Hesabın öğrenci, eğitmen veya yönetici rolü. |
| Eğitmen vitrini | `InstructorProfile` | Hesap kimliğine bağlı kamu yüzü. Katalog sahiplenir. |
| Kurs | `Course` | Satılabilir eğitim. Yayın durumu katalogdadır. |
| Bölüm | `Section` | Müfredatın grubu. |
| Ders | `Lecture` | İzlenebilir birimin üst verisi. Medya dosyasını içermez. |
| Medya varlığı | `Asset` | Yüklenen ve işlenen dosya. |
| Oynatma anahtarı | `PlaybackGrant` | Kısa ömürlü izleme izni. Medya üretir. |
| Liste fiyatı | `ListPrice` | Kursun kayıtlı bedeli. Sıfır, ücretsiz kurstur. |
| Teklif | `Quote` | Checkout anında kesinleşen tutar. Vergi teklifin parçasıdır. |
| Kupon | `Coupon` | İndirim hakkı. Fiyatlandırma sahiplenir. |
| Rezervasyon | `CouponHold` | Checkout'a ayrılmış, süresi dolan kupon hakkı. |
| Sepet | `Cart` | Kesinleşmemiş satın alma niyeti. Sipariş modülündedir. |
| Sipariş | `Order` | Ticari kayıt. |
| Sipariş kalemi | `OrderLine` | Bir kursun satın alma satırı. Anlık görüntü taşır. |
| Anlık görüntü | `Snapshot` | Satın alma anındaki başlık, eğitmen kimlikleri ve tutarlar. Canlı kayda bağ değildir. |
| Tahsilat | `Capture` | Ödeme kuruluşunda tamamlanmış para hareketi. |
| İade | `Refund` | Bir kalemin tam tutarının geri ödenmesi. |
| Erişim hakkı | `AccessRight` | Hesabın bir kursu tüketme hakkı. |
| İlerleme | `Progress` | İzleme konumu, ders tamamlama ve kurs ilerlemesi. |
| Değerlendirme | `Review` | Hakkı olan öğrencinin puanı ve yorumu. |
| Puan özeti | `RatingSummary` | Değerlendirme modülünün hesapladığı özet. |
| Paylaşım anlaşması | `RevenueAgreement` | Kurstaki eğitmen pay oranları. Hakediş sahiplenir. |
| Tahakkuk | `Accrual` | Ödenmiş kalemden eğitmene yazılan pay. |
| Bildirim | `Notification` | Gerçekleşmiş bir olgunun iletimi. |
| Keşif kaydı | `DiscoveryEntry` | Liste ve arama kopyası. Kaynak değildir. |

## Sipariş

Sepet niyettir. Sepette görünen tutar taahhüt değildir.

Tutar, checkout sırasında Fiyatlandırma'nın verdiği teklifle kesinleşir ve o anda sipariş kalemine yazılır. Sipariş indirimi, vergiyi ve payı yeniden hesaplamaz.

Kalem şunları kendi belgesinde tutar: kurs kimliği, başlık anlık görüntüsü, eğitmen hesap kimlikleri, teklifteki tutarlar. Katalog, fiyat veya puan sonradan değişirse ödenmiş kalem değişmez.

Satın alma anında Katalog kursu satın alınabilir bulmuyorsa kalem oluşmaz.

Sipariş para tahsil etmez ve erişim hakkı tanımaz. Tahsilat Ödeme'de tamamlanır. Sipariş bunu kendi kaydına işledikten sonra "sipariş ödendi" olgusunu yayımlar.

v1'de satış tekil kurs satın almadır. Abonelik yoktur. Bir siparişte birden fazla kurs kalemi olabilir. Her kalem bir kurstur.

Ödeme başarısızsa sipariş ödenmiş sayılmaz. Ayrılmış kupon, iptal olgusuyla bırakılır.

## Kupon

Kuponu, teklifi ve rezervasyonu Fiyatlandırma sahiplenir.

Checkout teklifinde kupon senkron rezerve edilir. Rezervasyonun süresi vardır. Süre dolunca hak yeniden kullanılabilir.

Aynı kupon hakkı iki checkout'a birden verilmez. Bu yarış fiyatlandırmanın kendi kaydında kapanır.

Sipariş kaydı yazılamazsa Sipariş, Fiyatlandırma'nın bırakma komutunu çağırır. Bu çağrı ikinci bir şemayı aynı transaction'a almaz.

Ödeme başarısız olur veya sipariş iptal edilirse rezervasyon, "sipariş iptal edildi" olgusu üzerine bırakılır.

"Sipariş ödendi" üzerine rezervasyon tüketilir.

## İade

v1 iadesi bir sipariş kaleminin tam tutarıdır. Kısmi tutar iadesi kapsam dışıdır.

Ödeme, kuruluşta tamamlanan iadeyi Sipariş'e bildirir. Sipariş kalemi iade edilmiş olur ve "iade tamamlandı" olgusunu yayımlar. Olay, iadenin olduğudur.

Erişim, bu olgu üzerine o hesabın o kurstaki hakkını kaldırır.

Öğrenme ilerleme satırlarını silmez. Sonraki oynatma ve ilerleme yazma, Erişim hak yok dediği için durur.

Hakediş o kalemin tahakkukunu geri alır.

Aynı siparişin iade edilmemiş kalemleri ve onların hakları durur.

Eğitmen hesabının kapanması, daha önce satın alınmış hakkı kaldırmaz. Katalog o eğitmenin yayındaki kurslarını yayından kaldırır.

## Yayın, yorum, pay

Aktif fiyatı olmayan kurs yayınlanmaz. Kapıyı Host sıraya dizer: önce Fiyatlandırma, sonra Katalog. Katalog fiyat sormaz.

Yorum, kursa erişimi olan ve ilerleme eşiğini karşılayan hesaba açılır. Eşiğin oranı, bu kuralı getiren spec'te yazılır ve Takım Yöneticisi onayından önce koda girmez.

Puan özetini Değerlendirme hesaplar. Katalog bu özete sahip değildir.

Pay oranını Hakediş uygular. Sipariş, brüt tutarı ve eğitmen hesap kimliklerini taşır. Anlaşma birden fazla eğitmeni taşır. v1 arayüzünde kursun tek eğitmeni ve oran `1` vardır.

Tek para birimi vardır. Birim kodu, ilk ticari spec'te onaylanır. Onaysız kod sabiti eklenmez.
