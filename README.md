# Spam — mini-app

Kurulumsuz, tek dosyalık masaüstü yardımcı uygulaması. `.NET Framework 4.x` yüklü her Windows'ta doğrudan çalışır; kurulum gerektirmez.

## Kullanım

`Spam.exe` dosyasını çift tıkla. Görev Yöneticisi'nde işlem adı **`Spam`** olarak görünür.

- **START** (yeşil): gönderimi başlatır, **STOP** (kırmızı) olur.
- **metin** (butondan hemen sonra): yazılacak metin (varsayılan `Spam`).
- **ms**: her gönderimden önce panoya kopyalayıp `Ctrl+V` yaptıktan sonra beklenecek süre (varsayılan `3000`).
- **kere**: metnin kaç kez tekrarlanacağı (varsayılan `1`). Örn `2` → `Spam Spam`.

Akış: panoya metin (kere kadar, aralarında boşluk) yaz → `Ctrl+V` → `ms` kadar bekle → `Enter`.

Renkler sistem temasını (light/dark) algılayıp ona göre ayarlanır. Textbox'lara tıklayıp doğrudan düzenleyebilirsin; değişiklikler çalışırken anında geçerli olur, kaydetme gerekmez. `ms` ve `kere` kutularına yalnızca sayı yazılabilir (harfler sessizce engellenir).

## Yeniden derleme

`build.bat` dosyasını çalıştır. Sistemdeki `csc.exe` (C# 5) kullanılır; ek bağımlılık yoktur.

```
build.bat
```

## Dosyalar

| Dosya | Açıklama |
|---|---|
| `Spam.exe` | Çalıştırılabilir (ikon gömülü) |
| `Spam.cs` | Kaynak kod |
| `Spam.ico` | Uygulama ikonu (exe'ye gömülür) |
| `build.bat` | Derleme betiği |

## Sahip

**Tarık Eler** — [github.com/tarikelertarnak](https://github.com/tarikelertarnak)
