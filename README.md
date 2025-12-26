
# 🍽️ ApiProjeKampi - Restoran Yönetim Sistemi


Projeyi beğenip, geliştirmek isteyen eğitimin orjinal reposuna şuradan ulaşabilir:       
## Eğitmen Murat YÜCEDAĞ       
[https://github.com/MuratYucedag/ApiProjeKampi/tree/master](https://github.com/MuratYucedag/ApiProjeKampi/tree/master)       
     
[Youtube Eğitim Linki](https://www.youtube.com/watch?v=P5BnTyLEz80&list=PLKnjBHu2xXNOzMUJ4I57MgWUKCzyZMH03)
---

![Api Görseli](gitImages/api/003.png)
*(Api Görseli)*     
     
![Api Görseli Şefler](gitImages/api/001.png)
*(Api Görseli Şefler)*     
      
![Api Görseli Şefler](gitImages/009.png)
*(UI Görseli Şefler)*      
       

       
## 📖 Genel Bakış
**ApiProjeKampi**, modern web teknolojileri kullanılarak geliştirilmiş kapsamlı bir restoran yönetim sistemidir. **.NET 9** altyapısı üzerine inşa edilen proje, **Api Eğitimi İçin** HTTP isteklerine uygun olarak tasarlanmıştır.

Bu proje, restoranların menülerini, rezervasyonlarını, müşteri geri bildirimlerini ve hizmetlerini yönetmelerini sağlayan güçlü bir **RESTful API** ve bu API'yi tüketen kullanıcı dostu bir **Web UI** (MVC) içerir. Ayrıca **Yapay Zeka (AI)** entegrasyonu ile yenilikçi özellikler sunar.         
         
Herhangi bir güvenlik servisi barındırmadığı için gerçek projelerde kullanılamaz.       
Kullanılan temalar lisansa tabi olabilir.      

OpenApi, Hugging Face ve diğer ücretli api hizmetlerini kullanamadığım için internetsiz çalışan ufak modelleri kullandım ama burada istenilen sonuçları elde edemeyeceğim için eğitimdeki son dashboard'u oluşturmadım.     
      
Yapay zeka için ollama sunucusuna istek atmak gerek. Yanıtlar model olmadan işlemez!    
Detoxify ile gelen içeriklerin olumsuz(küfür) vb içeren mesajlarını ayıklamak için python sunucusu çalıştırmak gerek.     

---
## Detoxify kullanımı
Python yüklü değilse indirip, kuruyoruz.
[https://www.python.org/downloads/](https://www.python.org/downloads/)
      
Ardından ilgili kütüphaneleri kuruyoruz       
```bash
pip install fastapi 
```            
```bash
pip install detoxify 
```            
```bash
pip install pandas
```            
```bash
pip install uvicorn
```            
*(Bu kodlar gerekli kütüphaneleri yükler)*

### İlk çalıştırma sırasında modelleri indiriyor. Eğer modellerin indirmesi yarım kalırsa veya hata alırsanız C:\Users\KULLANICIADI\.cache\torch\hub\checkpoints içerisine ilk çalıştırma sırasında konsola yazan indirme linkini alıp oradan indirebilirsiniz. Örnek olması adına aşağıya bırakıyorum ama güncelleme sonrası linkleri değiştiği için muhtemelen linkler geçersiz olacaktır!
      
Model Linkleri       
https://github.com/unitaryai/detoxify/releases/download/v0.1-alpha/toxic_original-c1212f89.ckpt      
https://github.com/unitaryai/detoxify/releases/download/v0.3-alpha/toxic_debiased-c7548aa0.ckpt      
https://github.com/unitaryai/detoxify/releases/download/v0.4-alpha/multilingual_debiased-0b549669.ckpt     
        
```code
from detoxify import Detoxify

# each model takes in either a string or a list of strings

results = Detoxify('original').predict('example text')


results = Detoxify('unbiased').predict(['example text 1','example text 2'])

results = Detoxify('multilingual').predict(['example text','exemple de texte','texto de ejemplo','testo di esempio','texto de exemplo','örnek metin','пример текста'])

# to specify the device the model will be allocated on (defaults to cpu), accepts any torch.device input

# model = Detoxify('original', device='cuda')
model = Detoxify('original', device='cpu')

#print(results)

#input_text = ['example1', 'example2', 'example3']

# optional to display results nicely (will need to pip install pandas)

import pandas as pd

# print(pd.DataFrame(results).round(5))

print("--------------------")

#someResult = Detoxify('multilingual').predict(['BURAYA KÜFÜRLÜ VEYA OLUMSUZ MESAJLAR GELECEK', 'Günaydın, Güzel insan','Yarını göremeyeceksin şerefsiz salak','Yarını göremeyeceksin şerefsiz'])
someResult = Detoxify('multilingual').predict(['BURAYA KÜFÜRLÜ VEYA OLUMSUZ MESAJLAR GELECEK'])

print(someResult)
print("--------------------")

print(pd.DataFrame(someResult).round(5))
```
      
Her şey olması gerektiği gibi gittiyse kodları detoxifyDeneme.py gibi bir isimle oluşturup,     
python detoxifyDeneme.py komutu ile çalıştırabilirsiniz.

Yukarıdaki kodlar kütüphane sonrası deneme içindir. Proje içinde kullandığım yapı şu şekildedir.     
```code
from fastapi import FastAPI
from detoxify import Detoxify

app = FastAPI()

@app.get("/detoxify")
async def detoxify(text: str):   
    result = Detoxify('multilingual').predict([text])
    print(result['toxicity'])
    return {
        "Text": text,
        "ToxicityScore": result['toxicity']
    }    
```       
fastapinin çalışması için komutunu kullanıyoruz. Elbette ilgili klasöre cmd ile konumlanmış olmalıyız.
```bash
 // Projemde yer alan dosya şu şekilde çalıştırılır.
 fastapi dev DetoxifyServer.py
```    
![alt text](gitImages/Detoxify/001.png)
![alt text](gitImages/Detoxify/002.png)
![alt text](gitImages/Detoxify/003.png)

Eğitime devam ettiğiniz için bu aşamada zaten api isteklerini nasıl C# tarafında karşılayacağınızı öğrenmiş oluyorsunuz. Swagger dönen Json objesini gösteriyor. 

Detoxify sunucu tarafında çalışıyorken      
- \ApiProjeKampi\ApiProjeKampi.WebUI\Views\Shared\\_ContactFormPartial.cshtml        
Konumundaki form'u değiştirip     
asp-action="GetMessageFromPageWithoutDetoxify" 'dan     
asp-action="GetMessageFromPage" şeklinde değiştirirseniz mesajları kontrol eden bir yapıyı sağlarsınız.     



    
      


---

## ✨ Özellikler

### 🔙 Backend (API)
- **RESTful Mimari:** Standartlara uygun, ölçeklenebilir API uç noktaları.
- **CRUD İşlemleri:** Ürün, Kategori, Referans, Hizmet vb. varlıklar için tam yönetim.
- **AI Entegrasyonu:** Ollama veya OpenAI kullanılarak malzeme listesinden otomatik yemek tarifi oluşturma.
- **Resim Yönetimi:** Dosya yükleme, silme ve sunma işlemleri.
- **Swagger Dokümantasyonu:** API uç noktalarının kolayca test edilmesi ve görüntülenmesi.

### 🖥️ Frontend (Web UI)
- **Modern Arayüz:** Bootstrap tabanlı, responsive tasarım.
- **Admin Paneli:** Restoran yöneticileri için detaylı kontrol paneli.
- **Dinamik İçerik:** API'den çekilen verilerin anlık olarak arayüze yansıtılması.
- **Galeri Yönetimi:** Sürükle-bırak veya dosya seçimi ile görsel yükleme.

---

## 🛠️ Teknolojiler

| Alan | Teknoloji |
|---|---|
| **Framework** | .NET 9 (Core) |
| **Dil** | C# |
| **Veritabanı** | Microsoft SQL Server |
| **ORM** | Entity Framework Core (Code First) |
| **API** | ASP.NET Core Web API |
| **UI** | ASP.NET Core MVC / Razor Pages |
| **Frontend** | HTML5, CSS3, JavaScript, Bootstrap |
| **AI** | Ollama / OpenAI API |
| **Araçlar** | Scalar, Swagger, Postman, Git |

---

## 🚀 Kurulum Adımları

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin.

### 1. Projeyi Klonlayın
```bash
git clone https://github.com/kullaniciAdi/ApiProjeKampi.git
cd ApiProjeKampi
```

### 2. Veritabanı Ayarları
`ApiProjeKampi.WebApi` projesi içerisindeki `appsettings.json` dosyasını açın ve veritabanı bağlantı cümlenizi (Connection String) kendi sunucunuza göre düzenleyin.

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=ApiProjeKampiDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 3. Veritabanını Oluşturun (Migration)
Terminali açın ve `WebApi` dizinine giderek migration komutunu çalıştırın:

```bash
cd ApiProjeKampi.WebApi
dotnet ef database update
```        
Migrationı temiz oluşturmak isterseniz
```bash
cd ApiProjeKampi.WebApi
dotnet ef migrations add MIGRATIONADI
dotnet ef database update
```

### 4. Veritabanı verileri için Sql komutunu uygulayın
ApiYummyDbLastVersionJustData.sql isimli dosyadaki verileri uygulayın.
İster migration sonrası insert kısımlarını teker teker sql sorgusu ile ekleyin.
İsterseniz komut dosyası olarak çalıştırın.
*(sql dosyasında veritabanı adının connection string içerisinde Database ismi ile aynı verdiğinize dikkat ediniz.)*

### 5. Projeyi Çalıştırın
Hem API hem de WebUI projelerini ayağa kaldırmanız gerekmektedir. Visual Studio'da "Multiple Startup Projects" olarak ayarlayabilir veya terminalden ayrı ayrı çalıştırabilirsiniz.

**API için:**
```bash
cd ApiProjeKampi.WebApi
dotnet run
```
*(Genellikle https://localhost:7085 adresinde çalışır)*

**Web UI için:**
```bash
cd ApiProjeKampi.WebUI
dotnet run
```
*(Genellikle https://localhost:7158 vb. bir portta çalışır)*

---

## 🔌 API Kullanımı

API dökümantasyonuna ulaşmak için proje çalışırken tarayıcınızda şu adrese gidin:
`https://localhost:7085/scalar/v1`      
*(launchSettings.json içerisine  "launchUrl": "scalar/v1", ifadesi eklendiği için otomatik açılır )*

### Örnek Uç Noktalar (Endpoints)

| Metot | URL | Açıklama |
|---|---|---|
| `GET` | `/api/Services` | Tüm hizmetleri listeler |
| `POST` | `/api/Services` | Yeni hizmet ekler |
| `DELETE` | `/api/Services?id={id}` | Hizmeti siler |
| `GET` | `/api/Testimonial` | Müşteri yorumlarını getirir |
| `POST` | `/api/ImagesApi` | Resim yükleme işlemi (Multipart/form-data) |

---

## 🖼️ Ekran Görüntüleri

### Ana Sayfa
!Ana Sayfa
![ana sayfa 1](gitImages/001.png)
![ana sayfa 2](gitImages/002.png)
![ana sayfa 3](gitImages/003.png)
![ana sayfa 4](gitImages/004.png)
![ana sayfa 5](gitImages/005.png)
![ana sayfa 6](gitImages/006.png)
![ana sayfa 7](gitImages/007.png)
![ana sayfa 8](gitImages/008.png)
![ana sayfa 9](gitImages/009.png)
![ana sayfa 10](gitImages/010.png)
![ana sayfa 11](gitImages/011.png)
![ana sayfa 12](gitImages/012.png)
![ana sayfa 13](gitImages/013.png)
![ana sayfa 14](gitImages/014.png)      
     
### Admin Paneli
!Admin Paneli
*(Yönetim paneli genel bakış)*     
    
![yönetim sayfa 1](gitImages/015.png)
![yönetim sayfa 2](gitImages/017.png)
![yönetim sayfa 3](gitImages/018.png)
![yönetim sayfa 4](gitImages/019.png)
![yönetim sayfa 5](gitImages/016.png)
![yönetim sayfa 6](gitImages/020.png)
![yönetim sayfa 7](gitImages/021.png)
![yönetim sayfa 8](gitImages/022.png)
![yönetim sayfa 9](gitImages/023.png)
![yönetim sayfa 10](gitImages/024.png)
![yönetim sayfa 11](gitImages/025.png)
![yönetim sayfa 12](gitImages/026.png)
![yönetim sayfa 13](gitImages/027.png)
![yönetim sayfa 14](gitImages/028.png)
![yönetim sayfa 15](gitImages/029.png)
*(Ana sayfa görünümü)*


---


