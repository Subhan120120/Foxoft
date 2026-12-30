namespace Foxoft.Api;

public sealed record ProductSearchResult(
    string ProductCode, string LongDescription, string ProductDesc, int Balance, decimal Price,
    decimal WholesalePrice);

public sealed class ProductDetails
{
    public string Id => Code;
    public required string Code { get; init; }
    public string? CategoryCode { get; init; }
    public byte TypeCode { get; init; }
    public bool IsDisabled { get; init; }
    public bool UseInternet { get; init; }
    public required string Description { get; init; }
    public required string LongDescription { get; init; }
    public decimal Price { get; init; }
    public decimal WholesalePrice { get; init; }
    public int Rating { get; init; }
    public int ViewCount { get; init; }
    public required string Img { get; init; }
    public ProductCategory? Category { get; init; }
    public ProductDiscount? Discount { get; init; }
    public int Quantity => Balance;
    public int Balance { get; init; }
    public string? Features { get; init; }
    public required List<ProductInformation> AdditionalInformation { get; init; }
}

public sealed record ProductCategory(
    string Code, string Description, int Id, string? ParentCode, int Level, int Order, string? Slug);

public sealed record ProductDiscount(int Id, string Description, decimal Percent);

public sealed record ProductInformation(int Id, string Key, string? Value);
