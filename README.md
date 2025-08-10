# 🛫 ASP.NET Core Middleware & Custom Route Handler Demo

Bu proje, **ASP.NET Core** üzerinde **Middleware Pipeline** yapısını ve **Custom Route Handler** kullanımını basit ama etkili bir örnek ile göstermektedir.
Senaryo, bir **havalimanı güvenlik sistemi** üzerinden modellenmiştir.


## 🎯 Amaç

Bu proje, **Custom Route Handler** ve **Middleware Pipeline** yapısını ele alan ve birlikte nasıl çalışabileceğini öğrenmek için oluşturulmuş basit bir örnektir.

---

## 📌 Özellikler
- **Custom Route Handler:** Özel VIP girişi için doğrudan bir doğrulama mekanizması sunar.
- **Middleware Zinciri:** Normal yolcular için adım adım bir kontrol süreci oluşturur.
- **Dinamik Doğrulama:** Query parametreleri aracılığıyla kontrol süreçlerini dinamik olarak yönetir.
- **MapFallback:** Tanımlanmamış tüm rotalar için genel bir yönlendirme sağlar.

---

## ⚙️ Çalışma Mantığı

### 1️⃣ VIP Route Handler
- **Rota:** /vip?code=SECRET123 → VIP giriş başarılı  
- **İşlev:** Bu rota, doğrudan kendi içinde doğrulama yapar ve başarılı olursa VIP girişi onaylar. Başka hiçbir middleware'i çalıştırmaz.
- **Kural:** Doğru bir code parametresi (SECRET123) olmadan yapılan istekler 400 veya 403 hatasıyla reddedilir.

### 2️⃣ Regular Pipeline
- **/regular?passport=true&dangerousItem=false&restrictedItem=false** → Tüm kontrollerden geçer

### 🛠 Kullanılan Middleware'ler
Middleware sırasıyla çalışır:
 
1.  **Güvenlik Kontrolü (`SecurityCheckMiddleware`)**
    * **Kural:** `dangerousItem` parametresi `true` ise işlem durdurulur.
    * **Hata Mesajı:** "Yasaklı eşya tespit edildi! Uçağa binemezsiniz."

2.  **Pasaport Kontrolü (`PassportControlMiddleware`)**
    * **Kural:** `passport` parametresi `false` ise veya eksikse işlem iptal edilir.
    * **Hata Mesajı:** "Geçerli bir pasaportunuz yok. İşlem iptal edildi."

3.  **Gümrük Kontrolü (`CustomsCheckMiddleware`)**
    * **Kural:** `restrictedItem` parametresi `true` ise işlem durdurulur.
    * **Hata Mesajı:** "Yasaklı ürün beyan edildi! Uçağa binemezsiniz."

4.  **Uçağa Biniş Onayı (`BoardingMiddleware`)**
    * **Kural:** Tüm önceki kontroller başarılı bir şekilde tamamlanırsa.
    * **Başarı Mesajı:** "Tüm kontrollerden geçtiniz. Uçağa binişiniz onaylandı."
- Parametrelerde hata varsa süreç durur.

--- 

### 3️⃣ Fallback
- **İşlev:** Tanımlanmayan tüm URL'ler, kullanıcıya özel bir mesaj gösteren MapFallback ile yönlendirilir.

---

🔍 Örnek İstekler
| İstek | Açıklama |
|------------|----------|
| GET /vip?code=SECRET123 | 💎 VIP Girişi başarılı |
| GET /vip | ❌ VIP kodu gerekli |
| GET /regular?passport=true | ✅ Pasaport Mevcut |
| GET /regular?passport=false | 🚫 Pasaport geçersiz |
| GET /regular?passport=true&dangerousItem=true | 🚫 Yasaklı eşya tespit edildi! |
| GET /regular?passport=true&restrictedItem=true | 🚫 Yasaklı ürün beyan edildi! |
| GET /regular?passport=true&dangerousItem=false&restrictedItem=false | ✅ Tüm kontrollerden geçti |
| GET /anything  | ❌ Geçersiz giriş noktası |
