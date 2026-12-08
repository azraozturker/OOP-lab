# OOP Lab - Akilli Ev Simulatoru

- `lab-hafta-1.cs`: Cihaz ekleme, listeleme, acma ve kapatma
- `lab-hafta-2.cs`: Soyut `Cihaz` sinifi, `Lamba`, `Klima`, `GuvenlikSistemi` ve cihaz ayarlama
- `lab-hafta-3.cs`: `CihazYoneticisi` ve bildirim sistemi

## Hafta 3 Sorulari

### CihazYoneticisi neden olusturuldu?
Hafta 2'de `Program` sinifi hem menuyu yonetiyor hem de cihaz listesini tutup cihaz arama, acma, kapatma ve ayarlama islerini yapiyordu. Bu isleri `CihazYoneticisi` sinifina tasidim. Boylece `Program` sadece menuyle ilgileniyor, cihazlarla ilgili isler tek bir yerde toplaniyor ve her sinifin tek bir sorumlulugu oluyor.

### CihazYoneticisi neden dogrudan KonsolBildirimServisine bagli degildir?
`CihazYoneticisi` sadece `IBildirimServisi` arayuzunu taniyor, `KonsolBildirimServisi` sinifini bilmiyor. Bildirim yontemi ileride SMS gibi baska bir sinifla degistirilmek istenirse, o sinif `IBildirimServisi`'ni uygulamasi yeterli. `CihazYoneticisi` sinifinda hicbir degisiklik yapmak gerekmiyor.

### Bildirim servisi neden constructor uzerinden verilmektedir?
Eger `CihazYoneticisi` servisi kendi icinde `new KonsolBildirimServisi()` ile olustursaydi, o sinifa baglanmis olurdu ve degistirmek icin yoneticinin kodunu duzenlemek gerekirdi. Constructor uzerinden disaridan verilince hangi servisin kullanilacagina `Main` karar veriyor. Ayrica farkli bir servis vererek sistemi kolayca test etmek veya degistirmek mumkun oluyor.

### Kullanilan SOLID prensipleri nelerdir? Kullanim amaclari nedir?
- **S - Tek Sorumluluk (Single Responsibility):** `Program` menuyu, `CihazYoneticisi` cihaz islerini, `KonsolBildirimServisi` bildirim yazdirmayi, cihaz siniflari sadece kendi durumunu yonetiyor. Amac: Her sinifin degisme sebebini tek tutmak.
- **O - Acik/Kapali (Open/Closed):** Yeni bir bildirim servisi (ornegin SMS) `IBildirimServisi` uygulanarak eklenebiliyor, `CihazYoneticisi` degismiyor. Amac: Sistemi mevcut kodu bozmadan genisletmek.
- **L - Liskov Yerine Gecme (Liskov Substitution):** `Lamba`, `Klima` ve `GuvenlikSistemi` her yerde `Cihaz` yerine kullanilabiliyor (listede, acma ve kapatmada). Amac: Alt siniflarin ust sinif gibi guvenle kullanilmasi.
- **I - Arayuz Ayirma (Interface Segregation):** Ayar yapma `IAyarlanabilir` arayuzune ayrildi, yalnizca `Lamba` ve `Klima` uyguluyor. `GuvenlikSistemi` kullanmadigi ayar metodunu uygulamak zorunda kalmiyor. `IBildirimServisi` de tek metotlu kucuk bir arayuz. Amac: Siniflari kullanmadiklari metotlara bagimli etmemek.
- **D - Bagimlilik Tersine Cevirme (Dependency Inversion):** `CihazYoneticisi` somut `KonsolBildirimServisi` yerine `IBildirimServisi` soyutlamasina bagli ve servis constructor ile veriliyor. Amac: Ust seviye siniflarin detaylara degil soyutlamalara bagimli olmasi.
