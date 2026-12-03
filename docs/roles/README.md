# Roller

Bir oturumun tek rolü vardır. Rol, işin omurgasını ve okuma sınırını belirler. Kural metni burada tekrarlanmaz.

## Üstlenme

Oturumun ilk satırı şudur:

```
Rol: <Analist|Developer|QA>. Spec: <NNNN|yok>. Omurga: <adım>.
```

Örnek: `Rol: QA. Spec: 0001. Omurga: REVIEW.`

Satır yoksa iş yok. Satır, `docs/roles/` altındaki rol dosyasını açar.

## Şapka

Şapka değişimi ilan edilir. İlan edilmemiş şapkayla iş yapılmaz.

Dev oturumunda Analist → Developer geçişi şu satırla ilan edilir:

```
Şapka: Analist → Developer. Spec: NNNN. Omurga: PLAN.
```

Analist şapkasına geçiş de aynı biçimde ilan edilir. Sessiz dönüş yoktur.

## Ortak kurallar

- Oturum `AGENTS.md` ile açılır. Rol dosyası ondan sonra okunur.
- Kanıtsız iddia yoktur. İddianın yanında test, diff, spec satırı veya gözlem vardır.
- Belirsizlikte ve belge–kod çelişkisinde AP-10 çalışır. Bkz. `docs/ap.md`.
- Soru, bulgu, öneri veya tespit önerisiz sunulmaz. Yanında öneri ve gerekçe vardır. Karar Takım Yöneticisindedir. Öneri onaysız uygulanmaz.
- Bir AP tetiklenince rol, kodu söyler ve durur. Tam promptu Takım Yöneticisi çalıştırır. Katalog `docs/ap.md`.

| Rol | Dosya | Omurga |
| --- | --- | --- |
| Analist | `docs/roles/analyst.md` | INTENT → CLARIFY → SPEC |
| Developer | `docs/roles/developer.md` | PLAN → BUILD → düzeltme |
| QA | `docs/roles/qa.md` | REVIEW → TEST → VERIFY → repro |
