# Foxoft.Api

Layihəni Foxoft solution qovluğundan başladın.

```powershell
dotnet run --project Foxoft.Api -c Release
```

[Swagger UI](http://localhost:5080/swagger) yalnız `Development` mühitində açılır.
Lokal profil Windows hesabı ilə `.\SUBSQL` serverindəki `Tokla` bazasına qoşulur.
Başqa baza üçün `ConnectionStrings__SubConnString` mühit dəyişənini təyin edin.
Şəkil yolunun başlanğıc hissəsi `ProductImageBasePath` parametrindən oxunur.

API Foxoft cədvəlləri ilə yanaşı Tokla bazasındakı `dbo.GetSearchProducts` funksiyasından,
`SiteProducts.Balance` və `SiteProducts.Features` sütunlarından istifadə edir.
Bu obyektlər Foxoft-un əsas EF Core miqrasiyalarına daxil deyil. API bazaya yazmır.

| GET sorğusu | Nəticə |
| --- | --- |
| [get_search_products?filter=soba%20bosch](http://localhost:5080/api/Product/get_search_products?filter=soba%20bosch) | Kateqoriya, ad və xüsusiyyətlərdə bütün sözləri axtarır. Müsbət qalığı olan məhsulları qaytarır. Uyğunluq yoxdursa cavab `200 []` olur. |
| [get_product_details?productCode=P-000898](http://localhost:5080/api/Product/get_product_details?productCode=P-000898) | Məhsulun qiymətini, qalığını, kateqoriyasını, endirimini və xüsusiyyətlərini qaytarır. Kod tapılmadıqda və ya sayt qiyməti müsbət olmadıqda cavab `204` olur. |

Hər iki sorğunun cavabında `price` sayt qiymətini, `wholesalePrice` isə `DcProduct.WholesalePrice` sahəsindəki topdan satış qiymətini göstərir.
Hər iki sorğuda parametr boş olduqda və ya ötürülmədikdə cavab `400` olur.
Tokla nümunəsindəki kimi `UseInternet` ayrıca filtr deyil.

API işləyərkən ikinci PowerShell 7 pəncərəsində yoxlamaları başladın.
Lazım gəldikdə `-Filter` ilə qiyməti və qalığı müsbət olan məhsula uyğun axtarış verin.

```powershell
./Foxoft.Api/Tests/ProductApi.Tests.ps1 -Filter 'soba bosch'
```
