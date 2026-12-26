using Foxoft.Models;
using Microsoft.EntityFrameworkCore;

namespace Foxoft.Api;

public sealed class ProductContext(string connectionString) : subContext
{
    [DbFunction("GetSearchProducts", "dbo")]
    public IQueryable<ProductSearchResult> SearchProducts(string filter) =>
        FromExpression(() => SearchProducts(filter));

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlServer(connectionString).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // These columns are maintained by the site's SQL triggers, outside the desktop model.
        modelBuilder.Entity<SiteProduct>().Property<int?>("Balance");
        modelBuilder.Entity<SiteProduct>().Property<string>("Features").IsRequired(false);
        modelBuilder.Entity<ProductSearchResult>().HasNoKey();
    }
}
