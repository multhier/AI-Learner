# SpriteLab

![SpriteLab](docs/screenshot.png)

Bir karakter ya da eşya görselinden, tarayıcıda sprite sheet üreten web uygulaması.
Görsel hiçbir sunucuya gönderilmez; arka plan temizleme ve tüm kareler istemcide çizilir.

## Çalıştırma

```bash
npm install
npm run dev      # http://localhost:5173
npm test         # prompt ayrıştırıcı testleri
npm run build    # dist/ klasörüne statik site
```

## Kullanım

1. Görseli sürükle-bırak, yapıştır (Ctrl+V) ya da "Görsel yükle" ile seç.
2. Prompt kutusuna yaz ve Enter'a bas, **Run** düğmesine tıkla ya da alttaki animasyon simgelerinden birine tıkla.
3. Sonucu PNG / WebP sprite sheet, animasyon başına GIF veya JSON (TexturePacker biçimi, Phaser/Pixi/Unity) olarak indir.

Komut listesi için prompt kutusuna `/` yaz.

### Prompt söz dizimi (Türkçe veya İngilizce)

| Ne | Örnek |
|---|---|
| Animasyon (birden çok olabilir, her biri ayrı satır) | `run`, `koş`, `walk`/`yürü`, `idle`/`bekle`, `jump`/`zıpla`, `attack`/`saldır`, `hurt`/`hasar`, `death`/`ölüm`, `spin`/`dön`, `float`/`süzül`, `pulse`/`parla` |
| Kare sayısı | `8 frames`, `6 kare`, `frames: 12` |
| Kare boyutu | `128x128`, `64×96`, `size 64`, `genişlik 96 yükseklik 64` |
| Kalite | `quality 90`, `kalite %80`, `%70`, `kalite yüksek` (düşük/orta/yüksek/ultra) |
| Hız | `12 fps`, `hız 10` |
| Ölçek | `scale 2`, `2x`, `ölçek 3` |
| Düzen | `cols 4`, `sütun 4`, `strip`/`şerit`, `padding 2` |
| Stil | `pixel 3`, `left`/`sola`, `no shadow`/`gölgesiz`, `hafif`/`güçlü`, `intensity 140` |
| Arka plan | `arka planı koru` / `keep bg` |
| Biçim | `png`, `webp`, `gif` |

Örnek: `koş 8 kare 128x128 kalite yüksek 14 fps pixel 2 cols 4`

Sağdaki ayar panelinde yapılan her değişiklik prompta yazılır, yani prompt her zaman tam tarifi içerir.

## Nasıl çalışır

- `src/engine/promptParser.js` — serbest metni ayarlara çevirir.
- `src/engine/spriteEngine.js` — köşelerden flood-fill ile arka planı siler, kırpar, sonra her kare için poz hesaplar
  (zıplama, eğilme, squash & stretch) ve görseli bantlar halinde çizerek bacakları zıt yönde salındırır.
- `src/engine/exporters.js` — PNG/WebP, şeffaf GIF (gifenc) ve JSON dışa aktarma.

Hareketler tek bir görselin deformasyonuyla üretilir; gerçek kare-kare yeni çizim (ör. yapay zekâ ile) için
`buildSpriteSheet` yerine bir görüntü üretim API'si bağlanabilir.
