# 🌐 Çok Dilli Sözlük ve Çeviri Uygulaması

Nesne Tabanlı Programlama (YMH219) dersi kapsamında geliştirilen, web API kullanarak farklı diller arasında çeviri yapan bir Windows Forms uygulamasıdır.

## 🎯 Projenin Amacı

Kullanıcının girdiği metni seçilen hedef dile çevirmek, web servisleriyle iletişim kurmak ve asenkron programlama ile arayüzün donmasını önlemektir.

## 🛠️ Kullanılan Teknolojiler

- C#
- .NET 10
- Windows Forms
- Visual Studio Community 2026
- MyMemory Translation API
- HttpClient
- System.Text.Json
- Async/Await
- Git ve GitHub

Ek bir NuGet paketi kullanılmamıştır.

## ✨ Uygulamanın Özellikleri

- 10 farklı dil arasında çeviri yapabilme
- Kaynak ve hedef dil seçimi
- Asenkron API istekleri
- Kaynak ve hedef dilleri değiştirme
- Çeviri sonucunu panoya kopyalama
- Metin alanlarını temizleme
- Çeviri geçmişini listeleme
- Çeviri geçmişini TXT dosyasına kaydetme
- Boş metin ve aynı dil seçimi kontrolü
- İnternet bağlantısı ve servis hatalarının yönetimi
- İşlem durumunun kullanıcıya bildirilmesi

## 📂 Proje Yapısı

| Dosya | Açıklama |
|---|---|
| Program.cs | Uygulamanın başlangıç noktası |
| Form1.cs | Arayüz ve kullanıcı işlemleri |
| Form1.Designer.cs | Windows Forms bileşenleri |
| CeviriServisi.cs | API bağlantısı ve JSON çözümleme |
| screenshots/ | Uygulama ekran görüntüleri |
| README.md | Proje dokümantasyonu |

## 🚀 Kurulum ve Çalıştırma

1. GitHub deposunu bilgisayarınıza indirin veya klonlayın.
2. Projeyi Visual Studio ile açın.
3. .NET 10 SDK'nın yüklü olduğundan emin olun.
4. F5 tuşuna basarak uygulamayı çalıştırın.
5. Kaynak ve hedef dili seçin.
6. Çevirmek istediğiniz metni girin.
7. Çevir butonuna basın.

API anahtarı gerekmemektedir.

## 📸 Ekran Görüntüleri

### 1. Başarılı Çeviri İşlemi

![Başarılı Çeviri](YMH219-Translator/screenshots/01-basarili-ceviri.png)

### 2. İnternet Bağlantısı Hatası

![Bağlantı Hatası](YMH219-Translator/screenshots/02-baglanti-hatasi.png)

## ⚠️ Bilinen Sınırlamalar

- Uygulamanın çalışması için internet bağlantısı gereklidir.
- MyMemory API ücretsiz kullanım sınırlarına sahiptir.
- Tek bir çeviri isteğinde metin 500 baytı geçmemelidir.
- Çeviri kalitesi kullanılan API'ye bağlıdır.
- Çeviri geçmişi uygulama kapatıldığında silinir ancak TXT dosyası olarak kaydedilebilir.

## 📚 Kazanımlar

Bu proje sayesinde HttpClient ile API kullanımı, JSON verilerinin çözümlenmesi, async/await yapısı, hata yönetimi ve dosya işlemleri konularında uygulama yapıldı.

## 👩‍💻 Geliştirici

- **Ad Soyad:** CEMİLE AKAY
- **Öğrenci Numarası:** 250541099
- **Ders:** YMH219 - Nesne Tabanlı Programlama

---

Bu proje eğitim amacıyla geliştirilmiştir.
