# 🎓 ASP.NET Core Razor Pages – Entity Framework Core & Database First

Bu proje, Nesne Tabanlı Programlama dersi kapsamında ASP.NET Core Razor Pages ve Entity Framework Core kullanılarak hazırlanmıştır.

Bu haftada Database First (DB First) yaklaşımı ile SQL Server üzerinde bulunan bir veri tabanından otomatik olarak Model ve DbContext sınıflarının oluşturulması, veri tabanı bağlantısının gerçekleştirilmesi ve Scaffolding yöntemiyle CRUD sayfalarının hazırlanması ele alınmıştır.

---

## 🎯 Bu Haftanın Konuları

- ASP.NET Core Razor Pages
- Entity Framework Core (EF Core)
- Database First yaklaşımı
- Code First ve Database First arasındaki farklar
- SQL Server veri tabanı ve tablo oluşturma
- NuGet paketlerinin yüklenmesi
- Connection String tanımlanması
- Scaffold-DbContext komutu
- Model sınıflarının otomatik oluşturulması
- DbContext ve DbSet
- Program.cs ve Startup.cs yapılandırılması
- Scaffolding ile Razor Pages oluşturulması
- PageModel sınıfı
- OnGet ve OnPost metotları
- CRUD işlemleri

---

# 1. Razor Pages Nedir?

Razor Pages, ASP.NET Core içerisinde sayfa tabanlı web uygulamaları geliştirmek için kullanılan bir yapıdır.

MVC mimarisinde Model, View ve Controller ayrı bölümlerde bulunurken Razor Pages yapısında her sayfanın arayüzü ve ilgili C# işlemleri birbiriyle ilişkili iki dosya içerisinde tutulur.

Örneğin:

```text
Index.cshtml
Index.cshtml.cs
```

| Dosya | Açıklama |
|---|---|
| `Index.cshtml` | Kullanıcıya gösterilen HTML ve Razor arayüzü |
| `Index.cshtml.cs` | Sayfanın C# kodlarının ve veri tabanı işlemlerinin bulunduğu PageModel sınıfı |

## 1.1. MVC ve Razor Pages Arasındaki Fark

| MVC | Razor Pages |
|---|---|
| Controller tabanlıdır. | Sayfa tabanlıdır. |
| Controllers klasörü kullanılır. | Pages klasörü kullanılır. |
| Arayüzler Views klasöründe bulunur. | Arayüzler Pages klasöründe bulunur. |
| Action metotları kullanılır. | Handler metotları kullanılır. |
| Controller sınıfından kalıtım alınır. | PageModel sınıfından kalıtım alınır. |
| Index(), Create(), Edit() gibi metotlar kullanılır. | OnGet(), OnPost() gibi metotlar kullanılır. |

Her iki yapı da Entity Framework Core ile birlikte kullanılabilir.

Razor Pages ve MVC birer web uygulaması geliştirme yaklaşımıdır. Code First ve Database First ise veri tabanı modelinin nasıl oluşturulacağını belirleyen yaklaşımlardır.

---

# 2. Database First (DB First) Nedir?

Database First, önceden oluşturulmuş bir veri tabanından C# model sınıflarının ve DbContext sınıfının elde edilmesini sağlayan bir yaklaşımdır.

Bu yöntemde öncelikle SQL Server üzerinde veri tabanı ve tablolar oluşturulur.

Entity Framework Core, mevcut veri tabanı yapısını inceleyerek ilgili C# sınıflarını otomatik olarak oluşturur.

Bu işleme **Reverse Engineering (Tersine Mühendislik)** adı verilir.

## 2.1. Code First ve Database First Karşılaştırması

| Özellik | Code First | Database First |
|---|---|---|
| Başlangıç noktası | C# sınıfları | Mevcut veri tabanı |
| Model sınıfları | Geliştirici tarafından yazılır. | Veri tabanından otomatik oluşturulur. |
| DbContext | Geliştirici tarafından oluşturulur. | Otomatik oluşturulur. |
| Veri tabanı | Model sınıflarından oluşturulur. | Önceden oluşturulur. |
| Temel komut | Add-Migration / Update-Database | Scaffold-DbContext |
| Yapısal değişiklikler | Öncelikle model sınıflarında yapılır. | Öncelikle veri tabanında yapılır. |
| Migration | Genellikle kullanılır. | Mevcut veri tabanından model oluşturmak için gerekli değildir. |

## 2.2. Database First İşlem Sırası

```text
SQL Server Veri Tabanı Oluşturma
              ↓
Tabloları ve İlişkileri Oluşturma
              ↓
ASP.NET Core Razor Pages Projesi
              ↓
NuGet Paketlerini Yükleme
              ↓
Connection String Tanımlama
              ↓
Scaffold-DbContext
              ↓
Model ve DbContext Sınıfları
              ↓
Program.cs / Startup.cs Ayarları
              ↓
Scaffolding ile Razor Pages Oluşturma
              ↓
CRUD İşlemleri
```

---

# 3. Adım 1 – SQL Server Veri Tabanının Oluşturulması

Database First yaklaşımında ilk olarak veri tabanı oluşturulur.

Bu uygulamada örnek bir öğrenci takip sistemi kullanılmaktadır.

SQL Server Management Studio (SSMS) açılır ve ilgili SQL Server sunucusuna bağlanılır.

## 3.1. Veri Tabanı Oluşturma

Object Explorer üzerinden:

```text
Databases
    → Sağ Tık
    → New Database
```

Database name alanına aşağıdaki isim yazılır:

```text
OgrenciVeriTabani
```

OK butonuna basılarak veri tabanı oluşturulur.

Alternatif olarak SQL sorgusu kullanılabilir.

```sql
CREATE DATABASE OgrenciVeriTabani;
```

Oluşturulan veri tabanı seçilir.

```sql
USE OgrenciVeriTabani;
```

---

## 3.2. Tabloların Oluşturulması

Bu uygulamada örnek olarak iki tablo kullanılmaktadır:

- Bolumler
- Ogrenciler

Bir bölümde birden fazla öğrenci bulunabilir.

### Bolumler Tablosu

```sql
CREATE TABLE Bolumler
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    BolumAdi NVARCHAR(100) NOT NULL
);
```

### Ogrenciler Tablosu

```sql
CREATE TABLE Ogrenciler
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    OgrenciNo NVARCHAR(20) NOT NULL,
    NotOrtalamasi DECIMAL(5,2),
    BolumId INT NOT NULL,

    FOREIGN KEY (BolumId)
        REFERENCES Bolumler(Id)
);
```

## 3.3. Kullanılan SQL Kavramları

| Kavram | Açıklama |
|---|---|
| PRIMARY KEY | Her kaydı benzersiz olarak tanımlar. |
| FOREIGN KEY | Tablolar arasında ilişki kurulmasını sağlar. |
| IDENTITY(1,1) | Sayısal değerin 1'den başlayarak otomatik artmasını sağlar. |
| NOT NULL | Alanın boş bırakılamayacağını belirtir. |
| INT | Tam sayı veri türüdür. |
| NVARCHAR | Unicode karakterleri destekleyen metin veri türüdür. |
| DECIMAL | Belirli hassasiyete sahip ondalıklı sayı veri türüdür. |

## 3.4. Tablolar Arasındaki İlişki

```text
Bolumler
----------------
Id (PK)
BolumAdi
    │
    │ 1
    │
    │ N
    ▼
Ogrenciler
----------------
Id (PK)
Ad
Soyad
OgrenciNo
NotOrtalamasi
BolumId (FK)
```

Bu ilişki One-to-Many (Bire Çok) ilişki olarak adlandırılır.

---

## 3.5. Örnek Verilerin Eklenmesi

Öncelikle bölüm bilgileri eklenir.

```sql
INSERT INTO Bolumler (BolumAdi)
VALUES
('Bilgisayar Mühendisliği'),
('Elektrik Elektronik Mühendisliği'),
('Makine Mühendisliği');
```

Ardından öğrenci bilgileri eklenir.

```sql
INSERT INTO Ogrenciler
    (Ad, Soyad, OgrenciNo, NotOrtalamasi, BolumId)
VALUES
    ('Ayşe', 'Yılmaz', '1001', 85.50, 1),
    ('Ahmet', 'Demir', '1002', 72.00, 2),
    ('Mehmet', 'Kaya', '1003', 90.00, 1);
```

Bu örnek, tabloların yeni oluşturulduğu ve bölüm Id değerlerinin 1, 2 ve 3 olduğu varsayımıyla hazırlanmıştır.

Kayıtları görüntülemek için:

```sql
SELECT * FROM Bolumler;

SELECT * FROM Ogrenciler;
```

---

# 4. Adım 2 – ASP.NET Core Razor Pages Projesi Oluşturma

Visual Studio üzerinden aşağıdaki işlemler gerçekleştirilir.

1. Visual Studio açılır.
2. Create a new project seçilir.
3. ASP.NET Core Web App (Razor Pages) proje türü seçilir.
4. Next butonuna basılır.
5. Proje adı belirlenir.
6. Kullanılacak .NET sürümü seçilir.
7. Create butonuna basılır.

**Dikkat:** Bu uygulamada ASP.NET Core Web App (Model-View-Controller) yerine ASP.NET Core Web App (Razor Pages) proje türü seçilmelidir.

## 4.1. Örnek Proje Yapısı

```text
DBFirstProjesi/
│
├── Models/
│   ├── Ogrenci.cs
│   ├── Bolum.cs
│   └── OgrenciDbContext.cs
│
├── Pages/
│   ├── Ogrenciler/
│   │   ├── Index.cshtml
│   │   ├── Index.cshtml.cs
│   │   ├── Create.cshtml
│   │   ├── Create.cshtml.cs
│   │   ├── Edit.cshtml
│   │   ├── Edit.cshtml.cs
│   │   ├── Details.cshtml
│   │   ├── Details.cshtml.cs
│   │   ├── Delete.cshtml
│   │   └── Delete.cshtml.cs
│   │
│   ├── Bolumler/
│   ├── Shared/
│   │   └── _Layout.cshtml
│   ├── Index.cshtml
│   └── Index.cshtml.cs
│
├── wwwroot/
├── appsettings.json
└── Program.cs
```

Models klasörü ve içerisindeki sınıflar ilerleyen adımlarda otomatik olarak oluşturulacaktır.

---

# 5. Adım 3 – NuGet Paketlerinin Yüklenmesi

Entity Framework Core ve Scaffolding işlemleri için gerekli NuGet paketleri projeye yüklenmelidir.

## 5.1. NuGet Package Manager Üzerinden Paket Yükleme

Solution Explorer üzerinden:

```text
Proje Adı
    → Sağ Tık
    → Manage NuGet Packages
    → Browse
```

Aşağıdaki paketler aranarak yüklenir.

| Paket | Kullanım Amacı |
|---|---|
| Microsoft.EntityFrameworkCore | Entity Framework Core temel işlemleri |
| Microsoft.EntityFrameworkCore.SqlServer | SQL Server bağlantısı |
| Microsoft.EntityFrameworkCore.Tools | Scaffold-DbContext gibi PMC komutları |
| Microsoft.EntityFrameworkCore.Design | Tasarım zamanı EF Core işlemleri |
| Microsoft.VisualStudio.Web.CodeGeneration.Design | Razor Pages Scaffolding işlemleri |

## 5.2. Package Manager Console Üzerinden Paket Yükleme

Visual Studio üzerinden:

```text
Tools
    → NuGet Package Manager
    → Package Manager Console
```

Aşağıdaki komutlar sırasıyla çalıştırılabilir.

```powershell
Install-Package Microsoft.EntityFrameworkCore
```

```powershell
Install-Package Microsoft.EntityFrameworkCore.SqlServer
```

```powershell
Install-Package Microsoft.EntityFrameworkCore.Tools
```

```powershell
Install-Package Microsoft.EntityFrameworkCore.Design
```

```powershell
Install-Package Microsoft.VisualStudio.Web.CodeGeneration.Design
```

**Önemli:** NuGet paketleri projenin .NET sürümüyle uyumlu olmalıdır. Entity Framework Core paketlerinde aynı sürümün kullanılması önerilir.

Örneğin .NET 8 kullanılan bir projede EF Core 8.x paketleri tercih edilebilir.

---

# 6. Adım 4 – appsettings.json Bağlantı Ayarlarının Yapılması

SQL Server veri tabanına bağlanabilmek için Connection String tanımlanmalıdır.

Connection String, veri tabanı bağlantısı için gerekli bilgileri içerir.

Proje içerisindeki `appsettings.json` dosyası açılır.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SUNUCU_ADI;Database=OgrenciVeriTabani;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

Mevcut appsettings.json dosyasına yalnızca ConnectionStrings bölümü de eklenebilir.

## 6.1. Connection String Parametreleri

| Parametre | Açıklama |
|---|---|
| Server | SQL Server sunucu veya instance adı |
| Database | Bağlanılacak mevcut veri tabanının adı |
| Trusted_Connection=True | Windows Authentication ile bağlantı kurulmasını sağlar. |
| TrustServerCertificate=True | Sunucu sertifikasının doğrulanmasını atlar. |
| DefaultConnection | Bağlantıya verilen isim |

## 6.2. SQL Server Adının Öğrenilmesi

1. SQL Server Management Studio açılır.
2. Connect to Server ekranı görüntülenir.
3. Server name alanındaki değer öğrenilir.
4. Bu değer Connection String içerisindeki Server bölümüne yazılır.

## 6.3. Farklı SQL Server Bağlantı Örnekleri

### Varsayılan SQL Server

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=OgrenciVeriTabani;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### SQL Server Express

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=OgrenciVeriTabani;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### LocalDB

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=OgrenciVeriTabani;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

**Not:** JSON dosyalarında ters eğik çizgi karakteri çift olarak yazılmalıdır.

**Güvenlik Notu:** TrustServerCertificate=True ayarı yerel geliştirme ortamındaki sertifika sorunlarını önlemek için kullanılabilir. Üretim ortamlarında güvenilir sunucu sertifikaları kullanılmalıdır.

---

# 7. Adım 5 – Scaffold-DbContext ile Model Sınıflarının Oluşturulması

Database First yaklaşımının en önemli adımı Scaffold-DbContext komutudur.

Bu komut, mevcut veri tabanını inceleyerek aşağıdaki yapıları otomatik olarak oluşturur:

- Model sınıfları
- DbContext sınıfı
- DbSet özellikleri
- Primary Key tanımlamaları
- Foreign Key tanımlamaları
- Tablolar arasındaki ilişkiler
- Veri türü eşlemeleri

## 7.1. Package Manager Console Açılması

```text
Tools
    → NuGet Package Manager
    → Package Manager Console
```

Default project alanında ilgili proje seçilir.

Razor Pages projesinin Startup Project olarak seçildiğinden emin olunur.

## 7.2. Scaffold-DbContext Komutunun Çalıştırılması

Aşağıdaki komut Package Manager Console içerisinde tek satır halinde çalıştırılır.

```powershell
Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context OgrenciDbContext -NoOnConfiguring
```

Komut başarılı olduğunda Models klasörü ve ilgili sınıflar otomatik olarak oluşturulur.

## 7.3. Scaffold-DbContext Parametrelerinin Açıklanması

| Parametre | Açıklama |
|---|---|
| Scaffold-DbContext | Veri tabanından model ve DbContext sınıflarını oluşturur. |
| Name=ConnectionStrings:DefaultConnection | appsettings.json içerisindeki bağlantı bilgisini kullanır. |
| Microsoft.EntityFrameworkCore.SqlServer | SQL Server veri tabanı sağlayıcısını belirtir. |
| -OutputDir Models | Oluşturulan sınıfların Models klasörüne kaydedilmesini sağlar. |
| -Context OgrenciDbContext | Oluşturulacak DbContext sınıfının adını belirler. |
| -NoOnConfiguring | DbContext içerisinde OnConfiguring metodunun oluşturulmasını engeller. |

## 7.4. Neden Name=ConnectionStrings Kullanılır?

Connection String bilgisini doğrudan komut içerisine yazmak yerine appsettings.json dosyasındaki bağlantı bilgisi kullanılabilir.

```powershell
"Name=ConnectionStrings:DefaultConnection"
```

Bu kullanım bağlantı bilgilerinin merkezi olarak yönetilmesini sağlar.

## 7.5. Neden -NoOnConfiguring Kullanılır?

```powershell
-NoOnConfiguring
```

Bu parametre kullanıldığında oluşturulan DbContext sınıfına OnConfiguring metodu eklenmez.

Böylece uygulamanın veri tabanı bağlantısı Program.cs veya Startup.cs üzerinden yapılandırılır.

## 7.6. Diğer Scaffold-DbContext Parametreleri

| Parametre | Açıklama |
|---|---|
| -Tables | Yalnızca belirtilen tabloları modele dönüştürür. |
| -Schemas | Belirtilen veri tabanı şemalarını kullanır. |
| -ContextDir | DbContext sınıfının oluşturulacağı klasörü belirler. |
| -DataAnnotations | Mümkün olan eşlemelerde Data Annotations kullanımını sağlar. |
| -UseDatabaseNames | Veri tabanındaki isimlerin mümkün olduğunca korunmasını sağlar. |
| -Force | Mevcut oluşturulmuş dosyaların üzerine yazılmasını sağlar. |

### Yalnızca Belirli Tabloları Oluşturma

```powershell
Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context OgrenciDbContext -NoOnConfiguring -Tables Ogrenciler,Bolumler
```

Bu komut yalnızca belirtilen tablolar için model oluşturur.

---

# 8. Adım 6 – Otomatik Oluşturulan Model Sınıflarının İncelenmesi

Scaffold-DbContext komutu çalıştırıldığında Models klasörü içerisinde veri tabanına karşılık gelen sınıflar oluşturulur.

```text
Models/
├── Ogrenci.cs
├── Bolum.cs
└── OgrenciDbContext.cs
```

Sınıf ve özellik isimleri veri tabanı yapısına, EF Core sürümüne ve kullanılan Scaffold parametrelerine göre farklılık gösterebilir.

Aşağıdaki kodlar otomatik oluşturulabilecek sınıfların örnek gösterimleridir.

## 8.1. Ogrenci.cs

```csharp
public partial class Ogrenci
{
    public int Id { get; set; }

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;

    public string OgrenciNo { get; set; } = null!;

    public decimal? NotOrtalamasi { get; set; }

    public int BolumId { get; set; }

    public virtual Bolum Bolum { get; set; } = null!;
}
```

## 8.2. Bolum.cs

```csharp
public partial class Bolum
{
    public int Id { get; set; }

    public string BolumAdi { get; set; } = null!;

    public virtual ICollection<Ogrenci> Ogrenciler
        { get; set; } = new List<Ogrenci>();
}
```

## 8.3. Kullanılan C# Kavramları

| Kavram | Açıklama |
|---|---|
| partial | Bir sınıfın birden fazla dosyada tanımlanabilmesini sağlar. |
| get; set; | Property üzerinden veri okuma ve yazma işlemlerini sağlar. |
| virtual | İlgili özelliğin türetilmiş sınıflarda override edilebilmesini sağlar. |
| ICollection | Birden fazla ilişkili nesnenin tutulmasını sağlar. |
| decimal? | Özelliğin null değer alabilmesini sağlar. |
| null! | Derleyicinin ilgili null uyarısını bastırır. |

**Not:** Navigation property üzerinde virtual kullanılması tek başına Lazy Loading özelliğini etkinleştirmez.

## 8.4. SQL Server ve C# Veri Türlerinin Karşılıkları

| SQL Server | C# |
|---|---|
| INT | int |
| BIGINT | long |
| NVARCHAR | string |
| VARCHAR | string |
| DECIMAL | decimal |
| FLOAT | double |
| BIT | bool |
| DATETIME | DateTime |
| NULL kabul eden INT | int? |
| NULL kabul eden DECIMAL | decimal? |

Database First yaklaşımında veri türleri veri tabanındaki sütun tanımlarına göre belirlenir.

---

# 9. Adım 7 – OgrenciDbContext Sınıfının İncelenmesi

DbContext sınıfı, Entity Framework Core ile veri tabanı arasındaki iletişimi sağlar.

Database First yaklaşımında bu sınıf Scaffold-DbContext komutu tarafından otomatik olarak oluşturulur.

## 9.1. OgrenciDbContext.cs

Oluşturulan sınıfın sadeleştirilmiş örneği:

```csharp
using Microsoft.EntityFrameworkCore;

public partial class OgrenciDbContext : DbContext
{
    public OgrenciDbContext(
        DbContextOptions<OgrenciDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ogrenci> Ogrenciler { get; set; }

    public virtual DbSet<Bolum> Bolumler { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ogrenci>(entity =>
        {
            entity.ToTable("Ogrenciler");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Ad)
                .HasMaxLength(50);

            entity.Property(e => e.Soyad)
                .HasMaxLength(50);

            entity.Property(e => e.OgrenciNo)
                .HasMaxLength(20);

            entity.Property(e => e.NotOrtalamasi)
                .HasColumnType("decimal(5, 2)");

            entity.HasOne(e => e.Bolum)
                .WithMany(b => b.Ogrenciler)
                .HasForeignKey(e => e.BolumId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Bolum>(entity =>
        {
            entity.ToTable("Bolumler");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.BolumAdi)
                .HasMaxLength(100);
        });
    }
}
```

Gerçek Scaffold çıktısında veri tabanına ait ek yapılandırmalar ve farklı constructor tanımları bulunabilir.

## 9.2. DbContext Kalıtımı

```csharp
public partial class OgrenciDbContext : DbContext
```

OgrenciDbContext sınıfı, Entity Framework Core içerisinde bulunan DbContext sınıfından kalıtım almaktadır.

## 9.3. Constructor ve base Kullanımı

```csharp
public OgrenciDbContext(
    DbContextOptions<OgrenciDbContext> options)
    : base(options)
{
}
```

Constructor aracılığıyla alınan bağlantı ve yapılandırma bilgileri base anahtar kelimesi kullanılarak üst sınıfa gönderilir.

Bu yapı önceki haftalarda öğrenilen constructor, inheritance ve base kavramlarının gerçek bir uygulamasıdır.

## 9.4. DbSet Özellikleri

```csharp
public virtual DbSet<Ogrenci> Ogrenciler { get; set; }

public virtual DbSet<Bolum> Bolumler { get; set; }
```

| DbSet | Model | Veri Tabanı Tablosu |
|---|---|---|
| Ogrenciler | Ogrenci | Ogrenciler |
| Bolumler | Bolum | Bolumler |

DbSet özellikleri üzerinden kayıt ekleme, listeleme, güncelleme ve silme işlemleri gerçekleştirilebilir.

## 9.5. OnModelCreating Metodu

OnModelCreating metodu, model sınıfları ile veri tabanı tabloları arasındaki eşlemeleri yapılandırmak için kullanılır.

```csharp
protected override void OnModelCreating(
    ModelBuilder modelBuilder)
{
}
```

Bu metot DbContext sınıfında bulunan bir metodun override edilmesiyle oluşturulur.

| Metot | Açıklama |
|---|---|
| ToTable() | Modelin eşleneceği tabloyu belirler. |
| HasKey() | Primary Key özelliğini belirler. |
| Property() | Model özelliğini yapılandırır. |
| HasMaxLength() | Metin alanının maksimum uzunluğunu belirler. |
| HasColumnType() | Veri tabanı sütun türünü belirler. |
| HasOne() | İlişkinin tekil tarafını tanımlar. |
| WithMany() | İlişkinin çoklu tarafını tanımlar. |
| HasForeignKey() | Foreign Key özelliğini belirler. |

Bu yapılandırma yöntemine Fluent API adı verilir.

---

# 10. Adım 8 – Program.cs veya Startup.cs Ayarlarının Yapılması

Scaffold-DbContext ile oluşturulan OgrenciDbContext sınıfı uygulamaya tanıtılmalıdır.

Bu işlem Dependency Injection kullanılarak gerçekleştirilir.

Projenin yapısına göre aşağıdaki iki yöntemden yalnızca biri uygulanmalıdır.

## 10.1. Program.cs Kullanılan Projeler

.NET 6 ve sonraki sürümlerde oluşturulan standart Razor Pages projelerinde genellikle Program.cs dosyası kullanılır.

Öncelikle gerekli namespace ifadeleri eklenir.

```csharp
using Microsoft.EntityFrameworkCore;
using ProjeAdi.Models;
```

ProjeAdi yerine kendi projenizin namespace adı yazılmalıdır.

Ardından aşağıdaki kod eklenir.

```csharp
builder.Services.AddDbContext<OgrenciDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));
```

Bu kod builder.Build() satırından önce yazılmalıdır.

### Örnek Program.cs Dosyası

```csharp
using Microsoft.EntityFrameworkCore;
using ProjeAdi.Models;

var builder = WebApplication.CreateBuilder(args);

// Razor Pages servislerinin eklenmesi
builder.Services.AddRazorPages();

// Entity Framework Core ve SQL Server bağlantısı
builder.Services.AddDbContext<OgrenciDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
```

Mevcut Program.cs dosyasının tamamını değiştirmek zorunlu değildir. Gerekli using ifadelerinin ve AddDbContext yapılandırmasının eklenmesi yeterlidir.

## 10.2. Startup.cs Kullanılan Projeler

Startup.cs dosyasının bulunduğu projelerde ConfigureServices metodu içerisine aşağıdaki kod eklenir.

```csharp
using Microsoft.EntityFrameworkCore;
```

```csharp
public void ConfigureServices(IServiceCollection services)
{
    services.AddRazorPages();

    services.AddDbContext<Models.OgrenciDbContext>(options =>
    {
        options.UseSqlServer(
            Configuration.GetConnectionString(
                "DefaultConnection"));
    });
}
```

Configure metodu içerisinde Razor Pages yönlendirmesinin tanımlandığından emin olunmalıdır.

```csharp
app.UseEndpoints(endpoints =>
{
    endpoints.MapRazorPages();
});
```

## 10.3. Kullanılan Metotların Açıklanması

| Metot | Açıklama |
|---|---|
| AddRazorPages() | Razor Pages servislerini uygulamaya ekler. |
| AddDbContext() | DbContext sınıfını uygulamanın servislerine ekler. |
| UseSqlServer() | SQL Server veri tabanı sağlayıcısını belirler. |
| GetConnectionString() | Yapılandırmadaki bağlantı bilgisini alır. |
| MapRazorPages() | Razor Pages sayfalarının yönlendirmelerini tanımlar. |

**Önemli:** DefaultConnection ismi appsettings.json dosyasındaki bağlantı adıyla aynı olmalıdır.

---

# 11. Database First Yaklaşımında Migration Kullanılır mı?

Bu uygulamada veri tabanı önceden SQL Server üzerinde oluşturulmuştur.

Bu nedenle mevcut veri tabanından model sınıflarını oluşturmak için aşağıdaki komutların çalıştırılması gerekmez.

```powershell
Add-Migration InitialCreate
```

```powershell
Update-Database
```

Bunun yerine:

```powershell
Scaffold-DbContext
```

komutu kullanılır.

Code First yaklaşımında C# sınıflarından veri tabanı oluşturulurken Database First yaklaşımında mevcut veri tabanından C# sınıfları oluşturulur.

Bu projede veri tabanı şemasının yönetimi SQL Server üzerinden gerçekleştirilmektedir.

---

# 12. Adım 9 – Scaffolding ile Razor Pages Oluşturulması

Scaffolding, model sınıfları ve DbContext kullanılarak CRUD işlemleri için gerekli sayfaların otomatik olarak oluşturulmasını sağlayan bir kod üretme yöntemidir.

Bu işlemden önce projenin hatasız olarak derlendiğinden emin olunmalıdır.

```text
Build
    → Build Solution
```

## 12.1. CRUD Nedir?

| İşlem | Açıklama | Razor Page |
|---|---|---|
| Create | Yeni kayıt ekleme | Create |
| Read | Kayıtları görüntüleme | Index / Details |
| Update | Kayıt güncelleme | Edit |
| Delete | Kayıt silme | Delete |

---

## 12.2. Bolumler Sayfalarının Oluşturulması

Solution Explorer üzerinden Pages klasörüne sağ tıklanır.

```text
Pages
    → Sağ Tık
    → Add
    → New Folder
```

Klasör adı:

```text
Bolumler
```

Oluşturulan klasöre sağ tıklanır.

```text
Bolumler
    → Sağ Tık
    → Add
    → New Scaffolded Item
```

Açılan pencereden aşağıdaki seçenek seçilir.

```text
Razor Pages using Entity Framework (CRUD)
```

Add butonuna basılır.

### Scaffold Ayarları

| Alan | Seçilecek Değer |
|---|---|
| Model class | Bolum |
| Data context class | OgrenciDbContext |
| Reference script libraries | İşaretli |
| Use a layout page | İşaretli |

Mevcut DbContext sınıfı seçilmelidir. Yeni bir DbContext sınıfı oluşturulmasına gerek yoktur.

Add butonuna basılarak Razor Pages sayfaları oluşturulur.

---

## 12.3. Ogrenciler Sayfalarının Oluşturulması

Pages klasörü içerisinde Ogrenciler isimli yeni bir klasör oluşturulur.

```text
Pages
    → Sağ Tık
    → Add
    → New Folder
    → Ogrenciler
```

Ardından:

```text
Ogrenciler
    → Sağ Tık
    → Add
    → New Scaffolded Item
```

Aşağıdaki seçenek seçilir.

```text
Razor Pages using Entity Framework (CRUD)
```

### Scaffold Ayarları

| Alan | Seçilecek Değer |
|---|---|
| Model class | Ogrenci |
| Data context class | OgrenciDbContext |
| Reference script libraries | İşaretli |
| Use a layout page | İşaretli |

Add butonuna basılır.

Visual Studio gerekli Razor Pages dosyalarını otomatik olarak oluşturur.

---

# 13. Scaffold-DbContext ve Razor Pages Scaffolding Arasındaki Fark

Bu uygulamada iki farklı kod üretme işlemi gerçekleştirilmiştir.

| Scaffold-DbContext | Razor Pages Scaffolding |
|---|---|
| Veri tabanından model oluşturur. | Modelden kullanıcı arayüzü oluşturur. |
| Package Manager Console üzerinden çalıştırılır. | Visual Studio arayüzünden gerçekleştirilebilir. |
| Model sınıflarını oluşturur. | Razor Pages dosyalarını oluşturur. |
| DbContext sınıfını oluşturur. | PageModel sınıflarını oluşturur. |
| Veri tabanı yapısını inceler. | CRUD işlemleri için kod üretir. |

İşlem sırası:

```text
SQL Server Veri Tabanı
          ↓
Scaffold-DbContext
          ↓
Models + DbContext
          ↓
Razor Pages Scaffolding
          ↓
CRUD Sayfaları
```

---

# 14. Oluşturulan Razor Pages Dosyaları

Scaffolding işlemi tamamlandığında aşağıdaki dosyalar oluşturulur.

```text
Pages/
│
├── Ogrenciler/
│   ├── Index.cshtml
│   ├── Index.cshtml.cs
│   ├── Create.cshtml
│   ├── Create.cshtml.cs
│   ├── Edit.cshtml
│   ├── Edit.cshtml.cs
│   ├── Details.cshtml
│   ├── Details.cshtml.cs
│   ├── Delete.cshtml
│   └── Delete.cshtml.cs
│
└── Bolumler/
    ├── Index.cshtml
    ├── Index.cshtml.cs
    ├── Create.cshtml
    ├── Create.cshtml.cs
    ├── Edit.cshtml
    ├── Edit.cshtml.cs
    ├── Details.cshtml
    ├── Details.cshtml.cs
    ├── Delete.cshtml
    └── Delete.cshtml.cs
```

## Dosyaların Görevleri

| Dosya | Görevi |
|---|---|
| Index.cshtml | Kayıtların listelendiği arayüz |
| Index.cshtml.cs | Kayıtların veri tabanından alınması |
| Create.cshtml | Yeni kayıt ekleme formu |
| Create.cshtml.cs | Yeni kaydın veri tabanına eklenmesi |
| Edit.cshtml | Kayıt güncelleme formu |
| Edit.cshtml.cs | Güncelleme işlemlerinin gerçekleştirilmesi |
| Details.cshtml | Kayıt ayrıntılarının gösterilmesi |
| Details.cshtml.cs | İlgili kaydın veri tabanından alınması |
| Delete.cshtml | Silme onay ekranı |
| Delete.cshtml.cs | Silme işleminin gerçekleştirilmesi |

---

# 15. Razor Pages Yapısının İncelenmesi

Her Razor Page genellikle iki dosyadan oluşur.

```text
Index.cshtml
Index.cshtml.cs
```

## 15.1. Index.cshtml

Kullanıcıya gösterilen HTML ve Razor kodlarını içerir.

```cshtml
@page
@model ProjeAdi.Pages.Ogrenciler.IndexModel

<h1>Öğrenci Listesi</h1>

@foreach (var ogrenci in Model.Ogrenciler)
{
    <p>
        @ogrenci.Ad
        @ogrenci.Soyad
    </p>
}
```

## 15.2. Kullanılan Razor İfadeleri

| İfade | Açıklama |
|---|---|
| @page | Dosyanın bir Razor Page olduğunu belirtir. |
| @model | Sayfada kullanılacak PageModel sınıfını belirler. |
| @foreach | HTML içerisinde C# döngüsü kullanılmasını sağlar. |
| @Model | PageModel nesnesine erişim sağlar. |
| @ogrenci.Ad | İlgili nesnenin özelliğini ekrana yazdırır. |

## 15.3. Index.cshtml.cs

Sayfanın arka planındaki C# işlemlerini içerir.

```csharp
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProjeAdi.Models;

public class IndexModel : PageModel
{
    private readonly OgrenciDbContext _context;

    public IndexModel(OgrenciDbContext context)
    {
        _context = context;
    }

    public IList<Ogrenci> Ogrenciler { get; set; }
        = new List<Ogrenci>();

    public async Task OnGetAsync()
    {
        Ogrenciler = await _context.Ogrenciler
            .Include(o => o.Bolum)
            .ToListAsync();
    }
}
```

Bu kod, Index sayfası açıldığında veri tabanındaki öğrencileri ve ilişkili bölüm bilgilerini getirir.

---

# 16. PageModel ve Dependency Injection

Razor Pages yapısında sayfanın C# kodlarını içeren sınıflar PageModel sınıfından kalıtım alır.

```csharp
public class IndexModel : PageModel
```

Veri tabanı işlemlerini gerçekleştirebilmek için OgrenciDbContext nesnesi constructor aracılığıyla alınır.

```csharp
private readonly OgrenciDbContext _context;

public IndexModel(OgrenciDbContext context)
{
    _context = context;
}
```

Bu yapıda OgrenciDbContext nesnesi doğrudan new anahtar kelimesiyle oluşturulmamaktadır.

Program.cs veya Startup.cs içerisinde tanımlanan AddDbContext yapılandırması sayesinde gerekli nesne uygulama tarafından sağlanır.

Bu işleme Dependency Injection (Bağımlılık Enjeksiyonu) adı verilir.

## Kullanılan Nesne Tabanlı Programlama Kavramları

| Kavram | Kullanım |
|---|---|
| Inheritance | PageModel ve DbContext sınıflarından kalıtım alınması |
| Constructor | DbContext nesnesinin alınması |
| Encapsulation | _context değişkeninin private olarak tanımlanması |
| readonly | _context değişkeninin sonradan yeniden atanmasının engellenmesi |
| Property | Model özelliklerinin tanımlanması |
| Override | OnModelCreating metodunun yeniden tanımlanması |
| Partial Class | Otomatik oluşturulan model sınıflarının genişletilebilmesi |

---

# 17. OnGet ve OnPost Metotları

Razor Pages içerisinde kullanıcı istekleri Handler metotları ile karşılanır.

## 17.1. OnGet()

Sayfa açıldığında veya GET isteği gönderildiğinde çalışır.

```csharp
public void OnGet()
{
}
```

Genellikle aşağıdaki işlemlerde kullanılır:

- Sayfayı görüntüleme
- Kayıtları listeleme
- Kayıt detaylarını getirme
- Ekleme ve düzenleme formlarını açma

Asenkron kullanım:

```csharp
public async Task OnGetAsync()
{
    Ogrenciler = await _context.Ogrenciler
        .ToListAsync();
}
```

## 17.2. OnPost()

Form gönderildiğinde veya POST isteği gerçekleştirildiğinde çalışır.

```csharp
public IActionResult OnPost()
{
    return RedirectToPage("./Index");
}
```

Genellikle aşağıdaki işlemlerde kullanılır:

- Yeni kayıt ekleme
- Mevcut kaydı güncelleme
- Kayıt silme

## 17.3. OnGet ve OnPost Arasındaki Fark

| OnGet | OnPost |
|---|---|
| GET isteğini karşılar. | POST isteğini karşılar. |
| Sayfa açıldığında çalışabilir. | Form gönderildiğinde çalışabilir. |
| Veri görüntüleme işlemlerinde kullanılır. | Veri değiştirme işlemlerinde kullanılır. |
| Listeleme ve detay işlemleri | Ekleme, güncelleme ve silme işlemleri |

## 17.4. MVC ve Razor Pages Metotlarının Karşılaştırılması

| MVC | Razor Pages |
|---|---|
| Index() | Index sayfasındaki OnGetAsync() |
| Create() – GET | Create sayfasındaki OnGet() |
| Create() – POST | Create sayfasındaki OnPostAsync() |
| Edit() – GET | Edit sayfasındaki OnGetAsync() |
| Edit() – POST | Edit sayfasındaki OnPostAsync() |
| Details() | Details sayfasındaki OnGetAsync() |
| Delete() – GET | Delete sayfasındaki OnGetAsync() |
| DeleteConfirmed() – POST | Delete sayfasındaki OnPostAsync() |

---

# 18. Entity Framework Core ile CRUD İşlemleri

Aşağıdaki kodlar Scaffolding tarafından oluşturulan sayfalardaki temel veri tabanı işlemlerinin sadeleştirilmiş örnekleridir.

## 18.1. Read – Kayıt Listeleme

Index.cshtml.cs dosyasında veri tabanındaki kayıtlar alınır.

```csharp
public IList<Ogrenci> Ogrenciler { get; set; }
    = new List<Ogrenci>();

public async Task OnGetAsync()
{
    Ogrenciler = await _context.Ogrenciler
        .ToListAsync();
}
```

ToListAsync() metodu veri tabanındaki kayıtları liste olarak getirir.

### İlişkili Verileri Listeleme

```csharp
Ogrenciler = await _context.Ogrenciler
    .Include(o => o.Bolum)
    .ToListAsync();
```

Include() metodu öğrenciyle ilişkili bölüm bilgilerinin de yüklenmesini sağlar.

---

## 18.2. Create – Yeni Kayıt Ekleme

Create.cshtml.cs dosyasında formdan gelen veriler alınarak veri tabanına eklenir.

```csharp
[BindProperty]
public Ogrenci Ogrenci { get; set; } = new Ogrenci();
```

Temel ekleme işlemi:

```csharp
_context.Ogrenciler.Add(Ogrenci);

await _context.SaveChangesAsync();

return RedirectToPage("./Index");
```

- BindProperty: Formdan gelen verilerin ilgili özelliğe aktarılmasını sağlar.
- Add(): Yeni nesneyi eklenecek kayıt olarak işaretler.
- SaveChangesAsync(): Değişiklikleri veri tabanına kaydeder.
- RedirectToPage(): Belirtilen Razor Page sayfasına yönlendirir.

Scaffolding tarafından oluşturulan gerçek Create sayfasında model doğrulama ve bölüm seçim listesi gibi ek işlemler de bulunmaktadır.

---

## 18.3. Details – Kayıt Detaylarını Görüntüleme

Belirli bir öğrencinin bilgilerine ulaşmak için birincil anahtar değeri kullanılabilir.

```csharp
var ogrenci = await _context.Ogrenciler
    .FindAsync(id);
```

İlişkili bölüm bilgisiyle birlikte kayıt almak için:

```csharp
var ogrenci = await _context.Ogrenciler
    .Include(o => o.Bolum)
    .FirstOrDefaultAsync(o => o.Id == id);
```

Kayıt bulunamazsa null değer döner.

---

## 18.4. Update – Kayıt Güncelleme

Edit sayfasında öncelikle ilgili kayıt veri tabanından alınır.

```csharp
var ogrenci = await _context.Ogrenciler
    .FindAsync(id);
```

Kullanıcı tarafından gönderilen değişiklikler veri tabanına kaydedilir.

```csharp
_context.Ogrenciler.Update(Ogrenci);

await _context.SaveChangesAsync();
```

Scaffolding tarafından oluşturulan kodda aşağıdaki yöntem de kullanılabilir.

```csharp
_context.Attach(Ogrenci).State =
    EntityState.Modified;

await _context.SaveChangesAsync();
```

EntityState.Modified, ilgili nesnenin değiştirilmiş olarak işaretlenmesini sağlar.

---

## 18.5. Delete – Kayıt Silme

Delete sayfasında öncelikle silinecek kayıt bulunur.

```csharp
var ogrenci = await _context.Ogrenciler
    .FindAsync(id);

if (ogrenci != null)
{
    _context.Ogrenciler.Remove(ogrenci);

    await _context.SaveChangesAsync();
}
```

Remove() metodu nesneyi silinecek kayıt olarak işaretler.

SaveChangesAsync() metodu silme işlemini veri tabanına uygular.

**Not:** Başka kayıtlarla Foreign Key ilişkisi bulunan verilerin silinmesi, veri tabanındaki ilişki kurallarına göre engellenebilir veya ilişkili kayıtları etkileyebilir.

---

## 18.6. CRUD Metotlarının Özeti

| Metot | Açıklama |
|---|---|
| Add() | Yeni kayıt ekleme |
| ToListAsync() | Kayıtları listeleme |
| FindAsync() | Primary Key değerine göre kayıt bulma |
| FirstOrDefaultAsync() | Koşula uygun ilk kaydı getirme |
| Include() | İlişkili verileri yükleme |
| Update() | Kaydı güncellenmek üzere işaretleme |
| Attach() | Nesneyi DbContext tarafından izlenebilir hale getirme |
| Remove() | Kaydı silinmek üzere işaretleme |
| SaveChangesAsync() | Değişiklikleri veri tabanına kaydetme |

**Önemli:** Add(), Update() ve Remove() metotları tek başına değişiklikleri veri tabanına kaydetmez. SaveChanges() veya SaveChangesAsync() metodunun çağrılması gerekir.

---

# 19. Razor Pages Form ve Tag Helper Kullanımı

Razor Pages içerisinde HTML elemanları ile C# model özellikleri arasında bağlantı kurmak için Tag Helper yapıları kullanılabilir.

## 19.1. Örnek Öğrenci Ekleme Formu

```cshtml
<form method="post">

    <div class="form-group">
        <label asp-for="Ogrenci.Ad"></label>
        <input asp-for="Ogrenci.Ad"
               class="form-control" />

        <span asp-validation-for="Ogrenci.Ad"
              class="text-danger"></span>
    </div>

    <div class="form-group">
        <label asp-for="Ogrenci.Soyad"></label>
        <input asp-for="Ogrenci.Soyad"
               class="form-control" />
    </div>

    <div class="form-group">
        <label asp-for="Ogrenci.OgrenciNo"></label>
        <input asp-for="Ogrenci.OgrenciNo"
               class="form-control" />
    </div>

    <button type="submit" class="btn btn-primary">
        Kaydet
    </button>

</form>
```

Bu örnek Tag Helper kullanımını göstermek amacıyla sadeleştirilmiştir. Tam öğrenci ekleme formunda bölüm seçimi gibi zorunlu alanlar da bulunmalıdır.

## 19.2. Kullanılan Tag Helper Özellikleri

| Özellik | Açıklama |
|---|---|
| asp-for | HTML elemanını model özelliğiyle ilişkilendirir. |
| asp-page | İlgili Razor Page sayfasına yönlendirir. |
| asp-route-id | Sayfaya Id parametresi gönderir. |
| asp-items | Select elemanının seçeneklerini oluşturur. |
| asp-validation-for | İlgili alanın doğrulama mesajını gösterir. |
| asp-validation-summary | Model doğrulama hatalarını listeler. |

## 19.3. Bölüm Seçim Listesi

Öğrenci eklerken mevcut bölümlerin listelenmesi için aşağıdaki gibi bir select elemanı kullanılabilir.

```cshtml
<select asp-for="Ogrenci.BolumId"
        asp-items="ViewBag.BolumId"
        class="form-control">
</select>
```

PageModel tarafında seçim listesi oluşturulabilir.

```csharp
ViewData["BolumId"] = new SelectList(
    _context.Bolumler,
    "Id",
    "BolumAdi");
```

Gerekli namespace:

```csharp
using Microsoft.AspNetCore.Mvc.Rendering;
```

Bu sayede kullanıcı bölümün Id değerini doğrudan yazmak yerine bölüm adını seçebilir.

Form doğrulaması başarısız olduğunda seçim listesinin yeniden hazırlanması gerekir.

---

# 20. Adım 10 – Ana Menüye Razor Pages Bağlantılarının Eklenmesi

Oluşturulan sayfalara ana menü üzerinden erişebilmek için aşağıdaki dosya açılır.

```text
Pages
    → Shared
    → _Layout.cshtml
```

Navigasyon menüsüne ilgili bağlantılar eklenir.

## Öğrenciler Menü Bağlantısı

```html
<li class="nav-item">
    <a class="nav-link text-dark"
       asp-page="/Ogrenciler/Index">
        Öğrenciler
    </a>
</li>
```

## Bölümler Menü Bağlantısı

```html
<li class="nav-item">
    <a class="nav-link text-dark"
       asp-page="/Bolumler/Index">
        Bölümler
    </a>
</li>
```

## MVC ve Razor Pages Menü Bağlantıları

MVC yapısında:

```html
<a asp-controller="Ogrenciler"
   asp-action="Index">
    Öğrenciler
</a>
```

Razor Pages yapısında:

```html
<a asp-page="/Ogrenciler/Index">
    Öğrenciler
</a>
```

Razor Pages yapısında Controller ve Action yerine ilgili sayfanın yolu belirtilir.

---

# 21. Adım 11 – Projenin Çalıştırılması

Visual Studio üzerinden F5 veya Ctrl + F5 tuşlarına basılarak proje çalıştırılır.

Oluşturulan sayfalara tarayıcı üzerinden erişilebilir.

| Adres | Açıklama |
|---|---|
| /Bolumler | Bölüm listesi |
| /Bolumler/Create | Yeni bölüm ekleme |
| /Ogrenciler | Öğrenci listesi |
| /Ogrenciler/Create | Yeni öğrenci ekleme |
| /Ogrenciler/Edit?id=1 | Id değeri 1 olan öğrenciyi düzenleme |
| /Ogrenciler/Details?id=1 | Öğrenci detaylarını görüntüleme |
| /Ogrenciler/Delete?id=1 | Öğrenci silme onay ekranı |

## Önerilen Test Sırası

1. Bölümler sayfasını açınız.
2. Yeni bir bölüm ekleyiniz.
3. Öğrenciler sayfasını açınız.
4. Yeni bir öğrenci ekleyiniz.
5. Öğrencinin bölümünü seçiniz.
6. Öğrenci listesini görüntüleyiniz.
7. Öğrencinin detaylarını inceleyiniz.
8. Öğrenci bilgilerini güncelleyiniz.
9. SQL Server üzerinden kayıtları kontrol ediniz.
10. Örnek bir öğrenci kaydını siliniz.

SQL Server üzerinde kayıtları kontrol etmek için:

```sql
SELECT * FROM Ogrenciler;
```

Bölüm bilgileriyle birlikte görüntülemek için:

```sql
SELECT
    Ogrenciler.Ad,
    Ogrenciler.Soyad,
    Ogrenciler.OgrenciNo,
    Bolumler.BolumAdi
FROM Ogrenciler
INNER JOIN Bolumler
    ON Ogrenciler.BolumId = Bolumler.Id;
```

---

# 22. Veri Tabanı Değişikliklerinin Projeye Yansıtılması

Database First yaklaşımında veri tabanı yapısında değişiklik yapılması gerekebilir.

Örneğin Ogrenciler tablosuna Email isimli yeni bir sütun ekleyelim.

```sql
ALTER TABLE Ogrenciler
ADD Email NVARCHAR(100) NULL;
```

Bu işlem SQL Server üzerindeki tabloyu günceller.

Ancak mevcut C# model sınıfı otomatik olarak güncellenmez.

Model sınıflarının yeniden oluşturulması için Scaffold-DbContext komutu tekrar çalıştırılabilir.

```powershell
Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context OgrenciDbContext -NoOnConfiguring -Force
```

## -Force Parametresi

```powershell
-Force
```

Mevcut otomatik oluşturulmuş model ve DbContext dosyalarının üzerine yazılmasını sağlar.

Yeni model içerisinde aşağıdaki gibi bir özellik oluşabilir.

```csharp
public string? Email { get; set; }
```

## Dikkat Edilmesi Gerekenler

- Scaffold işlemi mevcut model dosyalarının üzerine yazabilir.
- Model dosyalarına elle eklenen kodlar kaybolabilir.
- İşlem öncesinde proje GitHub'a kaydedilmeli veya yedeklenmelidir.
- Veri tabanı değişiklikleri mevcut Razor Pages dosyalarını otomatik olarak güncellemez.
- Yeni özelliklerin Create, Edit, Details ve Index sayfalarına eklenmesi gerekebilir.
- Razor Pages yeniden oluşturulacaksa mevcut özel düzenlemeler korunmalıdır.

## Partial Class Kullanımı

Otomatik oluşturulan sınıfları doğrudan değiştirmek yerine partial class yapısı kullanılabilir.

Örneğin ayrı bir `OgrenciEk.cs` dosyası oluşturulabilir.

```csharp
using System.ComponentModel.DataAnnotations.Schema;

public partial class Ogrenci
{
    [NotMapped]
    public string AdSoyad
    {
        get
        {
            return Ad + " " + Soyad;
        }
    }
}
```

Bu sınıf otomatik oluşturulan Ogrenci sınıfıyla aynı namespace içerisinde bulunmalıdır.

NotMapped özelliği, AdSoyad alanının veri tabanında bir sütun olarak eşlenmesini engeller.

Ayrı bir dosyada tanımlanan bu kod, Scaffold işlemi sırasında aynı dosya hedeflenmediği sürece korunabilir.

---

# 23. Karşılaşılabilecek Hatalar ve Çözümleri

## 23.1. Scaffold-DbContext Komutu Tanınmıyor

Microsoft.EntityFrameworkCore.Tools paketinin yüklü olduğundan emin olunmalıdır.

```powershell
Install-Package Microsoft.EntityFrameworkCore.Tools
```

Komut Visual Studio içerisindeki Package Manager Console bölümünde çalıştırılmalıdır.

---

## 23.2. UseSqlServer Metodu Bulunamıyor

SQL Server sağlayıcı paketinin yüklü olduğundan emin olunmalıdır.

```powershell
Install-Package Microsoft.EntityFrameworkCore.SqlServer
```

Ayrıca gerekli namespace eklenmelidir.

```csharp
using Microsoft.EntityFrameworkCore;
```

---

## 23.3. SQL Server Bağlantı Hatası

Aşağıdaki bilgiler kontrol edilmelidir.

- SQL Server servisi çalışıyor mu?
- Server adı doğru mu?
- Veri tabanı adı doğru mu?
- Veri tabanı gerçekten oluşturulmuş mu?
- Windows kullanıcısının gerekli erişim yetkileri var mı?
- Connection String doğru tanımlanmış mı?

Database First yaklaşımında bağlanılacak veri tabanı önceden mevcut olmalıdır.

---

## 23.4. Sertifika Hatası

Yerel geliştirme ortamında sertifika güveni ile ilgili bağlantı hatası alınırsa Connection String içerisine aşağıdaki parametre eklenebilir.

```text
TrustServerCertificate=True;
```

Örnek:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=OgrenciVeriTabani;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

## 23.5. Named Connection String Bulunamadı Hatası

Aşağıdaki komutta kullanılan bağlantı adı:

```powershell
"Name=ConnectionStrings:DefaultConnection"
```

appsettings.json dosyasındaki bağlantı adıyla aynı olmalıdır.

```json
"ConnectionStrings": {
  "DefaultConnection": "..."
}
```

Ayrıca doğru projenin Startup Project olarak seçildiğinden emin olunmalıdır.

---

## 23.6. DbContext Servisi Bulunamadı Hatası

Program.cs veya Startup.cs içerisinde AddDbContext yapılandırmasının yapıldığından emin olunmalıdır.

```csharp
builder.Services.AddDbContext<OgrenciDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));
```

---

## 23.7. Scaffolding Hatası

Aşağıdaki kontroller gerçekleştirilmelidir.

- Proje hatasız olarak derleniyor mu?
- Gerekli NuGet paketleri yüklü mü?
- Paket sürümleri uyumlu mu?
- Model sınıfları oluşturulmuş mu?
- DbContext sınıfı doğru seçilmiş mi?
- İlgili tablonun Primary Key alanı var mı?
- Microsoft.VisualStudio.Web.CodeGeneration.Design paketi yüklü mü?

Gerekirse:

```text
Build → Clean Solution

Build → Rebuild Solution
```

işlemleri gerçekleştirilerek Scaffolding yeniden denenebilir.

---

## 23.8. Razor Pages Sayfası Açılmıyor

Program.cs içerisinde aşağıdaki yapıların bulunduğundan emin olunmalıdır.

```csharp
builder.Services.AddRazorPages();
```

```csharp
app.MapRazorPages();
```

Ayrıca ilgili .cshtml dosyasının başlangıcında aşağıdaki ifade bulunmalıdır.

```cshtml
@page
```

---

# 24. GitHub Üzerinden İndirilen Projenin Çalıştırılması

Database First yaklaşımında GitHub üzerinden proje indirildiğinde mevcut veri tabanı otomatik olarak oluşturulmaz.

Model ve DbContext sınıfları proje içerisinde bulunsa bile SQL Server üzerinde ilgili veri tabanının bulunması gerekir.

## Yapılması Gereken İşlemler

1. GitHub üzerinden proje indirilir.
2. Visual Studio ile açılır.
3. NuGet paketlerinin geri yüklenmesi beklenir.
4. SQL Server Management Studio açılır.
5. Projede kullanılan veri tabanı ve tablolar oluşturulur.
6. Varsa projeyle birlikte verilen SQL betiği çalıştırılır.
7. appsettings.json dosyası açılır.
8. Server bilgisi kendi SQL Server sunucu adına göre değiştirilir.
9. Veri tabanı bağlantısı kontrol edilir.
10. Proje çalıştırılır.

**Önemli:** Model ve DbContext sınıfları GitHub projesinde zaten bulunuyorsa Scaffold-DbContext komutunun yeniden çalıştırılması zorunlu değildir.

Ancak SQL Server üzerindeki veri tabanı yapısı mevcut model sınıflarıyla uyumlu olmalıdır.

## Veri Tabanı SQL Betiğinin GitHub'a Eklenmesi

Projenin farklı bilgisayarlarda kolayca çalıştırılabilmesi için veri tabanı oluşturma komutlarının bir SQL dosyasında paylaşılması önerilir.

Örnek:

```text
DBFirstProjesi/
│
├── Database/
│   └── OgrenciVeriTabani.sql
│
├── Models/
├── Pages/
├── appsettings.json
├── Program.cs
└── README.md
```

SQL Server Management Studio üzerinden veri tabanı betiği oluşturmak için:

```text
Veri Tabanı
    → Sağ Tık
    → Tasks
    → Generate Scripts
```

İlgili tablolar seçilerek SQL dosyası oluşturulabilir.

Örnek kayıtların da aktarılması isteniyorsa Advanced ayarları içerisindeki Types of data to script seçeneği Schema and data olarak belirlenebilir.

GitHub üzerinde yalnızca örnek veriler paylaşılmalı, gerçek öğrenci bilgileri veya veri tabanı parolaları paylaşılmamalıdır.

---

# 25. Database First İşlem Adımlarının Özeti

| Adım | Yapılacak İşlem |
|---|---|
| 1 | SQL Server üzerinde veri tabanı oluşturulur. |
| 2 | Tablolar ve ilişkiler oluşturulur. |
| 3 | ASP.NET Core Razor Pages projesi oluşturulur. |
| 4 | Gerekli NuGet paketleri yüklenir. |
| 5 | appsettings.json içerisine Connection String eklenir. |
| 6 | Package Manager Console açılır. |
| 7 | Scaffold-DbContext komutu çalıştırılır. |
| 8 | Otomatik oluşturulan Model ve DbContext sınıfları incelenir. |
| 9 | Program.cs veya Startup.cs içerisinde AddDbContext tanımlanır. |
| 10 | Proje derlenir. |
| 11 | Pages klasörü içerisinde ilgili klasörler oluşturulur. |
| 12 | Razor Pages using Entity Framework (CRUD) seçilir. |
| 13 | Model ve mevcut DbContext sınıfı seçilir. |
| 14 | CRUD sayfaları oluşturulur. |
| 15 | _Layout.cshtml dosyasına menü bağlantıları eklenir. |
| 16 | Proje çalıştırılır ve CRUD işlemleri test edilir. |

## Temel Scaffold-DbContext Komutu

```powershell
Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context OgrenciDbContext -NoOnConfiguring
```

## Veri Tabanı Değiştiğinde Model Yenileme

```powershell
Scaffold-DbContext "Name=ConnectionStrings:DefaultConnection" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context OgrenciDbContext -NoOnConfiguring -Force
```

---

# 26. Öğrenci Uygulamaları

## Uygulama 1 – Yeni Tablo Oluşturma

SQL Server üzerinde Dersler isimli yeni bir tablo oluşturunuz.

```sql
CREATE TABLE Dersler
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    DersAdi NVARCHAR(100) NOT NULL,
    Kredi INT NOT NULL
);
```

Scaffold-DbContext komutunu yeniden çalıştırarak ilgili model sınıfını oluşturunuz.

OgrenciDbContext içerisinde yeni DbSet özelliğinin oluştuğunu kontrol ediniz.

---

## Uygulama 2 – Razor Pages Oluşturma

Dersler tablosuna karşılık gelen model sınıfı için Scaffolding kullanarak aşağıdaki sayfaları oluşturunuz.

- Index
- Create
- Edit
- Details
- Delete

Oluşturulan sayfaya ana menü üzerinden erişilmesini sağlayınız.

---

## Uygulama 3 – Veri Tabanı Güncelleme

Ogrenciler tablosuna Telefon isimli yeni bir sütun ekleyiniz.

```sql
ALTER TABLE Ogrenciler
ADD Telefon NVARCHAR(20) NULL;
```

Model sınıflarını yeniden oluşturunuz.

Telefon özelliğini ilgili Create, Edit, Details ve Index sayfalarına ekleyiniz.

---

## Uygulama 4 – Öğrenci Arama

Öğrenci listeleme sayfasına bir arama kutusu ekleyiniz.

Kullanıcının girdiği öğrenci adına göre kayıtları filtreleyiniz.

Kullanılabilecek LINQ sorgusu:

```csharp
var sonuc = await _context.Ogrenciler
    .Where(o => o.Ad.Contains(arananAd))
    .ToListAsync();
```

---

## Uygulama 5 – Öğrenci Notuna Göre Filtreleme

Not ortalaması 60 ve üzerinde olan öğrencileri listeleyiniz.

```csharp
var basariliOgrenciler =
    await _context.Ogrenciler
        .Where(o => o.NotOrtalamasi >= 60)
        .ToListAsync();
```

Öğrenci listesini not ortalamasına göre büyükten küçüğe sıralayınız.

```csharp
var siraliOgrenciler =
    await _context.Ogrenciler
        .OrderByDescending(o => o.NotOrtalamasi)
        .ToListAsync();
```

---

# 27. Ders Sonu Tekrar Soruları

1. Database First yaklaşımı nedir?
2. Code First ve Database First arasındaki fark nedir?
3. Razor Pages nedir?
4. MVC ve Razor Pages arasındaki fark nedir?
5. Entity Framework Core hangi amaçla kullanılır?
6. Connection String hangi dosyada tanımlanır?
7. Scaffold-DbContext komutu ne işe yarar?
8. -OutputDir parametresi hangi amaçla kullanılır?
9. -Context parametresi ne işe yarar?
10. -NoOnConfiguring parametresi neden kullanılır?
11. -Force parametresi hangi durumlarda kullanılır?
12. DbContext ve DbSet arasındaki fark nedir?
13. OnModelCreating metodu ne işe yarar?
14. Partial Class nedir?
15. Database First yaklaşımında model sınıfları nasıl oluşturulur?
16. Scaffold-DbContext ile Razor Pages Scaffolding arasındaki fark nedir?
17. PageModel sınıfı hangi amaçla kullanılır?
18. .cshtml ve .cshtml.cs dosyalarının farkı nedir?
19. OnGet ve OnPost metotları arasındaki fark nedir?
20. BindProperty ne işe yarar?
21. CRUD işlemleri nelerdir?
22. SaveChangesAsync metodu neden kullanılır?
23. Include metodu hangi amaçla kullanılır?
24. asp-page ile asp-controller arasındaki fark nedir?
25. Veri tabanına yeni bir sütun eklendiğinde model nasıl güncellenir?
26. GitHub üzerinden indirilen Database First projesinin çalıştırılması için veri tabanı nasıl hazırlanmalıdır?

---

# 28. Öğrenme Kazanımları

Bu hafta sonunda öğrenciler:

- Database First yaklaşımını açıklayabilecek,
- Code First ve Database First arasındaki farkları belirleyebilecek,
- ASP.NET Core Razor Pages projesi oluşturabilecek,
- SQL Server üzerinde veri tabanı ve tablolar oluşturabilecek,
- Gerekli NuGet paketlerini yükleyebilecek,
- Connection String tanımlayabilecek,
- Scaffold-DbContext komutunu kullanabilecek,
- Veri tabanından otomatik olarak model sınıfları oluşturabilecek,
- DbContext ve DbSet yapılarını kullanabilecek,
- Program.cs ve Startup.cs yapılandırmalarını gerçekleştirebilecek,
- Scaffolding ile Razor Pages oluşturabilecek,
- PageModel sınıflarını inceleyebilecek,
- OnGet ve OnPost metotlarını kullanabilecek,
- CRUD işlemlerini gerçekleştirebilecek,
- Veri tabanı değişikliklerini model sınıflarına yansıtabilecek,
- Mevcut veri tabanlarıyla çalışan web uygulamaları geliştirebileceklerdir.

---

# 📌 Sonuç

Bu haftaki uygulamada ASP.NET Core Razor Pages ve Entity Framework Core kullanılarak Database First yaklaşımı ele alınmıştır.

SQL Server üzerinde önceden oluşturulan veri tabanından Scaffold-DbContext komutu ile Model ve DbContext sınıfları elde edilmiştir.

Ardından Scaffolding yöntemi kullanılarak kayıt ekleme, listeleme, güncelleme, detay görüntüleme ve silme sayfaları oluşturulmuştur.

Önceki haftalarda öğrenilen kalıtım, constructor, base, override, property, encapsulation ve nesne oluşturma kavramlarının Entity Framework Core içerisindeki kullanım alanları incelenmiştir.

Code First yaklaşımında koddan veri tabanına, Database First yaklaşımında ise mevcut veri tabanından koda doğru bir geliştirme süreci gerçekleştirilmektedir.

---

# 📚 Ek Kaynaklar

- [Microsoft Learn – ASP.NET Core Razor Pages](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/)
- [Microsoft Learn – Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [Microsoft Learn – Reverse Engineering](https://learn.microsoft.com/en-us/ef/core/managing-schemas/scaffolding/)
- [Microsoft Learn – Razor Pages with Entity Framework Core](https://learn.microsoft.com/en-us/aspnet/core/data/ef-rp/intro)
- [Microsoft Learn – Package Manager Console Tools](https://learn.microsoft.com/en-us/ef/core/cli/powershell)
- [Microsoft Learn – DbContext Configuration](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Microsoft Learn – SQL Server Provider](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/)

