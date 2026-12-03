# Sorun protokolleri

Bu katalog kod çözümü içindir; AP'nin TAM promptunu Takım Yöneticisi çalıştırır. Bir AP tetiklenince düşünüyorsan kodunu söyleyip yöneticiden promptu iste.

Tam prompt bu dosyada yoktur. Rol dosyaları kuralı buradan kopyalamaz. Roller `docs/roles/`.

| Kod | Durum | Temel kural |
| --- | --- | --- |
| AP-01 | Derleme veya çalışma zamanı hatası | Önce derleme hatasını düzelt. Semptomu susturmak yasaktır. |
| AP-02 | Test kırmızı | Önce kıran kod mu, spec mi ayır. Testi zayıflatmak, silmek ve skip yasaktır. |
| AP-03 | Kararsız (flaky) test | Deterministik düzeltme. Skip ve retry yasaktır. Kanıt, art arda 5 yeşildir. |
| AP-04 | Düzeltme regresyon yarattı | Önce geri al, yeşile dön. Sonra dar düzeltme ve kalıcı regresyon testi. |
| AP-05 | "Açıklanacak" bulgu | Düzeltme değildir. Minimal repro vardır. Repro yoksa kapanış gerekçelidir. |
| AP-06 | Düzeltme tur sınırı aşıldı | Dur. Kök neden spec'te mi planda mı: yalnız analiz, kod yok. |
| AP-07 | Plan dışına çıkıldı | Sapma listesi onaya gelir. Onaysız değişiklik geri alınır. |
| AP-08 | İş sırasında spec değişti | Önce spec güncellenir, sonra delta plan, sonra onay. |
| AP-09 | Bağlam bulanıklaştı | Durum dosyası ve oturum devir kanıtı varsayımlarla yazılmaz. |
| AP-10 | Belirsizlik veya belge–kod çelişkisi | Varsayma. Seçenekleri bedelleriyle getir, yöneticiye sor. |
| AP-11 | Güvenli geri alma | `git revert`. Geçmiş silmek ve force push yasaktır. Migration riski raporlanır. |
| AP-12 | Performans hedefi tutmadı | Önce ölç. Tek optimizasyon. Aynı yöntemle yeniden ölç. |
