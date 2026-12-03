# Arayüz

React + Vite + TypeScript. Uygulama `client/` altındadır. Tek sayfa uygulamasıdır. İş kuralı burada hesaplanmaz. Fiyat, vergi, erişim, puan ve pay API'nin döndürdüğü değerdir. Sınır `docs/architecture.md`.

## Dilimler

Ekranlar mini-spec'e koşar. Bir dilim, spec'teki bir `[plan NNNN/S]` adımıdır. Dal spec düzeyindedir. `docs/git.md`.

Dilim klasörü `client/src/features/<dilim>/` altındadır. Dilim, kendi ekranını ve o ekranın üç durumunu barındırır. Ortak görsel bileşen `client/src/components/` altındadır ve iş kuralı taşımaz.

Arayüz metinleri Türkçedir.

## İstemci

HTTP çağrıları tek dosyadadır: `client/src/api/client.ts`.

`fetch` ve başka bir HTTP istemcisi bu dosyanın dışında kullanılmaz. Dilimler bu dosyanın fonksiyonlarını çağırır. Dosyayı bölmek spec ve Takım Yöneticisi onayı ister. Karar kuralı `AGENTS.md`.

İstemci, sonuç kodunu kullanıcı cümlesine çevirir. Ekrana teknik metin çıkmaz: yığın, exception, HTTP gövdesinin ham hali, şema adı, sonuç kodunun kendisi. Bilinmeyen kod genel cümle olur: "İşlem tamamlanamadı. Yeniden dene."

## Ekran durumları

Her ekranda üç durum vardır ve üçü de tasarlanır.

| Durum | Ekranda görünen |
| --- | --- |
| Yükleme | Veri gelene kadar istek sürüyor |
| Boş | İstek bitti, gösterilecek kayıt yok |
| Hata | İstek bitti, iş tamamlanamadı. Kullanıcı cümlesi ve yeniden deneme |

Üç durumdan biri eksikse dilim bitmiş sayılmaz. Boş liste, hata metniyle doldurulmaz. Hata, boş durumun görseliyle geçiştirilmez.

## CI

Pipeline'da arayüz kapısı şunlardır:

```
npm ci
npm run lint
npm run build
```

`lint`, TypeScript kontrolünü de geçirir. `build`, Vite üretim derlemesidir. Bu kapı yeşil olmadan PR birleşmez. Test kanıtının geri kalanı `docs/testing.md` ve `docs/git.md` içindedir.
