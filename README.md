# Spam — mini-app

Kurulumsuz, tek dosyalık masaüstü yardımcı uygulaması. `.NET Framework 4.x` yüklü her Windows'ta doğrudan çalışır; kurulum gerektirmez.

## Kullanım

`Spam.exe` dosyasını çift tıkla. Görev Yöneticisi'nde işlem adı **`Spam`** olarak görünür.

- **START** (yeşil): gönderimi başlatır, **STOP** (kırmızı) olur.
- **ms**: her gönderimden önce panoya kopyalayıp `Ctrl+V` yaptıktan sonra beklenecek süre (varsayılan `3000`).
- **kere**: kaç kez gönderileceği (varsayılan `1`). Sayı bitince otomatik STOP olur.

Akış: panoya `Spam Spam` yaz → `Ctrl+V` → `ms` kadar bekle → `Enter`.

Renkler sistem temasından alınır. Textbox'lara tıklayıp doğrudan düzenleyebilirsin.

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
