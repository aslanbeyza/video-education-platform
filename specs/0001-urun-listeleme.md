# SPEC 0001 — Katalog listeleme

Müşteri, katalogdaki aktif ürünleri sayfalar halinde görüntüler ve kategoriye göre daraltır. Takım Yöneticisi onayladı. Bu onay Analist'in ilanı değildir.

İş dili `docs/domain.md`. Sınır `docs/architecture.md`. Dal ve commit `docs/git.md`.

## Intent

Müşteri, hesabı olmasa da yayındaki kursları sayfalar halinde görüp tek kategoriyle daraltmak istiyor; bu işte ürün kurstur ve aktif, yayında olan kurstur. Sayfa söylenmezse yirmi kurs getirir, istenen boy yüzü geçince yüze kilitlenir; yayında olmayan kurs ne listede ne toplam sayıda görünür. Kategori seçimi listenin tamamını daraltır ve kalkınca tüm yayındaki liste döner; aynı anda tek kategori vardır. Satırda kursun adı ve kategorisi vardır, en son yayına giren üsttedir; boş katalog ve boş kategori hata değildir. Satın alma, ders izleme, katalog düzenleme, yazarak arama, fiyat süzme ve sıralama seçmek bu işte yoktur.

## Requirements

- Hesabı olmayan kişi listeyi görür.
- Liste yalnız yayındaki kursları içerir.
- Satır, kursun adını ve kategorisinin adını taşır.
- Sıra sabittir. En son yayına giren kurs üsttedir. Müşteri sırayı değiştirmez.
- Sayfa bilgisi yokken ilk sayfa ve yirmi kursluk boy geçerlidir.
- Müşteri sayfa numarası ve sayfa boyu vererek listenin o dilimini görür.
- Sayfa boyu yüzü aşarsa boy yüz kabul edilir.
- Kategori kimliği, sayfalamadan önce listenin tamamını daraltır.
- Bir kursun bir kategorisi vardır. Aynı anda tek kategori seçilir. Yeni seçim eskisinin yerine geçer.
- Katalogda yayındaki kurs yoksa ya da seçilen kategoride yayındaki kurs yoksa sonuç boştur ve bu bir hata değildir.
- Geçersiz sayfa bilgisi liste döndürmez.
- Son sayfanın ötesindeki sayfa boş satır gösterir ve toplam sayıyı değiştirmez.

## Constraints

- Sayfa boyu varsayılan 20, üst sınır 100'dür. Üst sınır aşılırsa boy 100'e kilitlenir.
- Liste yanıtının p95 süresi 200 ms altındadır.
- Liste, her satır için ayrı bir okumayla toplanmaz (N+1 yasak). Modül sınırı `docs/architecture.md`.
- HTTP yüzü minimal API'dir. Ayrıntı `docs/conventions.md`.
- Geçersiz sayfa parametresi doğrulama reddidir. Eşleme `docs/conventions.md`.
- Kapsam dışı (v1): metin arama, fiyat filtresi, sıralama seçenekleri. Satın alma, ders izleme ve katalog düzenleme de bu işte yoktur.
- Fiyat ve yüzde bu satırda yoktur. Para kuralı `docs/conventions.md`.

## Context

CLARIFY kararları aynen onaylandı: ürün kurstur, herkes bakabilir, yalnız yayındaki kurs görünür, varsayılan boy 20, boşluk hata değildir, satırda ad ve kategori vardır, tek kategori vardır.

Bu yazımda Takım Yöneticisi üç sınırı ekledi: sayfa boyunun üstü 100, p95 < 200 ms, N+1 yasak. Önceki "süre sayısı yok" önerisi bu kararla kapandı.

Açık karar kalmadı. Takım Yöneticisi spec'i onayladı.

## Acceptance Criteria

- AC1: Parametresiz istek, sayfa 1 ve uygulanan sayfa boyu 20 döner.
- AC2: Parametresiz istekte totalCount, yayındaki kurs sayısıdır.
- AC3: page 1 veya daha büyük ve pageSize 1 ile 100 arasındayken, daraltılmış listenin o dilimi döner ve uygulanan sayfa boyu istenen pageSize değeridir.
- AC4: pageSize 100'ü aşarsa uygulanan sayfa boyu 100'dür ve dönen satır sayısı 100'ü geçmez.
- AC5: Yayındaki kurs yokken totalCount 0'dır, satır yoktur ve istek reddedilmez.
- AC6: categoryId verildiğinde yalnız o kategorideki yayındaki kurslar döner ve totalCount bu alt kümenin sayısıdır.
- AC7: Bir kategoride 25 yayındaki kurs varken page 2 ve pageSize 20, o kategorinin 5 kursunu döner.
- AC8: page 1'den küçükse istek reddedilir ve satır listesi dönmez.
- AC9: page sayı değilse istek reddedilir ve satır listesi dönmez.
- AC10: pageSize 1'den küçükse istek reddedilir ve satır listesi dönmez.
- AC11: pageSize sayı değilse istek reddedilir ve satır listesi dönmez.
- AC12: Yayında olmayan kurs, parametresiz listede satır olarak görünmez ve totalCount'a girmez.
- AC13: Yayında olmayan kurs, kendi categoryId süzümünde satır olarak görünmez ve totalCount'a girmez.
- AC14: Son sayfadan büyük bir page reddedilmez, satır yoktur ve totalCount daraltılmış listenin sayısı olarak kalır.
- AC15: Hesabı olmayan kişi parametresiz listeyi alır.
- AC16: İki yayındaki kurstan daha geç yayına giren, parametresiz listede daha üsttedir.
- AC17: Her satırda kursun adı ve kategorisinin adı vardır.
- AC18: Satırda fiyat, puan ve eğitmen yoktur.
- AC19: Var olmayan categoryId reddedilmez, totalCount 0'dır ve satır yoktur.
- AC20: Yalnız page verilirse uygulanan sayfa boyu 20'dir.
- AC21: Yalnız pageSize verilirse sayfa 1'dir.

## Definition of Done

- [ ] Her AC, `docs/testing.md` ad desenindeki bir teste bağlı.
- [ ] Arayüze değen her AC'nin ekran görüntüsü PR'da.
- [ ] Değişen kritik akışın smoke sonucu PR'da.
- [ ] Etkilenen `docs/domain.md` veya `docs/architecture.md` güncel.
- [ ] PR, `docs/git.md` şablonunu doldurmuş ve pipeline yeşil.
- [ ] Scorecard dolu. Dosya ancak ondan sonra `specs/done/` altına taşınır.

### SCORECARD

Beş satır boş kalmaz. Sayı yoksa `0`. Bulgu yoksa `yok`.

- Spec revizyon sayısı: 0
- Sayısal düzeltme turu sayısı: 0
- Bulgu geçmişi / görülen ekran: yok
- Regresyon sayısı: 0
- Kaçıncı hata: yok
