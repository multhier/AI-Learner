# Gök Kılıcı — Tıkla ve Fethet

Türkçe, özgün bir piksel sanat **idle / clicker RPG**. Ekrana dokunarak şövalyenle canavarlara ve bosslara saldır, altınla kılıcını ve yoldaşlarını geliştir, yetenekleri kullan, Yükseliş ile Ruh Taşı toplayıp eserler uyandır.

## Çalıştırma
ES modülleri kullandığı için bir yerel sunucu gerekir:

```bash
cd game && python3 -m http.server 8000
# http://localhost:8000
```

## Kontroller
- Dokun / tıkla / `Boşluk`: saldırı
- `1`–`5`: yetenekler

## Sistemler
- 10 düşman + süreli boss ile aşamalar, başarısız boss'ta "meydan oku" döngüsü
- 7 biyom (her 5 aşamada bir), her biri kendi hava efektiyle
- Kılıç geliştirme, 8 yoldaş (her biri kendi mermisini atar), Sv 10/25/50/100 güç eşikleri
- 5 yetenek: Yıldırım Hükmü, Ruh Fırtınası, Savaş Narası, Altın Bereketi, Kader Gözü
- Kritik vuruş, kombo sayacı, başarımlar, çevrimdışı kazanç, otomatik kayıt (localStorage)
- Yükseliş (aşama 25+) → Ruh Taşı → 6 kalıcı eser

## Efektler
Tüm piksel efektler [pixelfx](https://github.com/patch-gg/pixelfx) (MIT) ile koddan çizilir; `pixelfx/` klasöründe lisans ve notlar bulunur. Canavar sprite'ları ve biyom arka planları bu proje için özgün olarak çizildi (`js/sprites.js`).
