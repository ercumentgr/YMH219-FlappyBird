# Gökyüzü Geçidi

Kuşu hareketli engellerin arasından geçirerek puan topladığınız bir masaüstü oyunu.

## Teknolojiler

C# 12, .NET 8, Windows Forms, GDI+ ve Windows Forms Timer.

## Kurulum ve çalıştırma

Windows x64 ve .NET 8 SDK gerekir. Visual Studio 2022 kullanıyorsanız **.NET masaüstü geliştirme** iş yükünü yükleyip `FlappyBird.csproj` dosyasını açın ve F5 tuşuna basın. Terminalde proje klasöründen şu komutu çalıştırabilirsiniz.

```powershell
dotnet run --project FlappyBird.csproj
```

## Temel özellikler ve deneme

1. Başlamak ve kanat çırpmak için **Boşluk** veya **Yukarı Ok** tuşuna basın.
2. Kuş, tuşa tekrar basmadığınızda yer çekimiyle aşağı iner. Sağa yerleştirilen iki engel çifti sola hareket eder.
3. Her geçilen engel bir puan getirir ve oyun hızı kademeli olarak artar. Çarpışmada oyun durur ve Game Over görünür.
4. **Yeni Oyun** ile skor ve engeller başlangıç durumuna döner.

## Ekran görüntüleri

Başlangıç ekranı

![Başlangıç ekranı](docs/01.png)

Çarpışma sonrası Game Over

![Çarpışma sonrası Game Over](docs/02.png)

## Sınırlamalar ve geliştirme notları

Çizimler uygulamanın kaynak kodunda üretilir. Skor oturum boyunca tutulur. `Flight.cs` hareket, yer çekimi, çarpışma ve skor kurallarını yönetir.

## Öğrenci

Ercüment GÜR · 220542007
