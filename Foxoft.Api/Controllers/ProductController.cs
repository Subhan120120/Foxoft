using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Foxoft.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
public sealed class ProductController(ProductContext db, IConfiguration configuration) : ControllerBase
{
    [HttpGet("get_search_products")]
    [ProducesResponseType<List<ProductSearchResult>>(StatusCodes.Status200OK)]
    public Task<List<ProductSearchResult>> GetSearchProducts(
        [FromQuery, Required] string filter, CancellationToken cancellationToken) =>
        (from row in db.SearchProducts(filter)
         join product in db.DcProducts on row.ProductCode equals product.ProductCode
         select new ProductSearchResult(row.ProductCode, row.LongDescription, row.ProductDesc,
             row.Balance, row.Price, product.WholesalePrice))
        .ToListAsync(cancellationToken);

    [HttpGet("get_product_details")]
    [ProducesResponseType<ProductDetails>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<ProductDetails>> GetProductDetails(
        [FromQuery, Required] string productCode, CancellationToken cancellationToken)
    {
        var imageBase = configuration["ProductImageBasePath"];
        var query =
            from site in db.SiteProducts
            where site.ProductCode == productCode && site.Price > 0
            let product = site.DcProduct
            let category = product.DcHierarchy
            select new ProductDetails
            {
                Code = site.ProductCode,
                CategoryCode = product.HierarchyCode,
                TypeCode = product.ProductTypeCode,
                IsDisabled = product.IsDisabled,
                UseInternet = product.UseInternet,
                Description = product.ProductDesc,
                LongDescription = site.Desc ?? string.Empty,
                Price = site.Price,
                WholesalePrice = product.WholesalePrice,
                Rating = site.Rating ?? 5,
                ViewCount = site.ViewCount,
                Img = $"{imageBase}/{site.ProductCode}/{site.ProductCode}.jpg",
                Category = category == null ? null : new ProductCategory(
                    category.HierarchyCode, category.HierarchyDesc, category.Id,
                    category.HierarchyParentCode, category.HierarchyLevel, category.Order, category.Slug),
                Discount = product.TrProductDiscounts
                    .OrderBy(d => d.DiscountId)
                    .Select(d => new ProductDiscount(d.DiscountId, d.DcDiscount.DiscountDesc,
                        d.DcDiscount.DiscountPercent))
                    .FirstOrDefault(),
                Balance = EF.Property<int?>(site, "Balance") ?? 0,
                Features = EF.Property<string?>(site, "Features"),
                AdditionalInformation = product.TrProductFeatures
                    .OrderBy(f => f.DcFeatureType.Order)
                    .ThenBy(f => f.FeatureTypeId)
                    .ThenBy(f => f.FeatureCode)
                    .Select(f => new ProductInformation(f.IdentityColumn, f.DcFeatureType.FeatureTypeName,
                        f.DcFeature.FeatureDesc))
                    .ToList()
            };

        var details = await query.SingleOrDefaultAsync(cancellationToken);
        return details is null ? NoContent() : Ok(details);
    }
}
