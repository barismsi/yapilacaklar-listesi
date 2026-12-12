<img src="docs/liste.svg" width="100%" alt="Yapılacaklar Listesi · C# ve .NET 10" />

**Türkçe** · [English](README.en.md) &nbsp; / &nbsp; [Kaynak kodu](Program.cs)

İlk C# projem. Konsoldan görev ekleyebilir, görevlerini numaralı bir listede görebilir ve bitirdiklerini işaretleyebilirsin.

> Görevler bellekte tutulur. Programı kapattığında liste silinir.

## Çalıştırma

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) kuruluysa terminalde şu komutları çalıştır.

```sh
git clone https://github.com/barismsi/yapilacaklar-listesi.git
cd yapilacaklar-listesi
dotnet run
```

Projeyi ZIP olarak indirdiysen klasörü açıp `YapilacaklarListesi.csproj` dosyasının bulunduğu dizinde `dotnet run` yazman yeterli.

## İlk deneme

| Seçim | Ne yapar? | Örnek giriş |
| --- | --- | --- |
| `1` | Yeni görev ekler | İlk sahneyi hazırla |
| `1` | İkinci görevi ekler | Işıkları ayarla |
| `3` | Numarasını girdiğin görevi tamamlar | `1` |
| `2` | Listeyi gösterir | |
| `0` | Programı kapatır | |

Dördüncü adımda şu iki satırı görürsün.

```text
1. İlk sahneyi hazırla (tamamlandı)
2. Işıkları ayarla
```

Görev numarası yerine `abc` veya listede olmayan `9` değerini girersen program `Geçersiz numara!` yazar ve menüye döner.

## Bu projede öğrendiklerim

- **Sınıf ve kurucu metot** — Her `Gorev` nesnesi bir ad ve başlangıçta `false` olan bir tamamlanma bilgisi taşıyor.
- **Liste ve indeks** — Kullanıcı ilk görev için `1` yazıyor. `List<Gorev>` içinde bu göreve `gorevler[no - 1]` ile ulaşıyorum.
- **Döngüler** — `while` menüyü açık tutuyor. `for` her görev için `Yazdir` metodunu çağırıyor.
- **Hata yönetimi** — `try / catch`, geçersiz numara girildiğinde uygulamanın çalışmaya devam etmesini sağlıyor.

[Program.cs](Program.cs) &nbsp; · &nbsp; [Proje ayarları](YapilacaklarListesi.csproj) &nbsp; · &nbsp; [Profil](https://github.com/barismsi)
