# YMH219 - Not Defteri Uygulamasi (Nexus Notes Studio)

## Proje Aciklamasi
Bu proje, YMH 219 - Nesne Tabanli Programlama dersi kapsaminda gelistirilmis; notlarin nesne tabanli yapida yonetilmesini, zengin metin bicimlendirmeleriyle birlikte JSON formatinda serilestirilerek (System.Text.Json) kalici olarak saklanmasini ve .txt olarak disa aktarilmasini saglayan bir C# Windows Forms uygulamasidir.

## Kullanilan Teknolojiler ve Kavramlar
- Dil & Platform: C# / .NET Windows Forms
- Dosya Islemleri (File I/O): System.IO (StreamReader, StreamWriter, File)
- Serilestirme (Serialization): System.Text.Json (JsonSerializer ile kalici veri saklama)
- Veri Modeli & Koleksiyonlar: Not sinifi ve List<Not> koleksiyonu uzerinde LINQ ile arama/filtreleme
- Hata Yonetimi: Eksik veya bozuk JSON dosyalarini tespit edip yedekleyen (JsonException) try-catch bloklari

## Kurulum ve Calistirma Adimlari
1. Repoyu bilgisayariniza klonlayin: git clone https://github.com/Avsin-Pelin-Bilgic/YMH219-NotepadApp.git
2. YMH219-NotepadApp.slnx dosyasini Visual Studio ile acin.
3. Herhangi bir harici NuGet paketi gerektirmez (.NET yerlesik kutuphaneleri kullanilir).
4. F5 tusuna basarak uygulamayi baslatin.

## Uygulamanin Temel Ozellikleri
- Baslik, kategori ve zengin metin iceriginden olusan notlari olusturma, listeleme, guncelleme ve silme
- RichTextBox arac cubugu ile secili metinleri Kalin (B), Italik (I), Alti Cizili (U) yapma ve yazi boyutunu degistirme
- Her islemden sonra notlari ve RTF bicimlendirmelerini otomatik olarak JSON dosyasina serilestirme ve uygulama acilisinda geri yukleme
- Olusturma ve son guncelleme tarihlerinin otomatik takibi
- Baslik, icerik ve kategori bazinda canli arama/filtreleme
- Secili notu duz metin (.txt) formatinda disa aktarma
- Bozuk JSON dosyasi durumunda mevcut dosyayi .bak olarak yedekleyip uygulamayi cokmeden kurtarma

## Ekran Goruntuleri
![Not Ekleme, Zengin Metin Bicimlendirme ve JSON Kayit Arayuzu](screenshots/ekran1.png)
![Arama Filtreleme ve TXT Disa Aktarma](screenshots/ekran2.png)

## Bilinen Sinirlamalar / Gelistirme Notlari
- Veriler uygulamanin calistigi dizindeki notlar_veritabani.json dosyasinda tutulur. Ilerleyen surumlerde sifreli not saklama veya bulut senkronizasyonu eklenebilir.

## Gelistirici Bilgileri
- Ad Soyad: Avsin Pelin Bilgic
- Ogrenci No: 250541067
