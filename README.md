# Flappy Bird

**Ders:** YMH219
**Öğrenci:** Meryem Abdurrahman
**Numara:** 250541605

## Proje Hakkında
Windows Forms ile geliştirilmiş, Flappy Bird tarzında bir masaüstü oyunudur. Oyuncu Boşluk tuşuyla kuşu zıplatır ve borulara çarpmadan aralarından geçmeye çalışır.

## Nasıl Oynanır?
- **Başla** butonuna veya **Boşluk** tuşuna basarak oyunu başlatın.
- **Boşluk** tuşu ile kuşu zıplatın.
- Her geçilen boru **1 puan** kazandırır.
- Kuş bir boruya, zemine veya tavana çarparsa oyun biter.

## Özellikler
- Timer ile oyun döngüsü (saniyede 50 kare)
- Yerçekimi ve zıplama fiziği
- Rastgele yükseklikte oluşan borular
- Dikdörtgen çarpışma kontrolü
- Puan arttıkça hızlanan oyun (zorluk artışı)
- Başlangıç ve Oyun Bitti ekranları
- En iyi skorun dosyaya kaydedilmesi (try-catch ile hata yönetimi)
- Hıza göre eğilen kuş çizimi

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms (GDI+ ile çizim)

## Çalıştırma
1. Projeyi Visual Studio ile açın.
2. F5 tuşuna basarak çalıştırın.

## Ekran Görüntüleri
![Oyun ekranı](screenshots/ekran1.png)
![Oyun bitti ekranı](screenshots/ekran2.png)

## Bilinen Sınırlamalar
- Pencere boyutu sabittir.
- Ses efekti yoktur.