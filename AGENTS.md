# AGENTS.md

Video eğitim ürünü satan tek uygulama. Modüler monolit: ASP.NET Core minimal API, React + Vite, PostgreSQL üzerinde modül başına bir şema. Onaylı sınırlar ve iş kararları aşağıdaki belgelerdedir. Bu dosya onları tekrarlamaz.

## Altın kurallar

1. Spec'siz feature yok, spec'siz branch yok. Şablon `specs/TEMPLATE.md`. Dal ve commit `docs/git.md`.
2. Modül yalnızca kendi kavramının sahibidir. Başka modüle yalnızca onun açık sözleşmesinden erişilir. Harita ve yasaklar `docs/architecture.md`.
3. Para ve yüzde `decimal`dır. HTTP yüzü minimal API'dir. Ayrıntı `docs/conventions.md`.
4. İşin dili `docs/domain.md` sözlüğündedir. Spec ve kod bu dili kullanır.
5. Her kabul kriterinin testi vardır. Arayüz kriterinin görsel kanıtı vardır. `docs/testing.md`, `docs/frontend.md`.
6. Commit, PR ve geri alma disiplini `docs/git.md` içindedir. Ajan da aynı standarda uyar.
7. Soru, seçenek, bulgu veya açık konu; önerisi ve gerekçesiyle birlikte gelir. Kararı Takım Yöneticisi verir. Öneri onaysız uygulanmaz.

## Neyi nerede bulurum

| Aradığım | Belge |
| --- | --- |
| Modül haritası, kapalı API, yazışmalar, yasaklar | `docs/architecture.md` |
| Sözlük ve iş kuralları (sipariş, kupon, iade) | `docs/domain.md` |
| Adlandırma, katman, hata, para | `docs/conventions.md` |
| Branch, commit, PR, squash, geri alma | `docs/git.md` |
| Test ve kabul kanıtı | `docs/testing.md` |
| Arayüz dilimleri, istemci, ekran durumları | `docs/frontend.md` |
| Yeni spec | `specs/TEMPLATE.md` |
| Bitmiş spec | `specs/done/` |
| Roller ve şapka | `docs/roles/` |
| Sorun protokolleri (AP) | `docs/ap.md` |

## Çalışma disiplini

Roller: docs/roles/ — oturum açılışında rolünü üstlen.
Sorun protokolleri: docs/ap.md — AP kodlarının çözümü.

Kuralı ikinci bir dosyaya kopyalama. Uygularken ilgili belgeye işaret et.

Spec dosyası yoksa implementasyon yok. Spec taslağı öneri ve gerekçeyle Takım Yöneticisi'ne gelir. Şablonun kendisi spec sayılmaz.

Belge ile kod çelişirse sessizce biri lehine karar verme. Çelişkiyi öneri ve gerekçeyle Takım Yöneticisi'ne getir.

Commit mesajını ekip üyesi yazar. Commit, İnsan Yöneticisi onayından sonra atılır. Ayrıntı `docs/git.md`.
