# Git

Spec'siz branch açılmaz. Spec'siz feature'a başlanmaz. Şablon `specs/TEMPLATE.md`. Spec dosyası `specs/NNNN-kisa-ad.md` olarak durmadan dal açılmaz. Şablonun kendisi spec sayılmaz.

## Branch

Dal adı `feature/<spec-no>-<ad>` biçimindedir.

- `spec-no` dört hanelidir ve spec dosyasıyla aynıdır: `0001`.
- `ad` kısa, kebab-case, spec başlığındandır: `feature/0001-sayfalama`.
- Dilim başına ayrı dal açılmaz. Dilim, aynı spec dalındaki commit ile ayrılır.
- Bitmiş spec `specs/done/` altına taşınınca dal kapanmış olur. Yeni iş yeni spec ve yeni dal ister.

## Commit

Conventional Commits. Konu düz Türkçe cümledir ve plan atfı taşır.

```
feat(catalog): sayfalama endpoint'i [plan 0001/3]
```

- Tür: `feat`, `fix`, `docs`, `test`, `refactor`, `chore`.
- Kapsam: modülün kod adı, küçük harf. `catalog`, `pricing`, `ordering`, `payments`, `enrollment`, `learning`, `reviews`, `settlements`, `notifications`, `identity`, `media`, `discovery`, `host`, `client`.
- `[plan NNNN/S]`: spec numarası ve dilim. Dilim numarası spec'teki uygulanabilir sıra ile aynıdır.
- Gövde, konu yetmiyorsa nedeni anlatır. Gövde kural metni kopyalamaz.

Ekip üyesi, ajan dahil, aynı biçimi kullanır. Mesajı üye yazar. Commit, İnsan Yöneticisi mesajı onayladıktan sonra atılır.

## Yasaklar

- `main` dalına doğrudan commit atılmaz. Her iş PR ile gelir.
- Force push yoktur. `--force` ve `--force-with-lease` dahildir.
- Geçmiş silinmez ve yeniden yazılmaz. `reset --hard` ile paylaşılan geçmişin geri alınması, `filter-branch`, `filter-repo` ve paylaşılmış commit'i yok eden rebase yoktur.
- Geri alma revert ile yapılır. Düzeltme yeni commit'tir.
- Spec numarası taşımayan dal ve plan atfı taşımayan commit açılmaz.

## Pull request

PR, squash-merge ile birleşir. Birleştirme commit'i Conventional Commits konusunu korur: konuda spec numarası, gövdede daldaki `[plan NNNN/S]` dilimleri.

Pipeline yeşil olmadan birleştirme yoktur. Pipeline en az lint ve build içerir. Kabul kriteri testleri de yeşildir. Komutların yeri `docs/testing.md` ve `docs/frontend.md`.

PR gövdesi şu şablonu doldurur:

```
## Spec
NNNN — başlık. Dosya: specs/NNNN-kisa-ad.md

## Neden
İş dilinde, spec'in Intent'inden. En fazla bir paragraf.

## Kabul
- [ ] AC1 — test adı
- [ ] AC2 — test adı

## Kanıt
- Arayüz kriteri varsa ekran görüntüsü
- Kritik akışa değiyorsa smoke sonucu

## Scorecard
Spec'teki beş satırın güncel hali
```

Boş şablonla PR açılmaz. Kriter ile test adı eşleşmeden "test edildi" işaretlenmez.
