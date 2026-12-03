# Test

Her kabul kriteri en az bir testtir. Kriter kimliği test adında durur. Spec'siz test, kriteri kapatmaz. Şablon `specs/TEMPLATE.md`.

## Backend

Test çerçevesi xUnit'tir. Proje, modülün yanındadır: `Catalog.Tests`.

Sınıf adı `{UseCase}Tests`. Metot adı:

```
AC{n}_{Action}_{Condition}_{Expected}
```

Örnek: `AC2_Quote_WhenCouponHoldExpired_ReturnsCouponExpired`.

`[Trait("Spec", "0001")]` spec numarasını taşır. Bir kriter birden fazla durumu gerektiriyorsa metotlar aynı `AC{n}` ile başlar ve koşul kısmı ayrılır.

Test, başka modülün şemasına, entity'sine veya `DbContext`'ine bağlanmaz. Komşu modül, Contracts arayüzünün testi içindeki sahte uygulamasıdır. Sınır `docs/architecture.md`.

Para ve yüzde beklentileri `decimal`dır. `docs/conventions.md`.

## Arayüz

Mini-spec'in arayüze değen her kabul kriteri için PR'da bir ekran görüntüsü vardır. Görüntü, o kriterin geçtiği ekranı gösterir. Yükleme, boş ve hata durumları kritere yazıldıysa onların da görüntüsü vardır. Ekran kuralları `docs/frontend.md`.

Kritik akış smoke testi, akışa değen PR'da çalışır ve sonucu PR kanıtına yazılır. v1 kritik akışları:

1. Kursu listede görmek.
2. Checkout'ta teklifin kesinleşmesi.
3. Tahsilatın başarılı olup erişim hakkının açılması.
4. Hakkı olan hesabın dersi oynatması.
5. Tam iadenin o kursun hakkını kapatması.

Smoke, bu beşin PR'da değişenlerini kapsar. Değişmeyen akış için eski görüntü yeniden üretilmez.

## CI

Pipeline yeşil olmadan PR birleşmez. `docs/git.md`.

Backend kapısı `dotnet build` ve `dotnet test`tir. Arayüz kapısı lint ve build'dir. Arayüz komutlarının ayrıntısı `docs/frontend.md`.
