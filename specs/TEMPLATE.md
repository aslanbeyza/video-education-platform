# SPEC NNNN — başlık

Bu dosya şablondur. Kopyalanıp `specs/NNNN-kisa-ad.md` olur. Şablonun kendisi spec sayılmaz ve dal açmaz. Bitince dosya `specs/done/` altına taşınır.

İş dili `docs/domain.md`. Sınır `docs/architecture.md`. Dal ve commit `docs/git.md`.

## Intent

Bu feature'ı kim, neden istiyor. Başarı neye benziyor. Üç ile beş cümle. İş dilinde. Modül adı, tablo ve endpoint yazılmaz.

## Requirements

- Ne değişir. Her madde tek davranış söyler.

## Constraints

- Uyulacak sınır. Kapsam dışı olanlar da burada durur.
- Para ve yüzde `decimal`dır. Endpoint minimal API'dir. Ayrıntı `docs/conventions.md`.

## Context

İlgili modül, komşu sözleşme ve mevcut davranış. Karar gerekiyorsa seçenek, öneri ve gerekçe birlikte yazılır. Onaysız uygulanmaz. Kural `AGENTS.md`.

## Acceptance Criteria

Her satır tek başına test edilebilir. Bir satır iki davranış birden söylemez.

- AC1: …
- AC2: …

## Definition of Done

- Her AC, `docs/testing.md` ad desenindeki bir teste bağlı.
- Arayüze değen her AC'nin ekran görüntüsü PR'da.
- Değişen kritik akışın smoke sonucu PR'da.
- Etkilenen `docs/domain.md` veya `docs/architecture.md` güncel.
- PR, `docs/git.md` şablonunu doldurmuş ve pipeline yeşil.
- Scorecard dolu. Dosya ancak ondan sonra `specs/done/` altına taşınır.

### SCORECARD

Beş satır boş kalmaz. Sayı yoksa `0`. Bulgu yoksa `yok`.

- Spec revizyon sayısı:
- Sayısal düzeltme turu sayısı:
- Bulgu geçmişi / görülen ekran:
- Regresyon sayısı:
- Kaçıncı hata:
