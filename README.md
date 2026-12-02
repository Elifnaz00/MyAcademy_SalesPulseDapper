# SalesPulse – E-Ticaret Büyük Veri Analitiği

SalesPulse, **ASP.NET Core MVC, Dapper ve Microsoft SQL Server** kullanılarak geliştirilmiş bir e-ticaret veri analitiği ve yönetim paneli projesidir.

Proje, büyük hacimli ilişkisel veriler üzerinde performanslı SQL sorguları çalıştırmayı, satış verilerini analiz etmeyi ve yöneticilere anlamlı raporlar sunmayı amaçlamaktadır.

Uygulama; satış performansı, müşteri davranışları, bölgesel satış dağılımı, ürün ve kategori performansı gibi verilerin analiz edilmesini sağlar.

## Proje Hakkında

SalesPulse, ülke genelinde faaliyet gösteren bir e-ticaret şirketinin veri analitiği ihtiyaçlarını simüle etmektedir.

Veritabanında yaklaşık olarak aşağıdaki büyüklükte veriler bulunmaktadır:

| Veri | Kayıt Sayısı |
|---|---:|
| Siparişler (Orders) | 2.000.000+ |
| Sipariş Detayları (OrderDetails) | 3.500.000+ |
| Müşteriler (Customers) | 100.000 |
| Ürünler (Products) | 5.000 |
| Kategoriler (Categories) | 30 |
| Ödemeler (Payments) | 2.000.000 |
| Şehirler (Cities) | 81 |

Projenin temel amacı, büyük veri kümelerini gereksiz yere uygulama katmanına taşımadan, SQL Server üzerinde verimli sorgular ve analizler gerçekleştirmektir.

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 8)
- C#
- Microsoft SQL Server
- Dapper
- ADO.NET
- HTML5
- CSS3
- JavaScript
- Bootstrap

## Proje Mimarisi

Proje, katmanlı mimari yaklaşımıyla geliştirilmiştir. Katmanlar arasında sorumluluklar ayrılarak daha düzenli ve sürdürülebilir bir yapı oluşturulmuştur.

```text
MyAcademy_SalesPulse
│
├── SalesPulse.Web
│   ├── Controllers
│   ├── Views
│   └── wwwroot
│
├── SalesPulse.Business
│   ├── Services
│   └── Service Interfaces
│
├── SalesPulse.DataAccess
│   ├── Repositories
│   └── Database Connection
│
└── SalesPulse.Entities
    ├── DTOs
    └── Entity Models
```

**Katmanların Sorumlulukları:**

- **Web:** Kullanıcı arayüzü, Controller ve HTTP isteklerinin yönetilmesi.
- **Business:** İş mantığının yürütülmesi ve servis işlemlerinin yönetilmesi.
- **DataAccess:** Dapper aracılığıyla veritabanı işlemlerinin gerçekleştirilmesi.
- **Entities:** Entity ve DTO sınıflarının tutulması.

## Uygulama Özellikleri

### 1. Dashboard – Yönetim Paneli

Şirketin genel satış performansını tek bir ekrandan takip etmeyi sağlayan analitik paneldir.

- Toplam sipariş sayısı
- Toplam ciro
- Toplam müşteri sayısı
- Ortalama sepet tutarı
- Aylık satış ve ciro grafiği
- En çok satış yapılan 10 kategori
- Şehirlere göre en yüksek satış performansı
- Sipariş durumlarının dağılımı
- En çok satış yapılan ürünler
- Tarih aralığına göre filtreleme

### 2. Order Explorer – Sipariş Yönetimi

Büyük hacimli sipariş verilerinin filtrelenmesini, sıralanmasını ve incelenmesini sağlayan modüldür.

- Sipariş numarasına göre arama
- Müşteri adı ve e-posta adresine göre arama
- Tarih aralığına göre filtreleme
- Şehre göre filtreleme
- Sipariş durumuna göre filtreleme
- Minimum ve maksimum tutar filtreleri
- Dinamik sıralama
- Server-side Pagination
- Sipariş detaylarının görüntülenmesi
- Kontrollü CSV dışa aktarımı

### 3. Sales Intelligence – Satış Analitiği

Müşteri, ürün, kategori ve bölgesel satış performanslarının detaylı olarak analiz edilmesini sağlar.

- Cirosu en yüksek 20 müşteri
- En yüksek ciroya sahip ürünler
- Şehirlere göre satış performansı
- Kategorilerin aylık satış performansı
- Tekrar alışveriş yapan müşteri oranı
- Tarih aralığına göre satış karşılaştırması

## Veritabanı ve Sorgu Yönetimi

Veritabanı işlemlerinde hafif ve performanslı bir veri erişim teknolojisi olan **Dapper** kullanılmıştır.

Veritabanı işlemleri asenkron ve parametreli SQL sorguları aracılığıyla gerçekleştirilmiştir.

Projede kullanılan başlıca SQL teknikleri:

- INNER JOIN
- GROUP BY
- HAVING
- SUM ve COUNT gibi Aggregate Functions
- Server-side Filtering
- OFFSET / FETCH ile Pagination
- Stored Procedures
- Nonclustered Index
- Covering Index

### Stored Procedures – Saklı Yordamlar

Tekrarlanan ve analitik amaçlı kullanılan bazı SQL sorguları Stored Procedure yapısına dönüştürülmüş ve Dapper üzerinden uygulamaya entegre edilmiştir.

| Stored Procedure | Açıklama |
|---|---|

| `sp_GetMonthlyCategoryPerformance` | Kategorilerin aylık ciro performansını getirir. |

![sqlindex](/images/procedur1.png)

| `sp_GetTopCustomers` | Cirosu en yüksek 20 müşteriyi getirir. |

![sqlindex](/images/procedur2.png)

| `sp_GetTopRevenueProductsSummary` | Ürün sayısını, toplam satılan miktarı ve toplam ürün cirosunu getirir. |

![sqlindex](/images/procedur3.png)

## SQL Indexing ve Performans Optimizasyonu

Projenin önemli aşamalarından biri, büyük veri kümeleri üzerinde çalışan sorguların performansını incelemek ve iyileştirmektir.

Bu kapsamda SQL Server Execution Plan ve `SET STATISTICS IO, TIME ON` kullanılarak sorgular analiz edilmiştir.

Logical Reads, CPU Time ve Elapsed Time değerleri incelenerek indeks öncesi ve sonrası performans karşılaştırmaları yapılmıştır.

### Oluşturulan İndeksler

| İndeks | Kullanım Amacı |
|---|---|
| `IX_Orders_OrderDate_Covering` | Order Explorer sorgusunda kullanılan önemli sipariş alanlarını kapsamak. |
| `IX_OrderDetails_ProductId` | Ürün ilişkili JOIN ve toplama sorgularını desteklemek. |
| `IX_Orders_CustomerId_Covering` | Müşteri bazlı ciro analizinde kullanılan sipariş alanlarını kapsamak. |

### Performans Testleri

Aşağıdaki değerler indeks öncesi ve sonrası gerçekleştirilen testlerde gözlemlenmiştir.

#### 1. Order Explorer

Kullanılan indeks: `IX_Orders_OrderDate_Covering`

| Metrik | İndeks Öncesi | İndeks Sonrası |
|---|---:|---:|
| Orders Logical Reads | 42 | 24 |
| CPU Time | 0 ms | 0 ms |
| Elapsed Time | 821 ms | 127 ms |
| Key Lookup | Var | Yok |

Covering Index kullanımıyla Orders tablosundaki Logical Reads azalmış ve incelenen Execution Plan içerisinde Key Lookup operatörü ortadan kaldırılmıştır.
**İndeks Öncesi Analiz**

Aşağıdaki görsellerde, indeks eklenmeden önce sorgunun Execution Plan çıktısı ve `STATISTICS IO, TIME` sonuçları gösterilmektedir.

**Execution Plan – İndeks Öncesi**

![sqlindex](/images/index1önce.png)

**STATISTICS IO / TIME – İndeks Öncesi**
![sqlindex](/images/index2önce.png)

**İndeks Sonrası Analiz**

Covering Index oluşturulduktan sonra sorgu yeniden çalıştırılmış ve yeni Execution Plan ile performans değerleri incelenmiştir.

**Execution Plan – İndeks Sonrası**

![sqlindex](/images/index3sonra.png)

**STATISTICS IO / TIME – İndeks Sonrası**

![sqlindex](/images/index4sonra.png)

#### 2. Monthly Category Summary

Kullanılan indeks: `IX_OrderDetails_ProductId`

| Metrik | İndeks Öncesi | İndeks Sonrası |
|---|---:|---:|
| OrderDetails Logical Reads | 18.745 | 13.611 |
| CPU Time | 1.811 ms | 1.794 ms |
| Elapsed Time | 297 ms | 274 ms |

Bu testte OrderDetails tablosundaki Logical Reads yaklaşık %27,4 oranında azaltılmıştır.


#### 3. Top 20 Revenue Customers

Kullanılan indeks: `IX_Orders_CustomerId_Covering`

| Metrik | İndeks Öncesi | İndeks Sonrası |
|---|---:|---:|
| Orders Logical Reads | 12.308 | 6.045 |
| Customers Logical Reads | 32.400 | 464 |
| Toplam Logical Reads | 44.708 | 6.509 |
| CPU Time | 453 ms | 715 ms |
| Elapsed Time | 155 ms | 149 ms |

Toplam Logical Reads yaklaşık %85,4 oranında azaltılmıştır. Bu testte CPU Time artarken Elapsed Time değeri bir miktar düşmüştür.
![sqlindex](/images/index9önce.png)
![sqlindex](/images/index10önce.png)
![sqlindex](/images/index11sonra.png)
![sqlindex](/images/index12sonra.png)

**Not:** Sorgu süreleri SQL Server önbellek durumu, sistem yükü ve çalışma koşullarına göre değişebilir. Tablolardaki değerler gerçekleştirilen testlerde gözlemlenen sonuçlardır; her çalıştırmada aynı sonuçların alınacağı garanti edilmez.

## Ekran Görüntüleri
![Dashboard](/images/dapper1.png)
![Dashboard](/images/dapper2.png)
![Dashboard](/images/dapper3.png)
![Dashboard](/images/dapper4.png)
![Dashboard](/images/dapper5.png)
![Dashboard](/images/dapper6.png)
![Dashboard](/images/dapper7.png)
![Dashboard](/images/dapper8.png)
![Dashboard](/images/dapper9.png)



## Kurulum ve Çalıştırma

1. Projeyi klonlayın:

```bash
git clone https://github.com/Elifnaz00/MyAcademy_SalesPulse.git
```

2. Çözümü Visual Studio ile açın.

3. SQL Server üzerinde veritabanını oluşturun ve gerekli tabloların, ilişkilerin, indekslerin, Stored Procedure'lerin ve örnek verilerin hazır olduğundan emin olun.

4. `appsettings.json` veya tercih ettiğiniz yapılandırma kaynağındaki bağlantı cümlesini kendi SQL Server ortamınıza göre düzenleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=SalesPulseDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

5. NuGet paketlerini geri yükleyin ve çözümü derleyin.

6. `SalesPulse.Web` projesini çalıştırın.

## Proje Sürecinde Kazanılan Deneyimler

Bu proje kapsamında aşağıdaki konularda pratik deneyim kazanılmıştır:

- ASP.NET Core MVC ile katmanlı mimari kullanımı
- Dapper ile asenkron veritabanı işlemleri
- JOIN, GROUP BY ve Aggregate Functions kullanarak analitik SQL sorguları yazma
- Server-side Filtering, Sorting ve Pagination uygulama
- Büyük hacimli ilişkisel verilerle çalışma
- SQL Server Stored Procedure oluşturma ve Dapper ile kullanma
- Clustered ve Nonclustered Index kavramları
- INCLUDE kolonlarıyla Covering Index tasarlama
- SQL Server Execution Plan inceleme
- Logical Reads, CPU Time ve Elapsed Time değerlerini analiz etme
- İndeks öncesi ve sonrası performans karşılaştırması yapma

## Proje Bilgileri

**Proje Adı:** SalesPulse – E-Ticaret Büyük Veri Analitiği

**Eğitim Kurumu:** M&Y Yazılım Eğitim Akademi Danışmanlık

**Geliştirici:** Elif Naz Demir
