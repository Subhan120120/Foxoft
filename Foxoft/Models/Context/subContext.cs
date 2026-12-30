using Foxoft.AppCode;
using Foxoft.Models.Entity;
using Foxoft.Models.Entity.Report;
using Foxoft.Models.Entity.RoleClaim;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System.ComponentModel;
using System.Reflection;

namespace Foxoft.Models
{
    public partial class subContext : DbContext
    {
        public subContext() { }

        public subContext(DbContextOptions<subContext> options)
            : base(options) { }

        public DbSet<DcUILanguage> DcUILanguages { get; set; }
        public DbSet<DcBackupJob> DcBackupJobs { get; set; }
        public DbSet<TrBackupLog> TrBackupLogs { get; set; }
        public DbSet<DcClaim> DcClaims { get; set; }
        public DbSet<DcClaimType> DcClaimTypes { get; set; }
        public DbSet<TrClaimReport> TrClaimReports { get; set; }
        public DbSet<DcClaimCategory> DcClaimCategories { get; set; }
        public DbSet<DcCurrAccContactDetail> DcCurrAccContactDetails { get; set; }
        public DbSet<DcCurrAccRelationType> DcCurrAccRelationTypes { get; set; }
        public DbSet<TrCurrAccRelation> TrCurrAccRelations { get; set; }
        public DbSet<DcContactType> DcContactType { get; set; }
        public DbSet<DcCurrAcc> DcCurrAccs { get; set; }
        public DbSet<DcCurrAccType> DcCurrAccTypes { get; set; }
        public DbSet<DcPersonalType> DcPersonalTypes { get; set; }
        public DbSet<DcOffice> DcOffices { get; set; }
        public DbSet<DcPaymentType> DcPaymentTypes { get; set; }
        public DbSet<DcPaymentKind> DcPaymentKinds { get; set; }
        public DbSet<DcPaymentMethod> DcPaymentMethods { get; set; }
        public DbSet<DcPaymentPlan> DcPaymentPlans { get; set; }
        public DbSet<TrInstallment> TrInstallments { get; set; }
        public DbSet<TrInstallmentGuarantor> TrInstallmentGuarantors { get; set; }
        public DbSet<DcProcess> DcProcesses { get; set; }
        public DbSet<DcProduct> DcProducts { get; set; }
        public DbSet<SiteProduct> SiteProducts { get; set; }
        public DbSet<TrProductBarcode> TrProductBarcodes { get; set; }
        public DbSet<TrBarcodeOperationLine> TrBarcodeOperationLines { get; set; }
        public DbSet<TrBarcodeOperationHeader> TrBarcodeOperationHeaders { get; set; }
        public DbSet<DcBarcodeType> DcBarcodeTypes { get; set; }
        public DbSet<DcSerialNumber> DcSerialNumbers { get; set; }
        public DbSet<DcUnitOfMeasure> DcUnitOfMeasures { get; set; }
        //public DbSet<TrProductUnitOfMeasure> TrProductUnitOfMeasures { get; set; }
        public DbSet<DcDiscount> DcDiscounts { get; set; }
        public DbSet<TrProductDiscount> TrProductDiscounts { get; set; }
        public DbSet<DcProductType> DcProductTypes { get; set; }
        public DbSet<DcProductScale> DcProductScales { get; set; }
        public DbSet<DcRole> DcRoles { get; set; }
        public DbSet<DcForm> DcForms { get; set; }
        public DbSet<TrFormReport> TrFormReports { get; set; }
        public DbSet<DcTerminal> DcTerminals { get; set; }
        public DbSet<TrSession> TrSessions { get; set; }
        public DbSet<DcWarehouse> DcWarehouses { get; set; }
        public DbSet<MigrationHistory> MigrationHistory { get; set; }
        public DbSet<TrUserRole> TrUserRoles { get; set; }
        public DbSet<TrInvoiceHeader> TrInvoiceHeaders { get; set; }
        public DbSet<TrInvoiceLine> TrInvoiceLines { get; set; }
        public DbSet<TrPaymentHeader> TrPaymentHeaders { get; set; }
        public DbSet<TrPaymentLine> TrPaymentLines { get; set; }
        public DbSet<trInvoiceLineExt> TrInvoiceLineExts { get; set; }
        public DbSet<TrRoleClaim> TrRoleClaims { get; set; }
        public DbSet<DcReport> DcReports { get; set; }
        public DbSet<DcReportType> DcReportTypes { get; set; }
        public DbSet<DcReportVariable> DcReportVariables { get; set; }
        public DbSet<DcReportVariableType> dcReportVariableTypes { get; set; }
        public DbSet<DcReportCategory> DcReportCategories { get; set; }
        public DbSet<TrReportSubQuery> TrReportSubQueries { get; set; }
        public DbSet<TrReportSubQueryRelationColumn> TrReportSubQueryRelationColumns { get; set; }
        public DbSet<TrReportCustomization> TrReportCustomizations { get; set; }
        public DbSet<AppSetting> AppSettings { get; set; }
        public DbSet<SettingStore> SettingStores { get; set; }
        public DbSet<DcVariable> DcVariables { get; set; }
        public DbSet<DcProductStaticPrice> DcProductStaticPrices { get; set; }
        public DbSet<DcCurrency> DcCurrencies { get; set; }
        public DbSet<DcHierarchy> DcHierarchies { get; set; }
        public DbSet<TrHierarchyFeatureType> TrHierarchyFeatureTypes { get; set; }
        public DbSet<TrPaymentMethodDiscount> TrPaymentMethodDiscounts { get; set; }
        public DbSet<DcFeature> DcFeatures { get; set; }
        public DbSet<DcFeatureType> DcFeatureTypes { get; set; }
        public DbSet<TrProductFeature> TrProductFeatures { get; set; }
        public DbSet<DcCurrAccFeature> DcCurrAccFeatures { get; set; }
        public DbSet<DcCurrAccFeatureType> DcCurrAccFeatureTypes { get; set; }
        public DbSet<TrCurrAccFeature> TrCurrAccFeatures { get; set; }
        public DbSet<DcInvoiceLineFeature> DcInvoiceLineFeatures { get; set; }
        public DbSet<DcInvoiceLineFeatureType> DcInvoiceLineFeatureTypes { get; set; }
        public DbSet<TrInvoiceLineFeature> TrInvoiceLineFeatures { get; set; }
        public DbSet<DcPriceType> DcPriceTypes { get; set; }
        public DbSet<TrProcessPriceType> TrProcessPriceTypes { get; set; }
        public DbSet<TrPriceListHeader> TrPriceListHeaders { get; set; }
        public DbSet<TrPriceListLine> TrPriceListLines { get; set; }
        public DbSet<DcDepartment> DcDepartments { get; set; }
        public DbSet<DcPosition> DcPositions { get; set; }
        public DbSet<DcEmploymentType> DcEmploymentTypes { get; set; }
        public DbSet<TrEmployeePosition> TrEmployeePositions { get; set; }
        public DbSet<TrEmployeeContract> TrEmployeeContracts { get; set; }
        public DbSet<TrEmployeeContractAddendum> TrEmployeeContractAddenda { get; set; }
        public DbSet<TrAttendance> TrAttendances { get; set; }
        public DbSet<DcWorkSchedule> DcWorkSchedules { get; set; }
        public DbSet<DcWorkScheduleDay> DcWorkScheduleDays { get; set; }
        public DbSet<TrEmployeeWorkSchedule> TrEmployeeWorkSchedules { get; set; }
        public DbSet<DcAttendanceSetting> DcAttendanceSettings { get; set; }
        public DbSet<HrLeaveType> HrLeaveTypes { get; set; }
        public DbSet<HrLeaveRequest> HrLeaveRequests { get; set; }
        public DbSet<HrLeaveRequestDay> HrLeaveRequestDays { get; set; }
        public DbSet<HrLeaveApproval> HrLeaveApprovals { get; set; }
        public DbSet<HrEmployeeLeaveBalance> HrEmployeeLeaveBalances { get; set; }
        public DbSet<TrAttendanceLog> TrAttendanceLogs { get; set; }
        public DbSet<TrOvertimeRequest> TrOvertimeRequests { get; set; }
        public DbSet<TrMonthlyTimesheet> TrMonthlyTimesheets { get; set; }
        public DbSet<DcPayrollPeriod> DcPayrollPeriods { get; set; }
        public DbSet<TrPayrollHeader> TrPayrollHeaders { get; set; }
        public DbSet<TrPayrollLine> TrPayrollLines { get; set; }
        public DbSet<TrLeave> TrLeaves { get; set; }
        public DbSet<DcShift> DcShifts { get; set; }
        public DbSet<TrEmployeeShift> TrEmployeeShifts { get; set; }
        public DbSet<DcLoyaltyCard> DcLoyaltyCards { get; set; }
        public DbSet<DcLoyaltyProgram> DcLoyaltyPrograms { get; set; }
        public DbSet<TrLoyaltyTxn> TrLoyaltyTxns { get; set; }

        // Satıcı bonus modulu
        public DbSet<DcSalesBonusPlan> DcSalesBonusPlans { get; set; }
        public DbSet<DcSalesBonusPlanTier> DcSalesBonusPlanTiers { get; set; }
        public DbSet<DcSalesBonusPlanProduct> DcSalesBonusPlanProducts { get; set; }
        public DbSet<DcSalesBonusPlanCategory> DcSalesBonusPlanCategories { get; set; }
        public DbSet<TrSalesBonusAssignment> TrSalesBonusAssignments { get; set; }
        public DbSet<TrSalesBonusTxn> TrSalesBonusTxns { get; set; }

        public DbSet<DocumentLock> DocumentLocks { get; set; }
        public DbSet<DocumentLockAudit> DocumentLockAudits { get; set; }

        public DbSet<DcCampaign> DcCampaigns { get; set; }
        public DbSet<TrCampaignProduct> TrCampaignProducts { get; set; }
        public DbSet<TrCampaignCategory> TrCampaignCategories { get; set; }
        public DbSet<TrCampaignCustomer> TrCampaignCustomers { get; set; }
        public DbSet<TrCampaignStore> TrCampaignStores { get; set; }
        public DbSet<TrUserStore> TrUserStores { get; set; }
        public DbSet<TrCampaignWarehouse> TrCampaignWarehouses { get; set; }
        public DbSet<TrInvoiceCampaignLog> TrInvoiceCampaignLogs { get; set; }
        public DbSet<TrInvoiceCampaignHeader> TrInvoiceCampaignHeaders { get; set; }
        public DbSet<DcWhatsAppProviderSetting> DcWhatsAppProviderSettings { get; set; }
        public DbSet<DcSmsProviderSetting> DcSmsProviderSettings { get; set; }
        public DbSet<TrMessageLog> TrMessageLogs { get; set; }
        public DbSet<TrCredit> TrCredits { get; set; }
        public DbSet<DcShortcut> DcShortcuts { get; set; }
        public DbSet<DcPosButton> DcPosButtons { get; set; }
        public DbSet<DcNotificationType> DcNotificationTypes { get; set; }
        public DbSet<DcNotificationRule> DcNotificationRules { get; set; }
        public DbSet<DcNotificationRecipientRule> DcNotificationRecipientRules { get; set; }
        public DbSet<DcNotificationTemplate> DcNotificationTemplates { get; set; }
        public DbSet<TrNotification> TrNotifications { get; set; }
        public DbSet<TrNotificationRecipient> TrNotificationRecipients { get; set; }
        public DbSet<TrNotificationChannelOutbox> TrNotificationChannelOutboxes { get; set; }
        public DbSet<TrNotificationAudit> TrNotificationAudits { get; set; }

        //CRM Model
        public DbSet<TrCrmActivity> TrCrmActivities { get; set; }
        public DbSet<DcCrmActivityType> DcCrmActivityTypes { get; set; }

        public DbSet<RetailSale> RetailSales { get; set; } // view
        public DbSet<ProductBalance> ProductBalances { get; set; } // view
        public virtual DbSet<SlugifyResult> Slugify { get; set; } // function

        public int SaveChanges(string currAccCode)
        {
            var modifiedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified)
                .Where(e => e.Entity is TrInvoiceHeader || e.Entity is TrInvoiceLine || e.Entity is DcProduct);

            foreach (var entry in modifiedEntries)
            {
                if (entry.Entity is TrInvoiceHeader header)
                {
                    header.LastUpdatedUserName = currAccCode;
                    header.LastUpdatedDate = DateTime.Now;
                }
                else if (entry.Entity is TrInvoiceLine line)
                {
                    line.LastUpdatedUserName = currAccCode;
                    line.LastUpdatedDate = DateTime.Now;
                }
                else if (entry.Entity is DcProduct product)
                {
                    product.LastUpdatedUserName = currAccCode;
                    product.LastUpdatedDate = DateTime.Now;
                }
            }
            try
            {

                return base.SaveChanges();
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public int SaveChanges(bool acceptAllChangesOnSuccess, string currAccCode)
        {
            var modifiedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified)
                .Where(e => e.Entity is TrInvoiceHeader || e.Entity is TrInvoiceLine || e.Entity is DcProduct);

            foreach (var entry in modifiedEntries)
            {
                if (entry.Entity is TrInvoiceHeader header)
                {
                    var modifiedProps = entry.Properties
                        .Where(p => p.IsModified && !p.Metadata.IsPrimaryKey())
                        .Select(p => p.Metadata.Name);

                    if (!modifiedProps.Any() || (modifiedProps.Count() == 1 && modifiedProps.First() == nameof(TrInvoiceHeader.IsLocked)))
                        continue; // Skip updating last updated fields

                    header.LastUpdatedUserName = currAccCode;
                    header.LastUpdatedDate = DateTime.Now;
                }
                else if (entry.Entity is TrInvoiceLine line)
                {
                    line.LastUpdatedUserName = currAccCode;
                    line.LastUpdatedDate = DateTime.Now;
                }
                else if (entry.Entity is DcProduct product)
                {
                    product.LastUpdatedUserName = currAccCode;
                    product.LastUpdatedDate = DateTime.Now;
                }
            }
            try
            {
                return base.SaveChanges(acceptAllChangesOnSuccess);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public override int SaveChanges()
        {
            var modifiedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified)
                .Where(e => e.Entity is TrInvoiceHeader || e.Entity is TrInvoiceLine);

            foreach (var entry in modifiedEntries)
            {
                if (entry.Entity is TrInvoiceHeader header)
                    header.LastUpdatedDate = DateTime.Now;
                else if (entry.Entity is TrInvoiceLine line)
                    line.LastUpdatedDate = DateTime.Now;
            }
            try
            {
                return base.SaveChanges();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            var modifiedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified)
                .Where(e => e.Entity is TrInvoiceHeader || e.Entity is TrInvoiceLine);

            foreach (var entry in modifiedEntries)
            {
                if (entry.Entity is TrInvoiceHeader header)
                    header.LastUpdatedDate = DateTime.Now;
                else if (entry.Entity is TrInvoiceLine line)
                    line.LastUpdatedDate = DateTime.Now;
            }
            try
            {
                return base.SaveChanges(acceptAllChangesOnSuccess);
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableDetailedErrors();
            optionsBuilder.EnableSensitiveDataLogging();

            if (!optionsBuilder.IsConfigured)
            {
                string subConnString = Properties.Settings.Default.SubConnString;
                optionsBuilder.UseSqlServer(Foxoft.AppCode.SqlLanguageHelper.GetLocalizedConnectionString(subConnString),
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: System.TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: new[] { 233 }));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            //for DefaultValue Attribute for Entity propertires.
            foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (IMutableProperty property in entityType.GetProperties())
                {
                    MemberInfo? memberInfo = property.PropertyInfo ?? (MemberInfo?)property.FieldInfo;
                    if (memberInfo == null)
                        continue;

                    if (Attribute.GetCustomAttribute(memberInfo, typeof(DefaultValueAttribute)) is DefaultValueAttribute defaultValue)
                        property.SetDefaultValue(defaultValue.Value);

                    if (Attribute.GetCustomAttribute(memberInfo, typeof(DefaultValueSqlAttribute)) is DefaultValueSqlAttribute defaultValueSql)
                        property.SetDefaultValueSql(defaultValueSql.Value?.ToString());
                }
            }

            base.OnModelCreating(modelBuilder);

            ConfigurePaymentTypeMappings(modelBuilder);
            ConfigureNotificationModel(modelBuilder);
            ConfigureAttendanceModel(modelBuilder);

            InitializeHasData(modelBuilder);

            InitializeDeleteBehaviour(modelBuilder);

            modelBuilder.HasDbFunction(typeof(SqlFunctions).GetMethod(nameof(SqlFunctions.GetProductCost)))
                        .HasName("GetProductCost"); // function

            modelBuilder.Entity<RetailSale>() //view
                        .ToView(nameof(RetailSale));

            modelBuilder.Entity<ProductBalance>() //view
                        .ToView(nameof(ProductBalance));

            modelBuilder.Entity<GetNextDocNumResult>() //procedure
                        .HasNoKey()
                        .ToView(nameof(GetNextDocNumResult));

            modelBuilder.Entity<SlugifyResult>() // function
                        .HasNoKey()
                        .ToView(nameof(SlugifyResult));

            modelBuilder.Entity<TrEmployeeContractAddendum>(entity =>
            {
                entity.HasOne(d => d.Contract)
                    .WithMany(p => p.Addenda)
                    .HasForeignKey(d => d.ContractId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TrPayrollHeader>(entity =>
            {
                entity.HasOne(x => x.DcCurrAcc)
                    .WithMany(x => x.TrPayrollHeaders)
                    .HasForeignKey(x => x.CurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.DcStore)
                    .WithMany()
                    .HasForeignKey(x => x.StoreCode)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // more foreign key same table configure
            modelBuilder.Entity<TrPaymentHeader>(e =>
            {
                e.HasOne(field => field.DcStore)
                 .WithMany(fk => fk.DcStoreTrPaymentHeaders)
                 .HasForeignKey(fk => fk.StoreCode)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(field => field.ToCashReg)
                 .WithMany(fk => fk.ToCashRegTrPaymentHeaders)
                 .HasForeignKey(fk => fk.ToCashRegCode)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // more foreign key same table configure
            modelBuilder.Entity<DcTerminal>(e =>
            {
                e.HasOne(field => field.DcStore)
                 .WithMany(fk => fk.DcStoreDcTerminals)
                 .HasForeignKey(fk => fk.StoreCode)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(field => field.DcCashRegister)
                 .WithMany(fk => fk.DcCashRegDcTerminals)
                 .HasForeignKey(fk => fk.CashRegisterCode)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // more foreign key same table configure
            modelBuilder.Entity<DcPaymentMethod>(e =>
            {
                e.HasOne(field => field.DcCurrAcc)
                 .WithMany(fk => fk.CurrAccDcPaymentMethods)
                 .HasForeignKey(fk => fk.RedirectedCurrAccCode)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(field => field.DcCashReg)
                 .WithMany(fk => fk.CashRegDcPaymentMethods)
                 .HasForeignKey(fk => fk.DefaultCashRegCode)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // for using DcUnitOfMeasure.ParentUnitOfMeasure
            modelBuilder.Entity<DcUnitOfMeasure>(entity =>
            {
                entity.Property(e => e.ConversionRate)
                    .HasPrecision(18, 6)
                    .HasColumnType("decimal(18, 6)");

                entity.HasOne(u => u.ParentUnitOfMeasure)
                    .WithMany(u => u.ChildUnitOfMeasures)
                    .HasForeignKey(u => u.ParentUnitOfMeasureId)
                    .OnDelete(DeleteBehavior.Restrict); // prevent cascade delete loops
            });

            //EntityTypeBuilder deleted = modelBuilder.Entity<TrInvoiceHeaderDeleted>()
            //    .ToTable("TrInvoiceHeaderDeleteds")
            //    .HasBaseType<TrInvoiceHeader>();

            modelBuilder.Entity<DcFeature>()
                        .HasKey(bc => new { bc.FeatureCode, bc.FeatureTypeId });

            modelBuilder.Entity<DcFeature>()
                        .HasMany(e => e.TrProductFeatures)
                        .WithOne(e => e.DcFeature)
                        .HasForeignKey(e => new { e.FeatureCode, e.FeatureTypeId });

            modelBuilder.Entity<TrProductFeature>(entity => { entity.ToTable(tb => tb.UseSqlOutputClause(false)); }); // triggere gore xeta vermesin deye

            modelBuilder.Entity<DcWarehouse>(entity => { entity.ToTable(tb => tb.UseSqlOutputClause(false)); });// triggere gore xeta vermesin deye

            modelBuilder.Entity<TrProductFeature>()
                        .HasKey(bc => new { bc.ProductCode, bc.FeatureTypeId, bc.FeatureCode });

            modelBuilder.Entity<TrHierarchyFeatureType>()
                        .HasKey(bc => new { bc.HierarchyCode, bc.FeatureTypeId });

            modelBuilder.Entity<DcCurrAccFeature>()
                        .HasKey(bc => new { bc.CurrAccFeatureCode, bc.CurrAccFeatureTypeId });

            modelBuilder.Entity<DcCurrAccFeature>()
                        .HasMany(e => e.TrCurrAccFeatures)
                        .WithOne(e => e.DcCurrAccFeature)
                        .HasForeignKey(e => new { e.CurrAccFeatureCode, e.CurrAccFeatureTypeId });

            modelBuilder.Entity<TrCurrAccFeature>()
                        .HasKey(bc => new { bc.CurrAccCode, bc.CurrAccFeatureTypeId, bc.CurrAccFeatureCode });

            modelBuilder.Entity<DcInvoiceLineFeature>()
                        .HasKey(bc => new { bc.InvoiceLineFeatureCode, bc.InvoiceLineFeatureTypeId });

            modelBuilder.Entity<DcInvoiceLineFeature>()
                        .HasMany(e => e.TrInvoiceLineFeatures)
                        .WithOne(e => e.DcInvoiceLineFeature)
                        .HasForeignKey(e => new { e.InvoiceLineFeatureCode, e.InvoiceLineFeatureTypeId });

            modelBuilder.Entity<TrInvoiceLineFeature>()
                        .HasKey(bc => new { bc.InvoiceLineId, bc.InvoiceLineFeatureTypeId, bc.InvoiceLineFeatureCode });

            modelBuilder.Entity<DcProductStaticPrice>()
                        .HasKey(bc => new { bc.ProductCode, bc.PriceTypeCode });

            modelBuilder.Entity<TrProductDiscount>()
                        .HasKey(bc => new { bc.ProductCode, bc.DiscountId });

            modelBuilder.Entity<TrPaymentMethodDiscount>()
                        .HasKey(bc => new { bc.DiscountId, bc.PaymentMethodId });

            modelBuilder.Entity<TrFormReport>()
                        .HasIndex(x => new { x.FormCode, x.ReportId, x.UseReportAs })
                        .IsUnique();

            modelBuilder.Entity<TrProductBarcode>()
                        .HasIndex(u => u.Barcode)
                        .IsUnique();

            modelBuilder.Entity<TrProcessPriceType>()
                        .HasIndex(u => new { u.ProcessCode, u.PriceTypeCode })
                        .IsUnique();

            modelBuilder.Entity<DcHierarchy>().ToTable(tb => tb.UseSqlOutputClause(false)); // triggere gore xeta verir 
            modelBuilder.Entity<DcProduct>().ToTable(tb => tb.UseSqlOutputClause(false)); // triggere gore xeta verir 

            modelBuilder.Entity<DcShortcut>()
                        .HasIndex(s => new { s.FormName, s.ButtonName })
                        .IsUnique();

            modelBuilder.Entity<DcPosButton>()
                        .HasIndex(p => p.ButtonName)
                        .IsUnique();

            modelBuilder.Entity<TrInvoiceHeader>(entity =>
            {
                entity.ToTable(tb => tb.UseSqlOutputClause(false)); // triggere gore xeta verir 

                entity.Property(e => e.InvoiceHeaderId)
                      .ValueGeneratedNever();
            });

            modelBuilder.Entity<TrInvoiceLine>(entity =>
            {
                entity.ToTable(tb => tb.HasTrigger("CalcPaymenLineExt"));

                entity.ToTable(tb => tb.UseSqlOutputClause(false)); // triggere gore xeta verir 

                entity.Property(e => e.InvoiceLineId)
                      .ValueGeneratedNever();

                entity.HasOne(e => e.DcCurrAcc)
                      .WithMany(e => e.TrInvoiceLines)
                      .HasForeignKey(e => e.SalesPersonCode)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.DcCashRegister)
                      .WithMany()
                      .HasForeignKey(e => e.CashRegisterCode)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.QtyIn)
                      .HasPrecision(18, 6)
                      .HasColumnType("decimal(18, 6)");

                entity.Property(e => e.QtyOut)
                      .HasPrecision(18, 6)
                      .HasColumnType("decimal(18, 6)");
            });

            modelBuilder.Entity<DcPriceType>(entity =>
            {
                entity.ToTable(tb => tb.UseSqlOutputClause(false)); // triggere gore xeta vermesin deye
            });

            modelBuilder.Entity<TrCrmActivity>(entity =>
            {
                entity.Property(x => x.Status)
                      .HasConversion<byte>()
                      .HasColumnType("tinyint");

                entity.Property(x => x.Priority)
                      .HasConversion<byte>()
                      .HasColumnType("tinyint");
            });

            modelBuilder.Entity<TrCredit>(entity =>
            {
                entity.ToTable(tb => tb.UseSqlOutputClause(false));

                entity.Property(x => x.TransactionType)
                      .HasConversion<byte>()
                      .HasColumnType("tinyint");
            });

            modelBuilder.Entity<TrMessageLog>(entity =>
            {
                entity.ToTable(tb => tb.UseSqlOutputClause(false));
            });

            modelBuilder.Entity<TrSession>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CurrAccCode).HasMaxLength(30).IsRequired();
            });

            modelBuilder.Entity<TrUserRole>(entity =>
            {
                entity.HasKey(e => e.UserRoleId);
                entity.Property(e => e.UserName).HasMaxLength(30).IsRequired();
                entity.HasOne(d => d.DcRole)
                    .WithMany(p => p.TrUserRoles)
                    .HasForeignKey(d => d.RoleCode);
            });

            modelBuilder.Entity<TrUserStore>(entity =>
            {
                entity.HasOne(d => d.DcStore)
                    .WithMany(p => p.TrUserStores)
                    .HasForeignKey(d => d.StoreCode)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Satıcı bonus modulu
            modelBuilder.Entity<DcSalesBonusPlan>(entity =>
            {
                entity.Property(e => e.SalesBonusPlanId).ValueGeneratedNever();
                entity.Property(e => e.CalcMethod).HasConversion<byte>().HasColumnType("tinyint");
                entity.Property(e => e.TriggerType).HasConversion<byte>().HasColumnType("tinyint");
                entity.Property(e => e.TierMode).HasConversion<byte>().HasColumnType("tinyint");
                entity.Property(e => e.PeriodType).HasConversion<byte>().HasColumnType("tinyint");
            });

            modelBuilder.Entity<DcSalesBonusPlanTier>(entity =>
            {
                entity.Property(e => e.SalesBonusPlanTierId).ValueGeneratedNever();
                entity.HasOne(d => d.DcSalesBonusPlan)
                      .WithMany(p => p.Tiers)
                      .HasForeignKey(d => d.SalesBonusPlanId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<DcSalesBonusPlanProduct>(entity =>
            {
                entity.Property(e => e.SalesBonusPlanProductId).ValueGeneratedNever();
                entity.HasOne(d => d.DcSalesBonusPlan)
                      .WithMany(p => p.Products)
                      .HasForeignKey(d => d.SalesBonusPlanId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(d => d.DcProduct)
                      .WithMany()
                      .HasForeignKey(d => d.ProductCode)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DcSalesBonusPlanCategory>(entity =>
            {
                entity.Property(e => e.SalesBonusPlanCategoryId).ValueGeneratedNever();
                entity.HasOne(d => d.DcSalesBonusPlan)
                      .WithMany(p => p.Categories)
                      .HasForeignKey(d => d.SalesBonusPlanId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(d => d.DcHierarchy)
                      .WithMany()
                      .HasForeignKey(d => d.HierarchyCode)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TrSalesBonusAssignment>(entity =>
            {
                entity.Property(e => e.SalesBonusAssignmentId).ValueGeneratedNever();
                entity.HasOne(d => d.DcSalesBonusPlan)
                      .WithMany(p => p.Assignments)
                      .HasForeignKey(d => d.SalesBonusPlanId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(d => d.DcCurrAcc)
                      .WithMany()
                      .HasForeignKey(d => d.SalesPersonCode)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TrSalesBonusTxn>(entity =>
            {
                entity.Property(e => e.SalesBonusTxnId).ValueGeneratedNever();
                entity.Property(e => e.TxnType).HasConversion<byte>().HasColumnType("tinyint");
                entity.Property(e => e.CalcMethod).HasConversion<byte>().HasColumnType("tinyint");
                entity.Property(e => e.TriggerType).HasConversion<byte>().HasColumnType("tinyint");

                entity.HasOne(d => d.DcSalesBonusPlan)
                      .WithMany(p => p.Txns)
                      .HasForeignKey(d => d.SalesBonusPlanId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(d => d.TrSalesBonusAssignment)
                      .WithMany(p => p.Txns)
                      .HasForeignKey(d => d.SalesBonusAssignmentId)
                      .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(d => d.DcCurrAcc)
                      .WithMany()
                      .HasForeignKey(d => d.SalesPersonCode)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(d => d.TrInvoiceHeader)
                      .WithMany(p => p.TrSalesBonusTxns)
                      .HasForeignKey(d => d.InvoiceHeaderId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(d => d.TrPaymentHeader)
                      .WithMany()
                      .HasForeignKey(d => d.PaymentHeaderId)
                      .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(d => d.TrPayrollHeader)
                      .WithMany()
                      .HasForeignKey(d => d.PayrollHeaderId)
                      .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne(d => d.RelatedTxn)
                      .WithMany()
                      .HasForeignKey(d => d.RelatedTxnId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TrPayrollLine>(entity =>
            {
                entity.Property(e => e.LineSource).HasConversion<byte>().HasColumnType("tinyint").HasDefaultValue(PayrollLineSource.Manual);
            });


            modelBuilder.Entity<MigrationHistory>(entity =>
            {
                entity.HasKey(e => new { e.MigrationId, e.ContextKey })
                      .HasName("PK_dbo.__MigrationHistory");

                entity.ToTable("__MigrationHistory");

                entity.Property(e => e.MigrationId)
                      .HasMaxLength(150);

                entity.Property(e => e.ContextKey)
                      .HasMaxLength(300);

                entity.Property(e => e.Model)
                      .IsRequired();

                entity.Property(e => e.ProductVersion)
                      .IsRequired()
                      .HasMaxLength(32);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        private static void InitializeDeleteBehaviour(ModelBuilder modelBuilder)
        {
            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                var navigation = foreignKey.DependentToPrincipal;
                if (navigation != null && navigation.PropertyInfo != null)
                {
                    var deleteBehaviorAttr = CustomAttributeExtensions.GetCustomAttribute<DeleteBehaviorAttribute>(navigation.PropertyInfo);
                    if (deleteBehaviorAttr != null)
                    {
                        foreignKey.DeleteBehavior = deleteBehaviorAttr.Behavior;
                        continue;
                    }
                }
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict; // NoAction
            }


            modelBuilder.Entity<DcDepartment>()
                .HasOne(x => x.ParentDepartment)
                .WithMany(x => x.ChildDepartments)
                .HasForeignKey(x => x.ParentDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private static void InitializeHasData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DcWhatsAppProviderSetting>().HasData(
                new DcWhatsAppProviderSetting { Id = 1, ServerUrl = "https://evolution.tokla.az", InstanceName = "tokla", ApiKey = "2fdqo0JtF6dnG23N7JbnZ9wMoVMRvRkh" }
            );

            modelBuilder.Entity<DcNotificationType>().HasData(GetNotificationTypes());
            modelBuilder.Entity<DcNotificationRule>().HasData(GetNotificationRules());
            modelBuilder.Entity<DcNotificationTemplate>().HasData(GetNotificationTemplates());
            modelBuilder.Entity<DcNotificationRecipientRule>().HasData(GetNotificationRecipientRules());

            // --- DcShortcut Seed Data ---
            modelBuilder.Entity<DcShortcut>().HasData(
                // UcRetailSale buttons
                new DcShortcut { Id = 1,  FormName = "UcRetailSale", ButtonName = "btn_ProductSearch",      ShortcutKeys = "F2",  ButtonDescription = "Məhsul Axtar" },
                new DcShortcut { Id = 2,  FormName = "UcRetailSale", ButtonName = "btn_Cash",               ShortcutKeys = "F3",  ButtonDescription = "Nağd Ödəmə" },
                new DcShortcut { Id = 3,  FormName = "UcRetailSale", ButtonName = "btn_Cashless",           ShortcutKeys = "",    ButtonDescription = "Nağdsız Ödəmə" },
                new DcShortcut { Id = 4,  FormName = "UcRetailSale", ButtonName = "btn_CustomerBonus",      ShortcutKeys = "",    ButtonDescription = "Bonus Ödəmə" },
                new DcShortcut { Id = 5,  FormName = "UcRetailSale", ButtonName = "btn_LineDiscount",       ShortcutKeys = "",    ButtonDescription = "Sətir Endirimi" },
                new DcShortcut { Id = 6,  FormName = "UcRetailSale", ButtonName = "btn_CancelInvoice",      ShortcutKeys = "",    ButtonDescription = "Çeki Ləğv Et" },
                new DcShortcut { Id = 7,  FormName = "UcRetailSale", ButtonName = "btn_DeleteLine",         ShortcutKeys = "",    ButtonDescription = "Sətri Sil" },
                new DcShortcut { Id = 8,  FormName = "UcRetailSale", ButtonName = "btn_SalesPerson",        ShortcutKeys = "",    ButtonDescription = "Satıcı" },
                new DcShortcut { Id = 9,  FormName = "UcRetailSale", ButtonName = "btn_InvoiceDiscount",    ShortcutKeys = "",    ButtonDescription = "Qaimə Endirimi" },
                new DcShortcut { Id = 10, FormName = "UcRetailSale", ButtonName = "btn_NewInvoice",         ShortcutKeys = "",    ButtonDescription = "Yeni Faktura" },
                new DcShortcut { Id = 11, FormName = "UcRetailSale", ButtonName = "btn_AddBasket",          ShortcutKeys = "",    ButtonDescription = "Səbətə At" },
                new DcShortcut { Id = 12, FormName = "UcRetailSale", ButtonName = "btn_UncomplatedInvoices",ShortcutKeys = "",    ButtonDescription = "Natamam Fakturalar" },
                new DcShortcut { Id = 13, FormName = "UcRetailSale", ButtonName = "btn_LoyaltyCard",        ShortcutKeys = "",    ButtonDescription = "Bonus Kart" },
                new DcShortcut { Id = 14, FormName = "UcRetailSale", ButtonName = "btn_Print",              ShortcutKeys = "",    ButtonDescription = "Çap" },
                new DcShortcut { Id = 15, FormName = "UcRetailSale", ButtonName = "btn_PrintPreview",       ShortcutKeys = "",    ButtonDescription = "Çap Görünüş" },
                new DcShortcut { Id = 16, FormName = "UcRetailSale", ButtonName = "btn_ReportZ",            ShortcutKeys = "",    ButtonDescription = "Gün Sonu" },
                new DcShortcut { Id = 17, FormName = "UcRetailSale", ButtonName = "btn_CampaignApply",      ShortcutKeys = "",    ButtonDescription = "Kampaniya Tətbiq Et" },
                new DcShortcut { Id = 18, FormName = "UcRetailSale", ButtonName = "btn_CampaignDelete",     ShortcutKeys = "",    ButtonDescription = "Kampaniyanı Sil" },
                new DcShortcut { Id = 19, FormName = "UcRetailSale", ButtonName = "btn_CampaignLog",        ShortcutKeys = "",    ButtonDescription = "Kampaniya Log" },
                new DcShortcut { Id = 20, FormName = "UcRetailSale", ButtonName = "btn_PromoCode",          ShortcutKeys = "",    ButtonDescription = "Promo Kod" },

                // FormInvoice buttons
                new DcShortcut { Id = 21, FormName = "FormInvoice", ButtonName = "bBI_Save",              ShortcutKeys = "",        ButtonDescription = "Saxla" },
                new DcShortcut { Id = 22, FormName = "FormInvoice", ButtonName = "bBI_SaveAndNew",         ShortcutKeys = "",        ButtonDescription = "Saxla və Yeni" },
                new DcShortcut { Id = 23, FormName = "FormInvoice", ButtonName = "bBI_SaveAndQuit",        ShortcutKeys = "F12",     ButtonDescription = "Saxla və Bağla" },
                new DcShortcut { Id = 24, FormName = "FormInvoice", ButtonName = "bBI_Payment",            ShortcutKeys = "",        ButtonDescription = "Ödəniş" },
                new DcShortcut { Id = 25, FormName = "FormInvoice", ButtonName = "bBI_New",                ShortcutKeys = "Ctrl+N",  ButtonDescription = "Yeni" },
                new DcShortcut { Id = 26, FormName = "FormInvoice", ButtonName = "bBI_reportPreview",      ShortcutKeys = "",        ButtonDescription = "Çap Görünüşü" },
                new DcShortcut { Id = 27, FormName = "FormInvoice", ButtonName = "bBI_DeleteInvoice",      ShortcutKeys = "",        ButtonDescription = "Fakturanı Sil" },
                new DcShortcut { Id = 28, FormName = "FormInvoice", ButtonName = "bBI_PaymentDelete",      ShortcutKeys = "",        ButtonDescription = "Ödənişi Sil" },
                new DcShortcut { Id = 29, FormName = "FormInvoice", ButtonName = "bBI_CopyInvoice",        ShortcutKeys = "",        ButtonDescription = "Fakturanı Kopyala" },
                new DcShortcut { Id = 30, FormName = "FormInvoice", ButtonName = "bBI_Whatsapp",           ShortcutKeys = "",        ButtonDescription = "WhatsApp Göndər" },
                new DcShortcut { Id = 31, FormName = "FormInvoice", ButtonName = "BBI_EditInvoice",        ShortcutKeys = "",        ButtonDescription = "Fakturanı Dəyiş" },
                new DcShortcut { Id = 32, FormName = "FormInvoice", ButtonName = "BBI_exportXLSX",         ShortcutKeys = "",        ButtonDescription = "Excelə İxrac" },
                new DcShortcut { Id = 33, FormName = "FormInvoice", ButtonName = "BBI_ImportExcel",        ShortcutKeys = "",        ButtonDescription = "Exceldən Al" },
                new DcShortcut { Id = 34, FormName = "FormInvoice", ButtonName = "BBI_ReportPrintFast",    ShortcutKeys = "",        ButtonDescription = "Sürətli Çap" },
                new DcShortcut { Id = 35, FormName = "FormInvoice", ButtonName = "BBI_InvoiceDiscount",    ShortcutKeys = "",        ButtonDescription = "Faktura Endirimi" },
                new DcShortcut { Id = 36, FormName = "FormInvoice", ButtonName = "BBI_Salesman",           ShortcutKeys = "",        ButtonDescription = "Satıcı" },
                new DcShortcut { Id = 37, FormName = "FormInvoice", ButtonName = "BBI_SumSameProducts",    ShortcutKeys = "",        ButtonDescription = "Eyni Məhsulları Birləşdir" },
                new DcShortcut { Id = 38, FormName = "FormInvoice", ButtonName = "BBI_LoyaltyCardInput",   ShortcutKeys = "",        ButtonDescription = "Bonus Kart" },
                new DcShortcut { Id = 39, FormName = "FormInvoice", ButtonName = "bBI_CampaignApply",      ShortcutKeys = "",        ButtonDescription = "Kampaniya Tətbiq Et" },
                new DcShortcut { Id = 40, FormName = "FormInvoice", ButtonName = "bBI_CampaignLog",        ShortcutKeys = "",        ButtonDescription = "Kampaniya Log" },
                new DcShortcut { Id = 41, FormName = "FormInvoice", ButtonName = "BBI_PromoCodeCampaign",  ShortcutKeys = "",        ButtonDescription = "Promo Kod" },
                new DcShortcut { Id = 42, FormName = "FormInvoice", ButtonName = "bBI_CampaignDelete",     ShortcutKeys = "",        ButtonDescription = "Kampaniyanı Sil" },
                new DcShortcut { Id = 43, FormName = "FormInvoice", ButtonName = "BBI_picture",            ShortcutKeys = "",        ButtonDescription = "Şəkillər" },
                new DcShortcut { Id = 44, FormName = "FormInvoice", ButtonName = "BBI_InvoiceExpenses",    ShortcutKeys = "",        ButtonDescription = "Xərclər" },
                new DcShortcut { Id = 45, FormName = "FormInvoice", ButtonName = "BBI_CountingStock",      ShortcutKeys = "",        ButtonDescription = "Stok Sayım" },

                // UcReturn buttons
                new DcShortcut { Id = 46, FormName = "UcReturn", ButtonName = "btn_Ok",        ShortcutKeys = "F10",    ButtonDescription = "Qaytarışı Təsdiq Et" },
                new DcShortcut { Id = 47, FormName = "UcReturn", ButtonName = "btn_Cancel",    ShortcutKeys = "Esc",    ButtonDescription = "Ləğv Et" },
                new DcShortcut { Id = 48, FormName = "UcReturn", ButtonName = "btn_ReturnAll", ShortcutKeys = "",       ButtonDescription = "Hamısını Qaytar" },
                new DcShortcut { Id = 49, FormName = "UcReturn", ButtonName = "btn_Clear",     ShortcutKeys = "",       ButtonDescription = "Səbəti Təmizlə" }
            );

            modelBuilder.Entity<DcHierarchy>().HasData(
                new DcHierarchy { HierarchyCode = "Root", HierarchyDesc = "Root", HierarchyLevel = 0, Order = 0 }
                );

            modelBuilder.Entity<DcUILanguage>().HasData(
                new DcUILanguage { LanguageCode = "en", LanguageDesc = "English" },
                new DcUILanguage { LanguageCode = "az", LanguageDesc = "Azərbaycanca" },
                new DcUILanguage { LanguageCode = "tr", LanguageDesc = "Türkçe" },
                new DcUILanguage { LanguageCode = "ru", LanguageDesc = "Русский" }
                );

            modelBuilder.Entity<DcForm>().HasData(
                new DcForm { FormCode = "CurrAccs", FormDesc = "Cari Hesablar" },
                new DcForm { FormCode = "Products", FormDesc = "Məhsullar" },
                new DcForm { FormCode = "CashRegisters", FormDesc = "Kassalar" },
                new DcForm { FormCode = "PaymentDetails", FormDesc = "Ödəniş" },
                new DcForm { FormCode = "InstallmentSale", FormDesc = "Taksit Satış" },
                new DcForm { FormCode = "ERP", FormDesc = "ERP" }
                );

            modelBuilder.Entity<DcTerminal>().HasData(
                new DcTerminal { TerminalId = 1, StoreCode = "MGZ01", TerminalDesc = "Notebook", CashRegisterCode = "KASSA01", TouchUIMode = false, TouchScaleFactor = 1 },
                new DcTerminal { TerminalId = 2, StoreCode = "MGZ01", TerminalDesc = "Telefon", CashRegisterCode = "KASSA01", TouchUIMode = true, TouchScaleFactor = 2 }
                );

            modelBuilder.Entity<DcCurrAcc>().HasData(
                new DcCurrAcc { CurrAccCode = "C-000001", CurrAccDesc = "Administrator", NewPassword = "123", PhoneNum = "0519678909", CurrAccTypeCode = CurrAccType.Personnel, CreatedDate = new DateTime(1901, 01, 01), OfficeCode = "ofs01", StoreCode = "mgz01" },
                new DcCurrAcc { CurrAccCode = "C-000002", CurrAccDesc = "Mudir", LastName = "Mudir", NewPassword = "123", PhoneNum = "", CurrAccTypeCode = CurrAccType.Personnel, CreatedDate = new DateTime(1901, 01, 01), OfficeCode = "ofs01", StoreCode = "mgz01" },
                new DcCurrAcc { CurrAccCode = "C-000003", CurrAccDesc = "Operator", LastName = "Operator", NewPassword = "123", PhoneNum = "", CurrAccTypeCode = CurrAccType.Personnel, CreatedDate = new DateTime(1901, 01, 01), OfficeCode = "ofs01", StoreCode = "mgz01" },
                new DcCurrAcc { CurrAccCode = "C-000004", CurrAccDesc = "Satici", LastName = "Satici", NewPassword = "123", PhoneNum = "", CurrAccTypeCode = CurrAccType.Personnel, CreatedDate = new DateTime(1901, 01, 01), OfficeCode = "ofs01", StoreCode = "mgz01" },
                new DcCurrAcc { CurrAccCode = "C-000005", CurrAccDesc = "Ümumi Müştəri", NewPassword = "123", CurrAccTypeCode = CurrAccType.Customer, CreatedDate = new DateTime(1901, 01, 01), IsDefault = true, OfficeCode = "ofs01", StoreCode = "MGZ01" },
                new DcCurrAcc { CurrAccCode = "C-000006", CurrAccDesc = "Birbank", NewPassword = "", CurrAccTypeCode = CurrAccType.Customer, CreatedDate = new DateTime(1901, 01, 01), IsDefault = true, OfficeCode = "ofs01", StoreCode = "MGZ01" },
                new DcCurrAcc { CurrAccCode = "MGZ01", CurrAccDesc = "Merkez Mağaza", NewPassword = "456", PhoneNum = "", CurrAccTypeCode = CurrAccType.Store, CreatedDate = new DateTime(1901, 01, 01), OfficeCode = "ofs01", StoreCode = "MGZ01" },
                new DcCurrAcc { CurrAccCode = "KASSA01", CurrAccDesc = "Nağd Kassa", NewPassword = "456", CurrAccTypeCode = CurrAccType.CashRegister, CashRegPaymentTypeCode = PaymentType.Cash, CreatedDate = new DateTime(1901, 01, 01), IsDefault = true, OfficeCode = "ofs01", StoreCode = "MGZ01" });

            modelBuilder.Entity<DcCurrAccType>().HasData(
                new DcCurrAccType { CurrAccTypeCode = CurrAccType.Customer, CurrAccTypeDesc = "Müştəri" },
                new DcCurrAccType { CurrAccTypeCode = CurrAccType.Supplier, CurrAccTypeDesc = "Tədarikçi" },
                new DcCurrAccType { CurrAccTypeCode = CurrAccType.Personnel, CurrAccTypeDesc = "Personal" },
                new DcCurrAccType { CurrAccTypeCode = CurrAccType.Store, CurrAccTypeDesc = "Mağaza" },
                new DcCurrAccType { CurrAccTypeCode = CurrAccType.CashRegister, CurrAccTypeDesc = "Kassa" }
                );

            modelBuilder.Entity<DcContactType>().HasData(
                new DcContactType { Id = ContactType.Phone, ContactTypeDesc = "Telefon" },
                new DcContactType { Id = ContactType.Address, ContactTypeDesc = "Adres" },
                new DcContactType { Id = ContactType.Email, ContactTypeDesc = "Email" },
                new DcContactType { Id = ContactType.SocialMedia, ContactTypeDesc = "Sosial Media" },
                new DcContactType { Id = ContactType.WhatsAppGroup, ContactTypeDesc = "WhatsApp Qrupu" }
                );

            modelBuilder.Entity<DcCurrAccRelationType>().HasData(
                new DcCurrAccRelationType { RelationTypeId = 1, RelationTypeName = "Qardaşı" },
                new DcCurrAccRelationType { RelationTypeId = 2, RelationTypeName = "Valideyni" },
                new DcCurrAccRelationType { RelationTypeId = 3, RelationTypeName = "Övladı" },
                new DcCurrAccRelationType { RelationTypeId = 4, RelationTypeName = "Həyat yoldaşı" },
                new DcCurrAccRelationType { RelationTypeId = 5, RelationTypeName = "Filialı" },
                new DcCurrAccRelationType { RelationTypeId = 6, RelationTypeName = "Ana şirkəti" },
                new DcCurrAccRelationType { RelationTypeId = 7, RelationTypeName = "Zamin" },
                new DcCurrAccRelationType { RelationTypeId = 8, RelationTypeName = "Nümayəndə" },
                new DcCurrAccRelationType { RelationTypeId = 9, RelationTypeName = "Digər" }
                );

            modelBuilder.Entity<DcPersonalType>().HasData(
                new DcPersonalType { PersonalTypeCode = 1, PersonalTypeDesc = "Satıcı" }
                );

            modelBuilder.Entity<SettingStore>().HasData(
               new SettingStore { Id = 1, StoreCode = "MGZ01", DefaultUnitOfMeasureId = 1, DesignFileFolder = @"C:\Foxoft\CompanyCode\Design Files", ImageFolder = @"C:\Foxoft\CompanyCode\Image Files" }
                );

            modelBuilder.Entity<DcCurrency>().HasData(
                new DcCurrency { CurrencyCode = "AZN", CurrencyDesc = "₼ AZN", ExchangeRate = 1 },
                new DcCurrency { CurrencyCode = "USD", CurrencyDesc = "$ DOLLAR", ExchangeRate = 1.7f },
                new DcCurrency { CurrencyCode = "EUR", CurrencyDesc = "€ EURO", ExchangeRate = 1.67f }
                );

            modelBuilder.Entity<DcClaimCategory>().HasData(
                new DcClaimCategory { CategoryId = 1,/*dəyişmə olmaz*/ CategoryDesc = "Hesabatlar", CategoryLevel = 0, CategoryParentId = null },
                new DcClaimCategory { CategoryId = 2,/*dəyişmə olmaz*/ CategoryDesc = "Fakturalar", CategoryLevel = 0, CategoryParentId = null },
                new DcClaimCategory { CategoryId = 3,/*dəyişmə olmaz*/ CategoryDesc = "Pərakəndə Alış", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 4,/*dəyişmə olmaz*/ CategoryDesc = "Topdan Alış", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 5,/*dəyişmə olmaz*/ CategoryDesc = "Pərakəndə Satış", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 6,/*dəyişmə olmaz*/ CategoryDesc = "Topdan Satış", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 7,/*dəyişmə olmaz*/ CategoryDesc = "Taksit Alış", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 8,/*dəyişmə olmaz*/ CategoryDesc = "Taksit Satış", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 9,/*dəyişmə olmaz*/ CategoryDesc = "Xərc", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 10,/*dəyişmə olmaz*/ CategoryDesc = "Sayım", CategoryLevel = 1, CategoryParentId = 2 },
                //new DcClaimCategory { CategoryId = 11,/*dəyişmə olmaz*/ CategoryDesc = "Sayım", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 12,/*dəyişmə olmaz*/ CategoryDesc = "Təhvil Alma", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 13,/*dəyişmə olmaz*/ CategoryDesc = "Təhvil Vermə", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 14,/*dəyişmə olmaz*/ CategoryDesc = "Məhsul Transferi", CategoryLevel = 1, CategoryParentId = 2 },
                new DcClaimCategory { CategoryId = 15,/*dəyişmə olmaz*/ CategoryDesc = "Təhlükəsizlik", CategoryLevel = 0, CategoryParentId = null },
                new DcClaimCategory { CategoryId = 18,/*dəyişmə olmaz*/ CategoryDesc = "Məhsul", CategoryLevel = 0, CategoryParentId = null },
                new DcClaimCategory { CategoryId = 19,/*dəyişmə olmaz*/ CategoryDesc = "Cari Hesab", CategoryLevel = 0, CategoryParentId = null },
                new DcClaimCategory { CategoryId = 20,/*dəyişmə olmaz*/ CategoryDesc = "Kassa", CategoryLevel = 0, CategoryParentId = null },
                new DcClaimCategory { CategoryId = 21,/*dəyişmə olmaz*/ CategoryDesc = "Ödəniş", CategoryLevel = 0, CategoryParentId = null },
                new DcClaimCategory { CategoryId = 22,/*dəyişmə olmaz*/ CategoryDesc = "Mağaza", CategoryLevel = 0, CategoryParentId = null },
                new DcClaimCategory { CategoryId = 23,/*dəyişmə olmaz*/ CategoryDesc = "İnsan Resursları", CategoryLevel = 0, CategoryParentId = null }
                );

            modelBuilder.Entity<DcClaim>().HasData(
                new DcClaim { ClaimCode = "ButunHesabatlar", ClaimDesc = "Butun Hesabatlar", ClaimTypeId = 2, CategoryId = 1 },
                new DcClaim { ClaimCode = "Products", ClaimDesc = "Məhsullar", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "ProductsDisabled", ClaimDesc = "Qeyri-Aktiv Məhsullar", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "ChangeProductCode", ClaimDesc = "Məhsul Kodunu Dəyişmə", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "CurrAccs", ClaimDesc = "Cari Hesablar", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "CurrAccsDisabled", ClaimDesc = "Qeyri-Aktiv Cari Hesablar", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "ChangeCurrAccCode", ClaimDesc = "Cari Hesab Kodunu Dəyişmə", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "CashRegs", ClaimDesc = "Kassalar", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "CashTransfer", ClaimDesc = "Pul Transferi", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "InventoryTransfer", ClaimDesc = "Mal Transferi", ClaimTypeId = 1, CategoryId = 14 },
                new DcClaim { ClaimCode = "Expense", ClaimDesc = "Xərc", ClaimTypeId = 1, CategoryId = 9 },
                new DcClaim { ClaimCode = "DailyExpense", ClaimDesc = "Gündəlik Xərc", ClaimTypeId = 1, CategoryId = 9 },
                new DcClaim { ClaimCode = "RetailPurchaseInvoice", ClaimDesc = "Pərakəndə Alış Fakturası", ClaimTypeId = 1, CategoryId = 3 },
                new DcClaim { ClaimCode = "WholePurchaseInvoice", ClaimDesc = "Topdan Alış Fakturası", ClaimTypeId = 1, CategoryId = 4 },
                new DcClaim { ClaimCode = "RetailSaleInvoice", ClaimDesc = "Pərakəndə Satış Fakturası", ClaimTypeId = 1, CategoryId = 5 },
                new DcClaim { ClaimCode = "WholesaleInvoice", ClaimDesc = "Topdan Satış Fakturası", ClaimTypeId = 1, CategoryId = 6 },
                new DcClaim { ClaimCode = "InstallmentPurchaseInvoice", ClaimDesc = "Taksit Alışı", ClaimTypeId = 1, CategoryId = 7 },
                new DcClaim { ClaimCode = "InstallmentSaleInvoice", ClaimDesc = "Taksit Satışı", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "Count", ClaimDesc = "Sayım", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "CountIn", ClaimDesc = "Sayım Artırma", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "CountOut", ClaimDesc = "Sayım Azaltma", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "WaybillIn", ClaimDesc = "Təhvil Alma", ClaimTypeId = 1, CategoryId = 12 },
                new DcClaim { ClaimCode = "WaybillOut", ClaimDesc = "Təhvil Vermə", ClaimTypeId = 1, CategoryId = 13 },
                new DcClaim { ClaimCode = "RetailPurchaseOrder", ClaimDesc = "Pərakəndə Alış Sifarişi", ClaimTypeId = 1, CategoryId = 3 },
                new DcClaim { ClaimCode = "WholePurchaseOrder", ClaimDesc = "Topdan Alış Sifarişi", ClaimTypeId = 1, CategoryId = 4 },
                new DcClaim { ClaimCode = "RetailSaleOrder", ClaimDesc = "Pərakəndə Satış Sifarişi", ClaimTypeId = 1, CategoryId = 5 },
                new DcClaim { ClaimCode = "WholesaleOrder", ClaimDesc = "Topdan Satış Sifarişi", ClaimTypeId = 1, CategoryId = 6 },
                new DcClaim { ClaimCode = "InstallmentPurchaseOrder", ClaimDesc = "Taksit Alış Sifarişi", ClaimTypeId = 1, CategoryId = 7 },
                new DcClaim { ClaimCode = "InstallmentSaleOrder", ClaimDesc = "Taksit Satış Sifarişi", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "RetailPurchaseReturn", ClaimDesc = "Pərakəndə Alışın Qaytarılması", ClaimTypeId = 1, CategoryId = 3 },
                new DcClaim { ClaimCode = "WholePurchaseReturn", ClaimDesc = "Topdan Alışın Qaytarılması", ClaimTypeId = 1, CategoryId = 4 },
                new DcClaim { ClaimCode = "RetailSaleReturn", ClaimDesc = "Pərakəndə Satışın Qaytarılması", ClaimTypeId = 1, CategoryId = 5 },
                new DcClaim { ClaimCode = "WholesaleReturn", ClaimDesc = "Topdan Satışın Qaytarılması", ClaimTypeId = 1, CategoryId = 6 },
                new DcClaim { ClaimCode = "InstallmentPurchaseReturn", ClaimDesc = "Taksit Alış Qaytarması", ClaimTypeId = 1, CategoryId = 7 },
                new DcClaim { ClaimCode = "InstallmentSaleReturn", ClaimDesc = "Taksit Satış Qaytarması", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "DeleteInvoiceRP", ClaimDesc = "Pərakəndə Alış Fakturası Silmə", ClaimTypeId = 1, CategoryId = 3 },
                new DcClaim { ClaimCode = "DeleteInvoiceWP", ClaimDesc = "Topdan Alış Fakturası Silmə", ClaimTypeId = 1, CategoryId = 4 },
                new DcClaim { ClaimCode = "DeleteInvoiceRS", ClaimDesc = "Pərakəndə Satış Fakturası Silmə", ClaimTypeId = 1, CategoryId = 5 },
                new DcClaim { ClaimCode = "DeleteInvoiceWS", ClaimDesc = "Topdan Satış Fakturası Silmə", ClaimTypeId = 1, CategoryId = 6 },
                new DcClaim { ClaimCode = "DeleteInvoiceIP", ClaimDesc = "Taksit Alış Fakturası Silmə", ClaimTypeId = 1, CategoryId = 7 },
                new DcClaim { ClaimCode = "DeleteInvoiceIS", ClaimDesc = "Taksit Satış Fakturası Silmə", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "DeleteInvoiceEX", ClaimDesc = "Xərc Fakturası Silmə", ClaimTypeId = 1, CategoryId = 9 },
                new DcClaim { ClaimCode = "DeleteInvoiceCN", ClaimDesc = "Sayım Fakturası Silmə", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "DeleteInvoiceCI", ClaimDesc = "Sayım Artırma Fakturası Silmə", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "DeleteInvoiceCO", ClaimDesc = "Sayım Azaltma Fakturası Silmə", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "DeleteInvoiceIT", ClaimDesc = "Transfer Fakturası Silmə", ClaimTypeId = 1, CategoryId = 14 },
                new DcClaim { ClaimCode = "DeleteInvoiceRPO", ClaimDesc = "Pərakəndə Alış Sifarişi Silmə", ClaimTypeId = 1, CategoryId = 3 },
                new DcClaim { ClaimCode = "DeleteInvoiceWPO", ClaimDesc = "Topdan Alış Sifarişi Silmə", ClaimTypeId = 1, CategoryId = 4 },
                new DcClaim { ClaimCode = "DeleteInvoiceRSO", ClaimDesc = "Pərakəndə Satış Sifarişi Silmə", ClaimTypeId = 1, CategoryId = 5 },
                new DcClaim { ClaimCode = "DeleteInvoiceWSO", ClaimDesc = "Topdan Satış Sifarişi Silmə", ClaimTypeId = 1, CategoryId = 6 },
                new DcClaim { ClaimCode = "DeleteInvoiceIPO", ClaimDesc = "Taksit Alış Sifarişi Silmə", ClaimTypeId = 1, CategoryId = 7 },
                new DcClaim { ClaimCode = "DeleteInvoiceISO", ClaimDesc = "Taksit Satış Sifarişi Silmə", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "DeleteLineRP", ClaimDesc = "Pərakəndə Alış Fakturası Sətiri Silmə", ClaimTypeId = 1, CategoryId = 3 },
                new DcClaim { ClaimCode = "DeleteLineWP", ClaimDesc = "Topdan Alış Fakturası Sətiri Silmə", ClaimTypeId = 1, CategoryId = 4 },
                new DcClaim { ClaimCode = "DeleteLineRS", ClaimDesc = "Pərakəndə Satış Sətiri Silmə", ClaimTypeId = 1, CategoryId = 5 },
                new DcClaim { ClaimCode = "DeleteLineWS", ClaimDesc = "Topdan Satış Sətiri Silmə", ClaimTypeId = 1, CategoryId = 6 },
                new DcClaim { ClaimCode = "DeleteLineIP", ClaimDesc = "Taksit Alış Sətiri Silmə", ClaimTypeId = 1, CategoryId = 7 },
                new DcClaim { ClaimCode = "DeleteLineIS", ClaimDesc = "Taksit Satış Sətiri Silmə", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "DeleteLineEX", ClaimDesc = "Xərc Sətiri Silmə", ClaimTypeId = 1, CategoryId = 9 },
                new DcClaim { ClaimCode = "DeleteLineCN", ClaimDesc = "Sayım Sətiri Silmə", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "DeleteLineCI", ClaimDesc = "Sayım Artırma Sətiri Silmə", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "DeleteLineCO", ClaimDesc = "Sayım Azaltma Sətiri Silmə", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "DeleteLineIT", ClaimDesc = "Məhsul Transfer Sətiri Silmə", ClaimTypeId = 1, CategoryId = 14 },
                new DcClaim { ClaimCode = "DeleteLineRPO", ClaimDesc = "Pərakəndə Alış Sifarişi Sətiri Silmə", ClaimTypeId = 1, CategoryId = 3 },
                new DcClaim { ClaimCode = "DeleteLineWPO", ClaimDesc = "Topdan Alış Sifarişi Sətiri Silmə", ClaimTypeId = 1, CategoryId = 4 },
                new DcClaim { ClaimCode = "DeleteLineRSO", ClaimDesc = "Pərakəndə Satış Sifarişi Sətiri Silmə", ClaimTypeId = 1, CategoryId = 5 },
                new DcClaim { ClaimCode = "DeleteLineWSO", ClaimDesc = "Topdan Satış Sifarişi Sətiri Silmə", ClaimTypeId = 1, CategoryId = 6 },
                new DcClaim { ClaimCode = "DeleteLineIPO", ClaimDesc = "Taksit Alış Sifarişi Sətiri Silmə", ClaimTypeId = 1, CategoryId = 7 },
                new DcClaim { ClaimCode = "DeleteLineISO", ClaimDesc = "Taksit Satış Sifarişi Sətiri Silmə", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "RetailPurchaseReturnCustom", ClaimDesc = "Pərakəndə Alış Xüsusi Geri Qaytarması", ClaimTypeId = 1, CategoryId = 3 },
                new DcClaim { ClaimCode = "WholePurchaseReturnCustom", ClaimDesc = "Topdan Alış Xüsusi Geri Qaytarması", ClaimTypeId = 1, CategoryId = 4 },
                new DcClaim { ClaimCode = "RetailSaleReturnCustom", ClaimDesc = "Pərakəndə Satış Xüsusi Geri Qaytarması", ClaimTypeId = 1, CategoryId = 5 },
                new DcClaim { ClaimCode = "WholesaleReturnCustom", ClaimDesc = "Topdan Satış Xüsusi Geri Qaytarması", ClaimTypeId = 1, CategoryId = 6 },
                new DcClaim { ClaimCode = "InstallmentPurchaseReturnCustom", ClaimDesc = "Taksit Alış Xüsusi Geri Qaytarması", ClaimTypeId = 1, CategoryId = 7 },
                new DcClaim { ClaimCode = "InstallmentSaleReturnCustom", ClaimDesc = "Taksit Satış Xüsusi Geri Qaytarması", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "InventoryTransferReturnCustom", ClaimDesc = "Məhsul Transferi Xüsusi Qaytarması", ClaimTypeId = 1, CategoryId = 14 },
                new DcClaim { ClaimCode = "TransferApproval", ClaimDesc = "Transfer Təsdiqi", ClaimTypeId = 1, CategoryId = 14 },
                new DcClaim { ClaimCode = "Column_ProductCost", ClaimDesc = "Maya Dəyəri", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "ProductDiscountList", ClaimDesc = "Endirim Siyahısı", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "CampaignList", ClaimDesc = "Endirim Kampaniyası Siyahısı", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "BarcodeOperations", ClaimDesc = "Barkod Əməliyatları", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "PriceList", ClaimDesc = "Qiymət Cədvəli", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "MakePayment", ClaimDesc = "Ödəniş Etmək", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "ReceivePayment", ClaimDesc = "Ödəniş Qəbul Etmək", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "DeletePayment", ClaimDesc = "Ödənişi Silmək", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "PosDiscount", ClaimDesc = "POS Endirimi", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "PosNewInvoice", ClaimDesc = "POS Yeni Faktura", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "AllowUnderPayment", ClaimDesc = "Faktura ilə ödəniş arasında fərqə icazə", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "CurrAccFeatureType", ClaimDesc = "Cari Hesab Özəlliyi", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "InvoiceLineFeatureType", ClaimDesc = "Faktura Sətiri Özəlliyi", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "CurrAccCreditLimit", ClaimDesc = "Cari Hesab Taksit Limiti", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "ProductFeatureType", ClaimDesc = "Məhsul Özəllik Tipləri", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "CurrAccClaim", ClaimDesc = "İstifadəçi yetkisi", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "Session", ClaimDesc = "Sessiya", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "ExpenseOfInvoice", ClaimDesc = "Faktura Xərci", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "InstallmentSales", ClaimDesc = "Taksit Satışlar", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "InstallmentCommissionChange", ClaimDesc = "Taksitin Kamissiyasını Dəyişmə", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "EditLockedInvoice", ClaimDesc = "Kilidli Fakturanı Dəyiş", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "EditLockedPayment", ClaimDesc = "Kilidli Ödənişi Dəyiş", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "Parameters", ClaimDesc = "Parametrlər", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "StoreList", ClaimDesc = "Mağaza Siyahısı", ClaimTypeId = 1, CategoryId = 22 },
                new DcClaim { ClaimCode = "WarehouseList", ClaimDesc = "Depoların Siyahısı", ClaimTypeId = 1, CategoryId = 22 },
                new DcClaim { ClaimCode = "TerminalList", ClaimDesc = "Terminal Siyahısı", ClaimTypeId = 1, CategoryId = 22 },
                new DcClaim { ClaimCode = "ChangePriceRP", ClaimDesc = "Pərakəndə Alış Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 3 },
                new DcClaim { ClaimCode = "ChangePriceWP", ClaimDesc = "Topdan Alış Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 4 },
                new DcClaim { ClaimCode = "ChangePriceRS", ClaimDesc = "Pərakəndə Satış Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 5 },
                new DcClaim { ClaimCode = "ChangePriceWS", ClaimDesc = "Topdan Satış Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 6 },
                new DcClaim { ClaimCode = "ChangePriceIP", ClaimDesc = "Taksit Alış Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 7 },
                new DcClaim { ClaimCode = "ChangePriceIS", ClaimDesc = "Taksit Alış Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 8 },
                new DcClaim { ClaimCode = "ChangePriceEX", ClaimDesc = "Xərc Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 9 },
                new DcClaim { ClaimCode = "ChangePriceCN", ClaimDesc = "Sayım Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "ChangePriceCI", ClaimDesc = "Sayım Artırma Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "ChangePriceCO", ClaimDesc = "Sayım Azaltma Qiymət Dəyişmə", ClaimTypeId = 1, CategoryId = 10 },
                new DcClaim { ClaimCode = "LoyaltyCards", ClaimDesc = "Bonus Kartlar", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "LoyaltyPrograms", ClaimDesc = "Loyallıq Proqramları", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "CreditList", ClaimDesc = "Kredit Əməliyyatları", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "CurrencyList", ClaimDesc = "Valyuta Siyahısı", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "PaymentMethodList", ClaimDesc = "Ödəniş Üsulları Siyahısı", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "PaymentPlanList", ClaimDesc = "Ödəniş Planları Siyahısı", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "ChangeExchangeRate", ClaimDesc = "Məzənnə Kursu Dəyişmə", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "MessageLog", ClaimDesc = "Mesaj Jurnalı", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "MessagingSettings", ClaimDesc = "Mesajlaşma Tənzimləmələri", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "Departments", ClaimDesc = "Şöbələr", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "Positions", ClaimDesc = "Vəzifələr", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "EmploymentTypes", ClaimDesc = "Məşğulluq Növləri", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "EmployeePositions", ClaimDesc = "İşçi Vəzifələri", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "EmployeeContracts", ClaimDesc = "İşçi Müqavilələri", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "PayrollPeriods", ClaimDesc = "Əməkhaqqı Dövrləri", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "PayrollList", ClaimDesc = "Əməkhaqqı Siyahısı", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "Waybill", ClaimDesc = "Qaimə", ClaimTypeId = 1, CategoryId = 14 },
                new DcClaim { ClaimCode = "PaymentDetail", ClaimDesc = "Ödəniş Detalı", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "CrmActivityList", ClaimDesc = "CRM Fəaliyyət Siyahısı", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "Attendances", ClaimDesc = "Davamiyyət", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "Leaves", ClaimDesc = "Məzuniyyətlər", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "Shifts", ClaimDesc = "Növbələr", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "EmployeeShifts", ClaimDesc = "İşçi Növbələri", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "ChangeStore", ClaimDesc = "Mağaza Dəyişmə", ClaimTypeId = 1, CategoryId = 22 },
                new DcClaim { ClaimCode = "DocumentLockTakeover", ClaimDesc = "Sənəd Kilidi Ələ Keçirmə", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "NotificationCenter", ClaimDesc = "Bildiriş Mərkəzi", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "NotificationRules", ClaimDesc = "Bildiriş Qaydaları", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "NotificationTemplates", ClaimDesc = "Bildiriş Şablonları", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "BonusEarn", ClaimDesc = "Bonus Kartı Qazandırma", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "BonusPayment", ClaimDesc = "Bonus Kartı ilə Ödəniş", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "BonusPaymentDetail", ClaimDesc = "Bonus Ödənişi", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "UnlockGracePeriodInvoice", ClaimDesc = "Müddəti Bitmiş Qaiməni Dəyiş", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "UnlockGracePeriodPayment", ClaimDesc = "Müddəti Bitmiş Ödənişi Dəyiş", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "BackupSettings", ClaimDesc = "Baza Nüsxələnməsi (Backup)", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "ChangeCurrAccPassword", ClaimDesc = "Cari Hesab Şifrəsi Təyini", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "Users", ClaimDesc = "İstifadəçilər", ClaimTypeId = 1, CategoryId = 15 },
                new DcClaim { ClaimCode = "GoogleContactWizard", ClaimDesc = "Google Kontaktlar", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "ProductFeatureAi", ClaimDesc = "Məhsul Özəllikləri AI", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "InvoiceAiOcr", ClaimDesc = "Qaimə AI OCR", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "SalesBonusPlans", ClaimDesc = "Satıcı Bonus Planları", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "SalesBonusAssignments", ClaimDesc = "Bonus Plan Təyinatları", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "SalesBonusTxns", ClaimDesc = "Satıcı Bonus Jurnalı", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "SalesBonusCalculate", ClaimDesc = "Satıcı Bonusu Hesablama və Düzəliş", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "DailyAttendance", ClaimDesc = "Gündəlik Davamiyyət İdarəsi", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "AttendanceCalculationWizard", ClaimDesc = "Davamiyyət Hesablama Sihirbazı", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "WorkSchedules", ClaimDesc = "İş Qrafikləri", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "LeaveRequests", ClaimDesc = "İcazələr və Məzuniyyətlər", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "AttendanceSettings", ClaimDesc = "Davamiyyət Ayarları", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "AttendanceLogs", ClaimDesc = "Davamiyyət Logları", ClaimTypeId = 1, CategoryId = 23 },
                new DcClaim { ClaimCode = "BonusCardNum", ClaimDesc = "Bonus Kart Nömrəsi", ClaimTypeId = 1, CategoryId = 19 },
                new DcClaim { ClaimCode = "UnitOfMeasureList", ClaimDesc = "Ölçü Vahidləri", ClaimTypeId = 1, CategoryId = 18 },
                new DcClaim { ClaimCode = "InvoicePrintFast", ClaimDesc = "Faktura Sürətli Çap Et", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "InvoiceWhatsapp", ClaimDesc = "Faktura WhatsApp Göndər", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "InvoicePictures", ClaimDesc = "Faktura Şəkilləri", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "InvoiceSalesman", ClaimDesc = "Faktura Satıcı", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "InvoiceSumSameProducts", ClaimDesc = "Eyni Məhsulları Birləşdir", ClaimTypeId = 1, CategoryId = 2 },
                new DcClaim { ClaimCode = "PaymentPrintFast", ClaimDesc = "Ödəniş Sürətli Çap Et", ClaimTypeId = 1, CategoryId = 21 },
                new DcClaim { ClaimCode = "PaymentWhatsapp", ClaimDesc = "Ödəniş WhatsApp Göndər", ClaimTypeId = 1, CategoryId = 21 }
                );

            modelBuilder.Entity<DcClaimType>().HasData(
                new DcClaimType { ClaimTypeId = 1, ClaimTypeDesc = "Embedded" },
                new DcClaimType { ClaimTypeId = 2, ClaimTypeDesc = "Report" },
                new DcClaimType { ClaimTypeId = 3, ClaimTypeDesc = "Column" }
                );

            modelBuilder.Entity<DcRole>().HasData(
                new DcRole { RoleCode = "Admin", RoleDesc = "Administrator" },
                new DcRole { RoleCode = "StoreManager", RoleDesc = "Mağaza Müdiri" },
                new DcRole { RoleCode = "PurchaseManager", RoleDesc = "Satınalma meneceri" },
                new DcRole { RoleCode = "Warehouseman", RoleDesc = "Anbardar" },
                new DcRole { RoleCode = "Cashier", RoleDesc = "Kassir" },
                new DcRole { RoleCode = "Manager", RoleDesc = "Manager" },
                new DcRole { RoleCode = "Creditor", RoleDesc = "Kredit Mütəxəssisi" }
                );

            modelBuilder.Entity<TrUserRole>().HasData(
               new TrUserRole { UserRoleId = 1, UserName = "admin", RoleCode = "Admin" });

            modelBuilder.Entity<TrUserStore>().HasData(
                new TrUserStore { UserStoreId = 1, UserName = "admin", StoreCode = "MGZ01" }
            );

            modelBuilder.Entity<TrRoleClaim>().HasData(
                new TrRoleClaim { RoleClaimId = 1, RoleCode = "Admin", ClaimCode = "ButunHesabatlar" },
                new TrRoleClaim { RoleClaimId = 2, RoleCode = "Admin", ClaimCode = "CashRegs" },
                new TrRoleClaim { RoleClaimId = 70, RoleCode = "Admin", ClaimCode = "Departments" },
                new TrRoleClaim { RoleClaimId = 71, RoleCode = "Admin", ClaimCode = "Positions" },
                new TrRoleClaim { RoleClaimId = 72, RoleCode = "Admin", ClaimCode = "EmploymentTypes" },
                new TrRoleClaim { RoleClaimId = 73, RoleCode = "Admin", ClaimCode = "EmployeePositions" },
                new TrRoleClaim { RoleClaimId = 74, RoleCode = "Admin", ClaimCode = "EmployeeContracts" },
                new TrRoleClaim { RoleClaimId = 75, RoleCode = "Admin", ClaimCode = "PayrollPeriods" },
                new TrRoleClaim { RoleClaimId = 76, RoleCode = "Admin", ClaimCode = "PayrollList" },
                new TrRoleClaim { RoleClaimId = 77, RoleCode = "Admin", ClaimCode = "Attendances" },
                new TrRoleClaim { RoleClaimId = 201, RoleCode = "Admin", ClaimCode = "Leaves" },
                new TrRoleClaim { RoleClaimId = 202, RoleCode = "Admin", ClaimCode = "Shifts" },
                new TrRoleClaim { RoleClaimId = 203, RoleCode = "Admin", ClaimCode = "EmployeeShifts" },
                new TrRoleClaim { RoleClaimId = 78, RoleCode = "Admin", ClaimCode = "Waybill" },
                new TrRoleClaim { RoleClaimId = 79, RoleCode = "Admin", ClaimCode = "PaymentDetail" },
                new TrRoleClaim { RoleClaimId = 80, RoleCode = "Admin", ClaimCode = "CrmActivityList" },
                new TrRoleClaim { RoleClaimId = 3, RoleCode = "Admin", ClaimCode = "CashTransfer" },
                new TrRoleClaim { RoleClaimId = 4, RoleCode = "Admin", ClaimCode = "Column_ProductCost" },
                new TrRoleClaim { RoleClaimId = 5, RoleCode = "Admin", ClaimCode = "CountIn" },
                new TrRoleClaim { RoleClaimId = 6, RoleCode = "Admin", ClaimCode = "CountOut" },
                new TrRoleClaim { RoleClaimId = 7, RoleCode = "Admin", ClaimCode = "CurrAccs" },
                new TrRoleClaim { RoleClaimId = 8, RoleCode = "Admin", ClaimCode = "ProductDiscountList" },
                new TrRoleClaim { RoleClaimId = 9, RoleCode = "Admin", ClaimCode = "Expense" },
                new TrRoleClaim { RoleClaimId = 10, RoleCode = "Admin", ClaimCode = "InventoryTransfer" },
                new TrRoleClaim { RoleClaimId = 11, RoleCode = "Admin", ClaimCode = "LoyaltyCards" },
                new TrRoleClaim { RoleClaimId = 12, RoleCode = "Admin", ClaimCode = "PosDiscount" },
                new TrRoleClaim { RoleClaimId = 13, RoleCode = "Admin", ClaimCode = "PriceList" },
                new TrRoleClaim { RoleClaimId = 14, RoleCode = "Admin", ClaimCode = "Products" },
                new TrRoleClaim { RoleClaimId = 16, RoleCode = "Admin", ClaimCode = "RetailPurchaseInvoice" },
                new TrRoleClaim { RoleClaimId = 17, RoleCode = "Admin", ClaimCode = "RetailSaleInvoice" },
                new TrRoleClaim { RoleClaimId = 18, RoleCode = "Admin", ClaimCode = "WholesaleInvoice" },
                new TrRoleClaim { RoleClaimId = 19, RoleCode = "Admin", ClaimCode = "RetailPurchaseReturn" },
                new TrRoleClaim { RoleClaimId = 20, RoleCode = "Admin", ClaimCode = "RetailSaleReturn" },
                new TrRoleClaim { RoleClaimId = 21, RoleCode = "Admin", ClaimCode = "WholesaleReturn" },
                new TrRoleClaim { RoleClaimId = 22, RoleCode = "Admin", ClaimCode = "ProductFeatureType" },
                new TrRoleClaim { RoleClaimId = 23, RoleCode = "Admin", ClaimCode = "CurrAccFeatureType" },
                new TrRoleClaim { RoleClaimId = 24, RoleCode = "Admin", ClaimCode = "CurrAccClaim" },
                new TrRoleClaim { RoleClaimId = 25, RoleCode = "Admin", ClaimCode = "Session" },
                new TrRoleClaim { RoleClaimId = 26, RoleCode = "Admin", ClaimCode = "WaybillIn" },
                new TrRoleClaim { RoleClaimId = 27, RoleCode = "Admin", ClaimCode = "WaybillOut" },
                new TrRoleClaim { RoleClaimId = 28, RoleCode = "Admin", ClaimCode = "ExpenseOfInvoice" },
                new TrRoleClaim { RoleClaimId = 29, RoleCode = "Admin", ClaimCode = "InstallmentSaleInvoice" },
                new TrRoleClaim { RoleClaimId = 30, RoleCode = "Admin", ClaimCode = "DeleteInvoiceRP" },
                new TrRoleClaim { RoleClaimId = 31, RoleCode = "Admin", ClaimCode = "DeleteInvoiceRS" },
                new TrRoleClaim { RoleClaimId = 32, RoleCode = "Admin", ClaimCode = "DeleteInvoiceWS" },
                new TrRoleClaim { RoleClaimId = 33, RoleCode = "Admin", ClaimCode = "DeleteInvoiceIS" },
                new TrRoleClaim { RoleClaimId = 34, RoleCode = "Admin", ClaimCode = "DeleteInvoiceEX" },
                new TrRoleClaim { RoleClaimId = 35, RoleCode = "Admin", ClaimCode = "DeleteLineRP" },
                new TrRoleClaim { RoleClaimId = 36, RoleCode = "Admin", ClaimCode = "DeleteLineRS" },
                new TrRoleClaim { RoleClaimId = 37, RoleCode = "Admin", ClaimCode = "DeleteLineWS" },
                new TrRoleClaim { RoleClaimId = 38, RoleCode = "Admin", ClaimCode = "DeleteLineIS" },
                new TrRoleClaim { RoleClaimId = 39, RoleCode = "Admin", ClaimCode = "DeleteLineEX" },
                new TrRoleClaim { RoleClaimId = 40, RoleCode = "Admin", ClaimCode = "InstallmentSaleReturn" },
                new TrRoleClaim { RoleClaimId = 41, RoleCode = "Admin", ClaimCode = "RetailPurchaseReturnCustom" },
                new TrRoleClaim { RoleClaimId = 42, RoleCode = "Admin", ClaimCode = "RetailSaleReturnCustom" },
                new TrRoleClaim { RoleClaimId = 43, RoleCode = "Admin", ClaimCode = "WholesaleReturnCustom" },
                new TrRoleClaim { RoleClaimId = 44, RoleCode = "Admin", ClaimCode = "InstallmentSaleReturnCustom" },
                new TrRoleClaim { RoleClaimId = 45, RoleCode = "Admin", ClaimCode = "InstallmentSales" },
                new TrRoleClaim { RoleClaimId = 46, RoleCode = "Admin", ClaimCode = "InstallmentCommissionChange" },
                new TrRoleClaim { RoleClaimId = 47, RoleCode = "Admin", ClaimCode = "EditLockedInvoice" },
                new TrRoleClaim { RoleClaimId = 48, RoleCode = "Admin", ClaimCode = "EditLockedPayment" },
                new TrRoleClaim { RoleClaimId = 49, RoleCode = "Admin", ClaimCode = "CurrAccCreditLimit" },
                new TrRoleClaim { RoleClaimId = 50, RoleCode = "Admin", ClaimCode = "Parameters" },
                new TrRoleClaim { RoleClaimId = 51, RoleCode = "Admin", ClaimCode = "StoreList" },
                new TrRoleClaim { RoleClaimId = 52, RoleCode = "Admin", ClaimCode = "StoreList" },
                new TrRoleClaim { RoleClaimId = 53, RoleCode = "Admin", ClaimCode = "ChangePriceRP" },
                new TrRoleClaim { RoleClaimId = 54, RoleCode = "Admin", ClaimCode = "ChangePriceWP" },
                new TrRoleClaim { RoleClaimId = 55, RoleCode = "Admin", ClaimCode = "ChangePriceRS" },
                new TrRoleClaim { RoleClaimId = 56, RoleCode = "Admin", ClaimCode = "ChangePriceWS" },
                new TrRoleClaim { RoleClaimId = 57, RoleCode = "Admin", ClaimCode = "ChangePriceIP" },
                new TrRoleClaim { RoleClaimId = 58, RoleCode = "Admin", ClaimCode = "ChangePriceIS" },
                new TrRoleClaim { RoleClaimId = 59, RoleCode = "Admin", ClaimCode = "ChangePriceCI" },
                new TrRoleClaim { RoleClaimId = 60, RoleCode = "Admin", ClaimCode = "ChangePriceCO" },
                new TrRoleClaim { RoleClaimId = 61, RoleCode = "Admin", ClaimCode = "Count" },
                new TrRoleClaim { RoleClaimId = 62, RoleCode = "Admin", ClaimCode = "MakePayment" },
                new TrRoleClaim { RoleClaimId = 63, RoleCode = "Admin", ClaimCode = "ReceivePayment" },
                new TrRoleClaim { RoleClaimId = 64, RoleCode = "Admin", ClaimCode = "DeletePayment" },
                new TrRoleClaim { RoleClaimId = 65, RoleCode = "Admin", ClaimCode = "ChangeExchangeRate" },
                new TrRoleClaim { RoleClaimId = 66, RoleCode = "Admin", ClaimCode = "CurrencyList" },
                new TrRoleClaim { RoleClaimId = 67, RoleCode = "Admin", ClaimCode = "PaymentMethodList" },
                new TrRoleClaim { RoleClaimId = 68, RoleCode = "Admin", ClaimCode = "PaymentPlanList" },
                new TrRoleClaim { RoleClaimId = 69, RoleCode = "Admin", ClaimCode = "MessageLog" },
                new TrRoleClaim { RoleClaimId = 204, RoleCode = "Admin", ClaimCode = "InvoiceLineFeatureType" },
                new TrRoleClaim { RoleClaimId = 205, RoleCode = "Admin", ClaimCode = "ChangeStore" },
                new TrRoleClaim { RoleClaimId = 206, RoleCode = "Admin", ClaimCode = "DocumentLockTakeover" },
                new TrRoleClaim { RoleClaimId = 207, RoleCode = "Admin", ClaimCode = "ChangeProductCode" },
                new TrRoleClaim { RoleClaimId = 208, RoleCode = "Admin", ClaimCode = "ChangeCurrAccCode" },
                new TrRoleClaim { RoleClaimId = 209, RoleCode = "Admin", ClaimCode = "NotificationCenter" },
                new TrRoleClaim { RoleClaimId = 210, RoleCode = "Admin", ClaimCode = "NotificationRules" },
                new TrRoleClaim { RoleClaimId = 211, RoleCode = "Admin", ClaimCode = "NotificationTemplates" },
                new TrRoleClaim { RoleClaimId = 212, RoleCode = "Admin", ClaimCode = "BonusEarn" },
                new TrRoleClaim { RoleClaimId = 213, RoleCode = "Admin", ClaimCode = "BonusPayment" },
                new TrRoleClaim { RoleClaimId = 214, RoleCode = "Admin", ClaimCode = "LoyaltyPrograms" },
                new TrRoleClaim { RoleClaimId = 215, RoleCode = "Admin", ClaimCode = "UnlockGracePeriodInvoice" },
                new TrRoleClaim { RoleClaimId = 216, RoleCode = "Admin", ClaimCode = "UnlockGracePeriodPayment" },
                new TrRoleClaim { RoleClaimId = 217, RoleCode = "Admin", ClaimCode = "BackupSettings" },
                new TrRoleClaim { RoleClaimId = 218, RoleCode = "Admin", ClaimCode = "ChangeCurrAccPassword" },
                new TrRoleClaim { RoleClaimId = 219, RoleCode = "Admin", ClaimCode = "DailyExpense" },
                new TrRoleClaim { RoleClaimId = 220, RoleCode = "Admin", ClaimCode = "Users" },
                new TrRoleClaim { RoleClaimId = 221, RoleCode = "Admin", ClaimCode = "GoogleContactWizard" },
                new TrRoleClaim { RoleClaimId = 222, RoleCode = "Admin", ClaimCode = "ProductFeatureAi" },
                new TrRoleClaim { RoleClaimId = 223, RoleCode = "Admin", ClaimCode = "InvoiceAiOcr" },
                new TrRoleClaim { RoleClaimId = 224, RoleCode = "Admin", ClaimCode = "SalesBonusPlans" },
                new TrRoleClaim { RoleClaimId = 225, RoleCode = "Admin", ClaimCode = "SalesBonusAssignments" },
                new TrRoleClaim { RoleClaimId = 226, RoleCode = "Admin", ClaimCode = "SalesBonusTxns" },
                new TrRoleClaim { RoleClaimId = 227, RoleCode = "Admin", ClaimCode = "SalesBonusCalculate" },
                // Role: Cashier
                new TrRoleClaim { RoleClaimId = 228, RoleCode = "Cashier", ClaimCode = "RetailSaleInvoice" },
                new TrRoleClaim { RoleClaimId = 229, RoleCode = "Cashier", ClaimCode = "RetailSaleOrder" },
                new TrRoleClaim { RoleClaimId = 230, RoleCode = "Cashier", ClaimCode = "RetailSaleReturn" },
                new TrRoleClaim { RoleClaimId = 231, RoleCode = "Cashier", ClaimCode = "PosDiscount" },
                new TrRoleClaim { RoleClaimId = 232, RoleCode = "Cashier", ClaimCode = "PosNewInvoice" },
                new TrRoleClaim { RoleClaimId = 233, RoleCode = "Cashier", ClaimCode = "AllowUnderPayment" },
                new TrRoleClaim { RoleClaimId = 234, RoleCode = "Cashier", ClaimCode = "Products" },
                new TrRoleClaim { RoleClaimId = 235, RoleCode = "Cashier", ClaimCode = "PriceList" },
                new TrRoleClaim { RoleClaimId = 236, RoleCode = "Cashier", ClaimCode = "BarcodeOperations" },
                new TrRoleClaim { RoleClaimId = 237, RoleCode = "Cashier", ClaimCode = "CurrAccs" },
                new TrRoleClaim { RoleClaimId = 238, RoleCode = "Cashier", ClaimCode = "LoyaltyCards" },
                new TrRoleClaim { RoleClaimId = 239, RoleCode = "Cashier", ClaimCode = "BonusEarn" },
                new TrRoleClaim { RoleClaimId = 240, RoleCode = "Cashier", ClaimCode = "BonusPayment" },
                new TrRoleClaim { RoleClaimId = 241, RoleCode = "Cashier", ClaimCode = "CashRegs" },
                new TrRoleClaim { RoleClaimId = 242, RoleCode = "Cashier", ClaimCode = "ReceivePayment" },
                new TrRoleClaim { RoleClaimId = 243, RoleCode = "Cashier", ClaimCode = "PaymentDetail" },
                new TrRoleClaim { RoleClaimId = 244, RoleCode = "Cashier", ClaimCode = "DailyExpense" },

                // Role: Warehouseman
                new TrRoleClaim { RoleClaimId = 245, RoleCode = "Warehouseman", ClaimCode = "Count" },
                new TrRoleClaim { RoleClaimId = 246, RoleCode = "Warehouseman", ClaimCode = "CountIn" },
                new TrRoleClaim { RoleClaimId = 247, RoleCode = "Warehouseman", ClaimCode = "CountOut" },
                new TrRoleClaim { RoleClaimId = 248, RoleCode = "Warehouseman", ClaimCode = "InventoryTransfer" },
                new TrRoleClaim { RoleClaimId = 249, RoleCode = "Warehouseman", ClaimCode = "TransferApproval" },
                new TrRoleClaim { RoleClaimId = 250, RoleCode = "Warehouseman", ClaimCode = "Waybill" },
                new TrRoleClaim { RoleClaimId = 251, RoleCode = "Warehouseman", ClaimCode = "WaybillIn" },
                new TrRoleClaim { RoleClaimId = 252, RoleCode = "Warehouseman", ClaimCode = "WaybillOut" },
                new TrRoleClaim { RoleClaimId = 253, RoleCode = "Warehouseman", ClaimCode = "RetailPurchaseInvoice" },
                new TrRoleClaim { RoleClaimId = 254, RoleCode = "Warehouseman", ClaimCode = "WholePurchaseInvoice" },
                new TrRoleClaim { RoleClaimId = 255, RoleCode = "Warehouseman", ClaimCode = "RetailPurchaseOrder" },
                new TrRoleClaim { RoleClaimId = 256, RoleCode = "Warehouseman", ClaimCode = "WholePurchaseOrder" },
                new TrRoleClaim { RoleClaimId = 257, RoleCode = "Warehouseman", ClaimCode = "RetailPurchaseReturn" },
                new TrRoleClaim { RoleClaimId = 258, RoleCode = "Warehouseman", ClaimCode = "WholePurchaseReturn" },
                new TrRoleClaim { RoleClaimId = 259, RoleCode = "Warehouseman", ClaimCode = "Products" },
                new TrRoleClaim { RoleClaimId = 260, RoleCode = "Warehouseman", ClaimCode = "BarcodeOperations" },
                new TrRoleClaim { RoleClaimId = 261, RoleCode = "Warehouseman", ClaimCode = "WarehouseList" },
                new TrRoleClaim { RoleClaimId = 262, RoleCode = "Warehouseman", ClaimCode = "InvoiceLineFeatureType" },
                new TrRoleClaim { RoleClaimId = 263, RoleCode = "Warehouseman", ClaimCode = "ProductFeatureType" },
                new TrRoleClaim { RoleClaimId = 264, RoleCode = "Warehouseman", ClaimCode = "DeleteInvoiceIT" },
                new TrRoleClaim { RoleClaimId = 265, RoleCode = "Warehouseman", ClaimCode = "DeleteLineIT" },
                new TrRoleClaim { RoleClaimId = 266, RoleCode = "Warehouseman", ClaimCode = "DeleteInvoiceCN" },
                new TrRoleClaim { RoleClaimId = 267, RoleCode = "Warehouseman", ClaimCode = "DeleteLineCN" },
                new TrRoleClaim { RoleClaimId = 268, RoleCode = "Warehouseman", ClaimCode = "DeleteInvoiceCI" },
                new TrRoleClaim { RoleClaimId = 269, RoleCode = "Warehouseman", ClaimCode = "DeleteLineCI" },
                new TrRoleClaim { RoleClaimId = 270, RoleCode = "Warehouseman", ClaimCode = "DeleteInvoiceCO" },
                new TrRoleClaim { RoleClaimId = 271, RoleCode = "Warehouseman", ClaimCode = "DeleteLineCO" },

                // Role: Creditor
                new TrRoleClaim { RoleClaimId = 272, RoleCode = "Creditor", ClaimCode = "InstallmentSaleInvoice" },
                new TrRoleClaim { RoleClaimId = 273, RoleCode = "Creditor", ClaimCode = "InstallmentSaleOrder" },
                new TrRoleClaim { RoleClaimId = 274, RoleCode = "Creditor", ClaimCode = "InstallmentSaleReturn" },
                new TrRoleClaim { RoleClaimId = 275, RoleCode = "Creditor", ClaimCode = "InstallmentSales" },
                new TrRoleClaim { RoleClaimId = 276, RoleCode = "Creditor", ClaimCode = "CreditList" },
                new TrRoleClaim { RoleClaimId = 277, RoleCode = "Creditor", ClaimCode = "PaymentPlanList" },
                new TrRoleClaim { RoleClaimId = 278, RoleCode = "Creditor", ClaimCode = "PaymentMethodList" },
                new TrRoleClaim { RoleClaimId = 279, RoleCode = "Creditor", ClaimCode = "CurrAccCreditLimit" },
                new TrRoleClaim { RoleClaimId = 280, RoleCode = "Creditor", ClaimCode = "InstallmentCommissionChange" },
                new TrRoleClaim { RoleClaimId = 281, RoleCode = "Creditor", ClaimCode = "CurrAccs" },
                new TrRoleClaim { RoleClaimId = 282, RoleCode = "Creditor", ClaimCode = "ReceivePayment" },
                new TrRoleClaim { RoleClaimId = 283, RoleCode = "Creditor", ClaimCode = "PaymentDetail" },
                new TrRoleClaim { RoleClaimId = 284, RoleCode = "Creditor", ClaimCode = "CrmActivityList" },
                new TrRoleClaim { RoleClaimId = 285, RoleCode = "Creditor", ClaimCode = "Products" },
                new TrRoleClaim { RoleClaimId = 286, RoleCode = "Creditor", ClaimCode = "PriceList" },
                new TrRoleClaim { RoleClaimId = 287, RoleCode = "Creditor", ClaimCode = "LoyaltyCards" },
                new TrRoleClaim { RoleClaimId = 288, RoleCode = "Creditor", ClaimCode = "BonusEarn" },

                // Role: PurchaseManager
                new TrRoleClaim { RoleClaimId = 289, RoleCode = "PurchaseManager", ClaimCode = "RetailPurchaseInvoice" },
                new TrRoleClaim { RoleClaimId = 290, RoleCode = "PurchaseManager", ClaimCode = "RetailPurchaseOrder" },
                new TrRoleClaim { RoleClaimId = 291, RoleCode = "PurchaseManager", ClaimCode = "RetailPurchaseReturn" },
                new TrRoleClaim { RoleClaimId = 292, RoleCode = "PurchaseManager", ClaimCode = "RetailPurchaseReturnCustom" },
                new TrRoleClaim { RoleClaimId = 293, RoleCode = "PurchaseManager", ClaimCode = "WholePurchaseInvoice" },
                new TrRoleClaim { RoleClaimId = 294, RoleCode = "PurchaseManager", ClaimCode = "WholePurchaseOrder" },
                new TrRoleClaim { RoleClaimId = 295, RoleCode = "PurchaseManager", ClaimCode = "WholePurchaseReturn" },
                new TrRoleClaim { RoleClaimId = 296, RoleCode = "PurchaseManager", ClaimCode = "WholePurchaseReturnCustom" },
                new TrRoleClaim { RoleClaimId = 297, RoleCode = "PurchaseManager", ClaimCode = "ChangePriceRP" },
                new TrRoleClaim { RoleClaimId = 298, RoleCode = "PurchaseManager", ClaimCode = "ChangePriceWP" },
                new TrRoleClaim { RoleClaimId = 299, RoleCode = "PurchaseManager", ClaimCode = "DeleteInvoiceRP" },
                new TrRoleClaim { RoleClaimId = 300, RoleCode = "PurchaseManager", ClaimCode = "DeleteInvoiceWP" },
                new TrRoleClaim { RoleClaimId = 301, RoleCode = "PurchaseManager", ClaimCode = "DeleteInvoiceRPO" },
                new TrRoleClaim { RoleClaimId = 302, RoleCode = "PurchaseManager", ClaimCode = "DeleteInvoiceWPO" },
                new TrRoleClaim { RoleClaimId = 303, RoleCode = "PurchaseManager", ClaimCode = "DeleteLineRP" },
                new TrRoleClaim { RoleClaimId = 304, RoleCode = "PurchaseManager", ClaimCode = "DeleteLineWP" },
                new TrRoleClaim { RoleClaimId = 305, RoleCode = "PurchaseManager", ClaimCode = "DeleteLineRPO" },
                new TrRoleClaim { RoleClaimId = 306, RoleCode = "PurchaseManager", ClaimCode = "DeleteLineWPO" },
                new TrRoleClaim { RoleClaimId = 307, RoleCode = "PurchaseManager", ClaimCode = "Products" },
                new TrRoleClaim { RoleClaimId = 308, RoleCode = "PurchaseManager", ClaimCode = "PriceList" },
                new TrRoleClaim { RoleClaimId = 309, RoleCode = "PurchaseManager", ClaimCode = "Column_ProductCost" },
                new TrRoleClaim { RoleClaimId = 310, RoleCode = "PurchaseManager", ClaimCode = "BarcodeOperations" },
                new TrRoleClaim { RoleClaimId = 311, RoleCode = "PurchaseManager", ClaimCode = "ProductFeatureType" },
                new TrRoleClaim { RoleClaimId = 312, RoleCode = "PurchaseManager", ClaimCode = "CurrAccs" },
                new TrRoleClaim { RoleClaimId = 313, RoleCode = "PurchaseManager", ClaimCode = "WarehouseList" },
                new TrRoleClaim { RoleClaimId = 314, RoleCode = "PurchaseManager", ClaimCode = "Waybill" },
                new TrRoleClaim { RoleClaimId = 315, RoleCode = "PurchaseManager", ClaimCode = "WaybillIn" },
                new TrRoleClaim { RoleClaimId = 316, RoleCode = "PurchaseManager", ClaimCode = "ButunHesabatlar" },
                new TrRoleClaim { RoleClaimId = 317, RoleCode = "PurchaseManager", ClaimCode = "NotificationCenter" },

                // Role: StoreManager
                new TrRoleClaim { RoleClaimId = 318, RoleCode = "StoreManager", ClaimCode = "RetailSaleInvoice" },
                new TrRoleClaim { RoleClaimId = 319, RoleCode = "StoreManager", ClaimCode = "RetailSaleOrder" },
                new TrRoleClaim { RoleClaimId = 320, RoleCode = "StoreManager", ClaimCode = "RetailSaleReturn" },
                new TrRoleClaim { RoleClaimId = 321, RoleCode = "StoreManager", ClaimCode = "RetailSaleReturnCustom" },
                new TrRoleClaim { RoleClaimId = 322, RoleCode = "StoreManager", ClaimCode = "PosDiscount" },
                new TrRoleClaim { RoleClaimId = 323, RoleCode = "StoreManager", ClaimCode = "PosNewInvoice" },
                new TrRoleClaim { RoleClaimId = 324, RoleCode = "StoreManager", ClaimCode = "AllowUnderPayment" },
                new TrRoleClaim { RoleClaimId = 325, RoleCode = "StoreManager", ClaimCode = "ChangePriceRS" },
                new TrRoleClaim { RoleClaimId = 326, RoleCode = "StoreManager", ClaimCode = "DeleteInvoiceRS" },
                new TrRoleClaim { RoleClaimId = 327, RoleCode = "StoreManager", ClaimCode = "DeleteLineRS" },
                new TrRoleClaim { RoleClaimId = 328, RoleCode = "StoreManager", ClaimCode = "InstallmentSaleInvoice" },
                new TrRoleClaim { RoleClaimId = 329, RoleCode = "StoreManager", ClaimCode = "InstallmentSaleOrder" },
                new TrRoleClaim { RoleClaimId = 330, RoleCode = "StoreManager", ClaimCode = "InstallmentSaleReturn" },
                new TrRoleClaim { RoleClaimId = 331, RoleCode = "StoreManager", ClaimCode = "InstallmentSaleReturnCustom" },
                new TrRoleClaim { RoleClaimId = 332, RoleCode = "StoreManager", ClaimCode = "InstallmentSales" },
                new TrRoleClaim { RoleClaimId = 333, RoleCode = "StoreManager", ClaimCode = "InstallmentCommissionChange" },
                new TrRoleClaim { RoleClaimId = 334, RoleCode = "StoreManager", ClaimCode = "ChangePriceIS" },
                new TrRoleClaim { RoleClaimId = 335, RoleCode = "StoreManager", ClaimCode = "DeleteInvoiceIS" },
                new TrRoleClaim { RoleClaimId = 336, RoleCode = "StoreManager", ClaimCode = "DeleteLineIS" },
                new TrRoleClaim { RoleClaimId = 337, RoleCode = "StoreManager", ClaimCode = "RetailPurchaseInvoice" },
                new TrRoleClaim { RoleClaimId = 338, RoleCode = "StoreManager", ClaimCode = "RetailPurchaseOrder" },
                new TrRoleClaim { RoleClaimId = 339, RoleCode = "StoreManager", ClaimCode = "RetailPurchaseReturn" },
                new TrRoleClaim { RoleClaimId = 340, RoleCode = "StoreManager", ClaimCode = "ChangePriceRP" },
                new TrRoleClaim { RoleClaimId = 341, RoleCode = "StoreManager", ClaimCode = "DeleteInvoiceRP" },
                new TrRoleClaim { RoleClaimId = 342, RoleCode = "StoreManager", ClaimCode = "DeleteLineRP" },
                new TrRoleClaim { RoleClaimId = 343, RoleCode = "StoreManager", ClaimCode = "Count" },
                new TrRoleClaim { RoleClaimId = 344, RoleCode = "StoreManager", ClaimCode = "CountIn" },
                new TrRoleClaim { RoleClaimId = 345, RoleCode = "StoreManager", ClaimCode = "CountOut" },
                new TrRoleClaim { RoleClaimId = 346, RoleCode = "StoreManager", ClaimCode = "ChangePriceCN" },
                new TrRoleClaim { RoleClaimId = 347, RoleCode = "StoreManager", ClaimCode = "ChangePriceCI" },
                new TrRoleClaim { RoleClaimId = 348, RoleCode = "StoreManager", ClaimCode = "ChangePriceCO" },
                new TrRoleClaim { RoleClaimId = 349, RoleCode = "StoreManager", ClaimCode = "DeleteInvoiceCN" },
                new TrRoleClaim { RoleClaimId = 350, RoleCode = "StoreManager", ClaimCode = "DeleteInvoiceCI" },
                new TrRoleClaim { RoleClaimId = 351, RoleCode = "StoreManager", ClaimCode = "DeleteInvoiceCO" },
                new TrRoleClaim { RoleClaimId = 352, RoleCode = "StoreManager", ClaimCode = "DeleteLineCN" },
                new TrRoleClaim { RoleClaimId = 353, RoleCode = "StoreManager", ClaimCode = "DeleteLineCI" },
                new TrRoleClaim { RoleClaimId = 354, RoleCode = "StoreManager", ClaimCode = "DeleteLineCO" },
                new TrRoleClaim { RoleClaimId = 355, RoleCode = "StoreManager", ClaimCode = "InventoryTransfer" },
                new TrRoleClaim { RoleClaimId = 356, RoleCode = "StoreManager", ClaimCode = "InventoryTransferReturnCustom" },
                new TrRoleClaim { RoleClaimId = 357, RoleCode = "StoreManager", ClaimCode = "TransferApproval" },
                new TrRoleClaim { RoleClaimId = 358, RoleCode = "StoreManager", ClaimCode = "Waybill" },
                new TrRoleClaim { RoleClaimId = 359, RoleCode = "StoreManager", ClaimCode = "WaybillIn" },
                new TrRoleClaim { RoleClaimId = 360, RoleCode = "StoreManager", ClaimCode = "WaybillOut" },
                new TrRoleClaim { RoleClaimId = 361, RoleCode = "StoreManager", ClaimCode = "DeleteInvoiceIT" },
                new TrRoleClaim { RoleClaimId = 362, RoleCode = "StoreManager", ClaimCode = "DeleteLineIT" },
                new TrRoleClaim { RoleClaimId = 363, RoleCode = "StoreManager", ClaimCode = "CashRegs" },
                new TrRoleClaim { RoleClaimId = 364, RoleCode = "StoreManager", ClaimCode = "CashTransfer" },
                new TrRoleClaim { RoleClaimId = 365, RoleCode = "StoreManager", ClaimCode = "MakePayment" },
                new TrRoleClaim { RoleClaimId = 366, RoleCode = "StoreManager", ClaimCode = "ReceivePayment" },
                new TrRoleClaim { RoleClaimId = 367, RoleCode = "StoreManager", ClaimCode = "DeletePayment" },
                new TrRoleClaim { RoleClaimId = 368, RoleCode = "StoreManager", ClaimCode = "PaymentDetail" },
                new TrRoleClaim { RoleClaimId = 369, RoleCode = "StoreManager", ClaimCode = "Expense" },
                new TrRoleClaim { RoleClaimId = 370, RoleCode = "StoreManager", ClaimCode = "DailyExpense" },
                new TrRoleClaim { RoleClaimId = 371, RoleCode = "StoreManager", ClaimCode = "ExpenseOfInvoice" },
                new TrRoleClaim { RoleClaimId = 372, RoleCode = "StoreManager", ClaimCode = "DeleteInvoiceEX" },
                new TrRoleClaim { RoleClaimId = 373, RoleCode = "StoreManager", ClaimCode = "DeleteLineEX" },
                new TrRoleClaim { RoleClaimId = 374, RoleCode = "StoreManager", ClaimCode = "ChangePriceEX" },
                new TrRoleClaim { RoleClaimId = 375, RoleCode = "StoreManager", ClaimCode = "Products" },
                new TrRoleClaim { RoleClaimId = 376, RoleCode = "StoreManager", ClaimCode = "PriceList" },
                new TrRoleClaim { RoleClaimId = 377, RoleCode = "StoreManager", ClaimCode = "ProductDiscountList" },
                new TrRoleClaim { RoleClaimId = 378, RoleCode = "StoreManager", ClaimCode = "CampaignList" },
                new TrRoleClaim { RoleClaimId = 379, RoleCode = "StoreManager", ClaimCode = "BarcodeOperations" },
                new TrRoleClaim { RoleClaimId = 380, RoleCode = "StoreManager", ClaimCode = "ProductFeatureType" },
                new TrRoleClaim { RoleClaimId = 381, RoleCode = "StoreManager", ClaimCode = "CurrAccs" },
                new TrRoleClaim { RoleClaimId = 382, RoleCode = "StoreManager", ClaimCode = "CurrAccCreditLimit" },
                new TrRoleClaim { RoleClaimId = 383, RoleCode = "StoreManager", ClaimCode = "CreditList" },
                new TrRoleClaim { RoleClaimId = 384, RoleCode = "StoreManager", ClaimCode = "LoyaltyCards" },
                new TrRoleClaim { RoleClaimId = 385, RoleCode = "StoreManager", ClaimCode = "LoyaltyPrograms" },
                new TrRoleClaim { RoleClaimId = 386, RoleCode = "StoreManager", ClaimCode = "BonusEarn" },
                new TrRoleClaim { RoleClaimId = 387, RoleCode = "StoreManager", ClaimCode = "BonusPayment" },
                new TrRoleClaim { RoleClaimId = 388, RoleCode = "StoreManager", ClaimCode = "CrmActivityList" },
                new TrRoleClaim { RoleClaimId = 389, RoleCode = "StoreManager", ClaimCode = "StoreList" },
                new TrRoleClaim { RoleClaimId = 390, RoleCode = "StoreManager", ClaimCode = "WarehouseList" },
                new TrRoleClaim { RoleClaimId = 391, RoleCode = "StoreManager", ClaimCode = "TerminalList" },
                new TrRoleClaim { RoleClaimId = 392, RoleCode = "StoreManager", ClaimCode = "ChangeStore" },
                new TrRoleClaim { RoleClaimId = 393, RoleCode = "StoreManager", ClaimCode = "DocumentLockTakeover" },
                new TrRoleClaim { RoleClaimId = 394, RoleCode = "StoreManager", ClaimCode = "UnlockGracePeriodInvoice" },
                new TrRoleClaim { RoleClaimId = 395, RoleCode = "StoreManager", ClaimCode = "UnlockGracePeriodPayment" },
                new TrRoleClaim { RoleClaimId = 396, RoleCode = "StoreManager", ClaimCode = "EditLockedInvoice" },
                new TrRoleClaim { RoleClaimId = 397, RoleCode = "StoreManager", ClaimCode = "EditLockedPayment" },
                new TrRoleClaim { RoleClaimId = 398, RoleCode = "StoreManager", ClaimCode = "Attendances" },
                new TrRoleClaim { RoleClaimId = 399, RoleCode = "StoreManager", ClaimCode = "Leaves" },
                new TrRoleClaim { RoleClaimId = 400, RoleCode = "StoreManager", ClaimCode = "Shifts" },
                new TrRoleClaim { RoleClaimId = 401, RoleCode = "StoreManager", ClaimCode = "EmployeeShifts" },
                new TrRoleClaim { RoleClaimId = 402, RoleCode = "StoreManager", ClaimCode = "SalesBonusPlans" },
                new TrRoleClaim { RoleClaimId = 403, RoleCode = "StoreManager", ClaimCode = "SalesBonusAssignments" },
                new TrRoleClaim { RoleClaimId = 404, RoleCode = "StoreManager", ClaimCode = "SalesBonusTxns" },
                new TrRoleClaim { RoleClaimId = 405, RoleCode = "StoreManager", ClaimCode = "SalesBonusCalculate" },
                new TrRoleClaim { RoleClaimId = 406, RoleCode = "StoreManager", ClaimCode = "ButunHesabatlar" },
                new TrRoleClaim { RoleClaimId = 407, RoleCode = "StoreManager", ClaimCode = "NotificationCenter" },

                // Role: Manager
                new TrRoleClaim { RoleClaimId = 408, RoleCode = "Manager", ClaimCode = "RetailSaleInvoice" },
                new TrRoleClaim { RoleClaimId = 409, RoleCode = "Manager", ClaimCode = "RetailSaleOrder" },
                new TrRoleClaim { RoleClaimId = 410, RoleCode = "Manager", ClaimCode = "RetailSaleReturn" },
                new TrRoleClaim { RoleClaimId = 411, RoleCode = "Manager", ClaimCode = "RetailSaleReturnCustom" },
                new TrRoleClaim { RoleClaimId = 412, RoleCode = "Manager", ClaimCode = "PosDiscount" },
                new TrRoleClaim { RoleClaimId = 413, RoleCode = "Manager", ClaimCode = "PosNewInvoice" },
                new TrRoleClaim { RoleClaimId = 414, RoleCode = "Manager", ClaimCode = "AllowUnderPayment" },
                new TrRoleClaim { RoleClaimId = 415, RoleCode = "Manager", ClaimCode = "ChangePriceRS" },
                new TrRoleClaim { RoleClaimId = 416, RoleCode = "Manager", ClaimCode = "DeleteInvoiceRS" },
                new TrRoleClaim { RoleClaimId = 417, RoleCode = "Manager", ClaimCode = "DeleteLineRS" },
                new TrRoleClaim { RoleClaimId = 418, RoleCode = "Manager", ClaimCode = "InstallmentSaleInvoice" },
                new TrRoleClaim { RoleClaimId = 419, RoleCode = "Manager", ClaimCode = "InstallmentSaleOrder" },
                new TrRoleClaim { RoleClaimId = 420, RoleCode = "Manager", ClaimCode = "InstallmentSaleReturn" },
                new TrRoleClaim { RoleClaimId = 421, RoleCode = "Manager", ClaimCode = "InstallmentSaleReturnCustom" },
                new TrRoleClaim { RoleClaimId = 422, RoleCode = "Manager", ClaimCode = "InstallmentSales" },
                new TrRoleClaim { RoleClaimId = 423, RoleCode = "Manager", ClaimCode = "InstallmentCommissionChange" },
                new TrRoleClaim { RoleClaimId = 424, RoleCode = "Manager", ClaimCode = "ChangePriceIS" },
                new TrRoleClaim { RoleClaimId = 425, RoleCode = "Manager", ClaimCode = "DeleteInvoiceIS" },
                new TrRoleClaim { RoleClaimId = 426, RoleCode = "Manager", ClaimCode = "DeleteLineIS" },
                new TrRoleClaim { RoleClaimId = 427, RoleCode = "Manager", ClaimCode = "RetailPurchaseInvoice" },
                new TrRoleClaim { RoleClaimId = 428, RoleCode = "Manager", ClaimCode = "RetailPurchaseOrder" },
                new TrRoleClaim { RoleClaimId = 429, RoleCode = "Manager", ClaimCode = "RetailPurchaseReturn" },
                new TrRoleClaim { RoleClaimId = 430, RoleCode = "Manager", ClaimCode = "ChangePriceRP" },
                new TrRoleClaim { RoleClaimId = 431, RoleCode = "Manager", ClaimCode = "DeleteInvoiceRP" },
                new TrRoleClaim { RoleClaimId = 432, RoleCode = "Manager", ClaimCode = "DeleteLineRP" },
                new TrRoleClaim { RoleClaimId = 433, RoleCode = "Manager", ClaimCode = "Count" },
                new TrRoleClaim { RoleClaimId = 434, RoleCode = "Manager", ClaimCode = "CountIn" },
                new TrRoleClaim { RoleClaimId = 435, RoleCode = "Manager", ClaimCode = "CountOut" },
                new TrRoleClaim { RoleClaimId = 436, RoleCode = "Manager", ClaimCode = "ChangePriceCN" },
                new TrRoleClaim { RoleClaimId = 437, RoleCode = "Manager", ClaimCode = "ChangePriceCI" },
                new TrRoleClaim { RoleClaimId = 438, RoleCode = "Manager", ClaimCode = "ChangePriceCO" },
                new TrRoleClaim { RoleClaimId = 439, RoleCode = "Manager", ClaimCode = "DeleteInvoiceCN" },
                new TrRoleClaim { RoleClaimId = 440, RoleCode = "Manager", ClaimCode = "DeleteInvoiceCI" },
                new TrRoleClaim { RoleClaimId = 441, RoleCode = "Manager", ClaimCode = "DeleteInvoiceCO" },
                new TrRoleClaim { RoleClaimId = 442, RoleCode = "Manager", ClaimCode = "DeleteLineCN" },
                new TrRoleClaim { RoleClaimId = 443, RoleCode = "Manager", ClaimCode = "DeleteLineCI" },
                new TrRoleClaim { RoleClaimId = 444, RoleCode = "Manager", ClaimCode = "DeleteLineCO" },
                new TrRoleClaim { RoleClaimId = 445, RoleCode = "Manager", ClaimCode = "InventoryTransfer" },
                new TrRoleClaim { RoleClaimId = 446, RoleCode = "Manager", ClaimCode = "InventoryTransferReturnCustom" },
                new TrRoleClaim { RoleClaimId = 447, RoleCode = "Manager", ClaimCode = "TransferApproval" },
                new TrRoleClaim { RoleClaimId = 448, RoleCode = "Manager", ClaimCode = "Waybill" },
                new TrRoleClaim { RoleClaimId = 449, RoleCode = "Manager", ClaimCode = "WaybillIn" },
                new TrRoleClaim { RoleClaimId = 450, RoleCode = "Manager", ClaimCode = "WaybillOut" },
                new TrRoleClaim { RoleClaimId = 451, RoleCode = "Manager", ClaimCode = "DeleteInvoiceIT" },
                new TrRoleClaim { RoleClaimId = 452, RoleCode = "Manager", ClaimCode = "DeleteLineIT" },
                new TrRoleClaim { RoleClaimId = 453, RoleCode = "Manager", ClaimCode = "CashRegs" },
                new TrRoleClaim { RoleClaimId = 454, RoleCode = "Manager", ClaimCode = "CashTransfer" },
                new TrRoleClaim { RoleClaimId = 455, RoleCode = "Manager", ClaimCode = "MakePayment" },
                new TrRoleClaim { RoleClaimId = 456, RoleCode = "Manager", ClaimCode = "ReceivePayment" },
                new TrRoleClaim { RoleClaimId = 457, RoleCode = "Manager", ClaimCode = "DeletePayment" },
                new TrRoleClaim { RoleClaimId = 458, RoleCode = "Manager", ClaimCode = "PaymentDetail" },
                new TrRoleClaim { RoleClaimId = 459, RoleCode = "Manager", ClaimCode = "Expense" },
                new TrRoleClaim { RoleClaimId = 460, RoleCode = "Manager", ClaimCode = "DailyExpense" },
                new TrRoleClaim { RoleClaimId = 461, RoleCode = "Manager", ClaimCode = "ExpenseOfInvoice" },
                new TrRoleClaim { RoleClaimId = 462, RoleCode = "Manager", ClaimCode = "DeleteInvoiceEX" },
                new TrRoleClaim { RoleClaimId = 463, RoleCode = "Manager", ClaimCode = "DeleteLineEX" },
                new TrRoleClaim { RoleClaimId = 464, RoleCode = "Manager", ClaimCode = "ChangePriceEX" },
                new TrRoleClaim { RoleClaimId = 465, RoleCode = "Manager", ClaimCode = "Products" },
                new TrRoleClaim { RoleClaimId = 466, RoleCode = "Manager", ClaimCode = "PriceList" },
                new TrRoleClaim { RoleClaimId = 467, RoleCode = "Manager", ClaimCode = "ProductDiscountList" },
                new TrRoleClaim { RoleClaimId = 468, RoleCode = "Manager", ClaimCode = "CampaignList" },
                new TrRoleClaim { RoleClaimId = 469, RoleCode = "Manager", ClaimCode = "BarcodeOperations" },
                new TrRoleClaim { RoleClaimId = 470, RoleCode = "Manager", ClaimCode = "ProductFeatureType" },
                new TrRoleClaim { RoleClaimId = 471, RoleCode = "Manager", ClaimCode = "CurrAccs" },
                new TrRoleClaim { RoleClaimId = 472, RoleCode = "Manager", ClaimCode = "CurrAccCreditLimit" },
                new TrRoleClaim { RoleClaimId = 473, RoleCode = "Manager", ClaimCode = "CreditList" },
                new TrRoleClaim { RoleClaimId = 474, RoleCode = "Manager", ClaimCode = "LoyaltyCards" },
                new TrRoleClaim { RoleClaimId = 475, RoleCode = "Manager", ClaimCode = "LoyaltyPrograms" },
                new TrRoleClaim { RoleClaimId = 476, RoleCode = "Manager", ClaimCode = "BonusEarn" },
                new TrRoleClaim { RoleClaimId = 477, RoleCode = "Manager", ClaimCode = "BonusPayment" },
                new TrRoleClaim { RoleClaimId = 478, RoleCode = "Manager", ClaimCode = "CrmActivityList" },
                new TrRoleClaim { RoleClaimId = 479, RoleCode = "Manager", ClaimCode = "StoreList" },
                new TrRoleClaim { RoleClaimId = 480, RoleCode = "Manager", ClaimCode = "WarehouseList" },
                new TrRoleClaim { RoleClaimId = 481, RoleCode = "Manager", ClaimCode = "TerminalList" },
                new TrRoleClaim { RoleClaimId = 482, RoleCode = "Manager", ClaimCode = "ChangeStore" },
                new TrRoleClaim { RoleClaimId = 483, RoleCode = "Manager", ClaimCode = "DocumentLockTakeover" },
                new TrRoleClaim { RoleClaimId = 484, RoleCode = "Manager", ClaimCode = "UnlockGracePeriodInvoice" },
                new TrRoleClaim { RoleClaimId = 485, RoleCode = "Manager", ClaimCode = "UnlockGracePeriodPayment" },
                new TrRoleClaim { RoleClaimId = 486, RoleCode = "Manager", ClaimCode = "EditLockedInvoice" },
                new TrRoleClaim { RoleClaimId = 487, RoleCode = "Manager", ClaimCode = "EditLockedPayment" },
                new TrRoleClaim { RoleClaimId = 488, RoleCode = "Manager", ClaimCode = "Attendances" },
                new TrRoleClaim { RoleClaimId = 489, RoleCode = "Manager", ClaimCode = "Leaves" },
                new TrRoleClaim { RoleClaimId = 490, RoleCode = "Manager", ClaimCode = "Shifts" },
                new TrRoleClaim { RoleClaimId = 491, RoleCode = "Manager", ClaimCode = "EmployeeShifts" },
                new TrRoleClaim { RoleClaimId = 492, RoleCode = "Manager", ClaimCode = "SalesBonusPlans" },
                new TrRoleClaim { RoleClaimId = 493, RoleCode = "Manager", ClaimCode = "SalesBonusAssignments" },
                new TrRoleClaim { RoleClaimId = 494, RoleCode = "Manager", ClaimCode = "SalesBonusTxns" },
                new TrRoleClaim { RoleClaimId = 495, RoleCode = "Manager", ClaimCode = "SalesBonusCalculate" },
                new TrRoleClaim { RoleClaimId = 496, RoleCode = "Manager", ClaimCode = "ButunHesabatlar" },
                new TrRoleClaim { RoleClaimId = 497, RoleCode = "Manager", ClaimCode = "NotificationCenter" },
                new TrRoleClaim { RoleClaimId = 498, RoleCode = "Manager", ClaimCode = "WholesaleInvoice" },
                new TrRoleClaim { RoleClaimId = 499, RoleCode = "Manager", ClaimCode = "WholesaleOrder" },
                new TrRoleClaim { RoleClaimId = 500, RoleCode = "Manager", ClaimCode = "WholesaleReturn" },
                new TrRoleClaim { RoleClaimId = 501, RoleCode = "Manager", ClaimCode = "WholesaleReturnCustom" },
                new TrRoleClaim { RoleClaimId = 502, RoleCode = "Manager", ClaimCode = "ChangePriceWS" },
                new TrRoleClaim { RoleClaimId = 503, RoleCode = "Manager", ClaimCode = "DeleteInvoiceWS" },
                new TrRoleClaim { RoleClaimId = 504, RoleCode = "Manager", ClaimCode = "DeleteLineWS" },
                new TrRoleClaim { RoleClaimId = 505, RoleCode = "Manager", ClaimCode = "WholePurchaseInvoice" },
                new TrRoleClaim { RoleClaimId = 506, RoleCode = "Manager", ClaimCode = "WholePurchaseOrder" },
                new TrRoleClaim { RoleClaimId = 507, RoleCode = "Manager", ClaimCode = "WholePurchaseReturn" },
                new TrRoleClaim { RoleClaimId = 508, RoleCode = "Manager", ClaimCode = "WholePurchaseReturnCustom" },
                new TrRoleClaim { RoleClaimId = 509, RoleCode = "Manager", ClaimCode = "ChangePriceWP" },
                new TrRoleClaim { RoleClaimId = 510, RoleCode = "Manager", ClaimCode = "DeleteInvoiceWP" },
                new TrRoleClaim { RoleClaimId = 511, RoleCode = "Manager", ClaimCode = "DeleteLineWP" },
                new TrRoleClaim { RoleClaimId = 512, RoleCode = "Manager", ClaimCode = "Column_ProductCost" },
                new TrRoleClaim { RoleClaimId = 513, RoleCode = "Manager", ClaimCode = "ChangeExchangeRate" },
                new TrRoleClaim { RoleClaimId = 514, RoleCode = "Manager", ClaimCode = "CurrencyList" },
                new TrRoleClaim { RoleClaimId = 515, RoleCode = "Manager", ClaimCode = "PaymentMethodList" },
                new TrRoleClaim { RoleClaimId = 516, RoleCode = "Manager", ClaimCode = "PaymentPlanList" },
                new TrRoleClaim { RoleClaimId = 517, RoleCode = "Manager", ClaimCode = "Departments" },
                new TrRoleClaim { RoleClaimId = 518, RoleCode = "Manager", ClaimCode = "Positions" },
                new TrRoleClaim { RoleClaimId = 519, RoleCode = "Manager", ClaimCode = "EmploymentTypes" },
                new TrRoleClaim { RoleClaimId = 520, RoleCode = "Manager", ClaimCode = "EmployeePositions" },
                new TrRoleClaim { RoleClaimId = 521, RoleCode = "Manager", ClaimCode = "EmployeeContracts" },
                new TrRoleClaim { RoleClaimId = 522, RoleCode = "Manager", ClaimCode = "PayrollPeriods" },
                new TrRoleClaim { RoleClaimId = 523, RoleCode = "Manager", ClaimCode = "PayrollList" },
                new TrRoleClaim { RoleClaimId = 524, RoleCode = "Manager", ClaimCode = "GoogleContactWizard" },
                new TrRoleClaim { RoleClaimId = 525, RoleCode = "Manager", ClaimCode = "ProductFeatureAi" },
                new TrRoleClaim { RoleClaimId = 526, RoleCode = "Manager", ClaimCode = "InvoiceAiOcr" },
                new TrRoleClaim { RoleClaimId = 527, RoleCode = "Manager", ClaimCode = "NotificationRules" },
                new TrRoleClaim { RoleClaimId = 528, RoleCode = "Manager", ClaimCode = "NotificationTemplates" },
                new TrRoleClaim { RoleClaimId = 529, RoleCode = "Admin", ClaimCode = "DailyAttendance" },
                new TrRoleClaim { RoleClaimId = 530, RoleCode = "Admin", ClaimCode = "AttendanceCalculationWizard" },
                new TrRoleClaim { RoleClaimId = 531, RoleCode = "Admin", ClaimCode = "WorkSchedules" },
                new TrRoleClaim { RoleClaimId = 532, RoleCode = "Admin", ClaimCode = "LeaveRequests" },
                new TrRoleClaim { RoleClaimId = 533, RoleCode = "Admin", ClaimCode = "AttendanceSettings" },
                new TrRoleClaim { RoleClaimId = 534, RoleCode = "Admin", ClaimCode = "AttendanceLogs" },
                new TrRoleClaim { RoleClaimId = 535, RoleCode = "Manager", ClaimCode = "DailyAttendance" },
                new TrRoleClaim { RoleClaimId = 536, RoleCode = "Manager", ClaimCode = "AttendanceCalculationWizard" },
                new TrRoleClaim { RoleClaimId = 537, RoleCode = "Manager", ClaimCode = "WorkSchedules" },
                new TrRoleClaim { RoleClaimId = 538, RoleCode = "Manager", ClaimCode = "LeaveRequests" },
                new TrRoleClaim { RoleClaimId = 539, RoleCode = "Manager", ClaimCode = "AttendanceSettings" },
                new TrRoleClaim { RoleClaimId = 540, RoleCode = "Manager", ClaimCode = "AttendanceLogs" },
                new TrRoleClaim { RoleClaimId = 541, RoleCode = "Admin", ClaimCode = "BonusCardNum" },
                new TrRoleClaim { RoleClaimId = 542, RoleCode = "Cashier", ClaimCode = "BonusCardNum" },
                new TrRoleClaim { RoleClaimId = 543, RoleCode = "StoreManager", ClaimCode = "BonusCardNum" },
                new TrRoleClaim { RoleClaimId = 544, RoleCode = "Manager", ClaimCode = "BonusCardNum" },
                new TrRoleClaim { RoleClaimId = 545, RoleCode = "Creditor", ClaimCode = "BonusCardNum" },
                new TrRoleClaim { RoleClaimId = 546, RoleCode = "Admin", ClaimCode = "UnitOfMeasureList" },
                new TrRoleClaim { RoleClaimId = 547, RoleCode = "Admin", ClaimCode = "InvoicePrintFast" },
                new TrRoleClaim { RoleClaimId = 548, RoleCode = "Admin", ClaimCode = "InvoiceWhatsapp" },
                new TrRoleClaim { RoleClaimId = 549, RoleCode = "Admin", ClaimCode = "InvoicePictures" },
                new TrRoleClaim { RoleClaimId = 550, RoleCode = "Admin", ClaimCode = "InvoiceSalesman" },
                new TrRoleClaim { RoleClaimId = 551, RoleCode = "Admin", ClaimCode = "InvoiceSumSameProducts" },
                new TrRoleClaim { RoleClaimId = 552, RoleCode = "Admin", ClaimCode = "PaymentPrintFast" },
                new TrRoleClaim { RoleClaimId = 553, RoleCode = "Admin", ClaimCode = "PaymentWhatsapp" },
                new TrRoleClaim { RoleClaimId = 554, RoleCode = "Admin", ClaimCode = "BonusPaymentDetail" }
               );

            modelBuilder.Entity<TrClaimReport>().HasData(
                new TrClaimReport { ClaimReportId = 1, ClaimCode = "ButunHesabatlar", ReportId = 1 },
                new TrClaimReport { ClaimReportId = 2, ClaimCode = "ButunHesabatlar", ReportId = 2 },
                new TrClaimReport { ClaimReportId = 3, ClaimCode = "ButunHesabatlar", ReportId = 3 },
                new TrClaimReport { ClaimReportId = 4, ClaimCode = "ButunHesabatlar", ReportId = 4 },
                new TrClaimReport { ClaimReportId = 5, ClaimCode = "ButunHesabatlar", ReportId = 5 },
                new TrClaimReport { ClaimReportId = 11, ClaimCode = "ButunHesabatlar", ReportId = 11 },
                new TrClaimReport { ClaimReportId = 12, ClaimCode = "ButunHesabatlar", ReportId = 12 },
                new TrClaimReport { ClaimReportId = 13, ClaimCode = "ButunHesabatlar", ReportId = 13 },
                new TrClaimReport { ClaimReportId = 14, ClaimCode = "ButunHesabatlar", ReportId = 14 },
                new TrClaimReport { ClaimReportId = 15, ClaimCode = "ButunHesabatlar", ReportId = 15 },
                new TrClaimReport { ClaimReportId = 16, ClaimCode = "ButunHesabatlar", ReportId = 16 },
                new TrClaimReport { ClaimReportId = 17, ClaimCode = "ButunHesabatlar", ReportId = 17 },
                new TrClaimReport { ClaimReportId = 18, ClaimCode = "ButunHesabatlar", ReportId = 18 }
               );

            CustomMethods cM = new();

            modelBuilder.Entity<DcReport>().HasData(
                new DcReport { ReportId = 1, ReportTypeId = 0, ReportName = "Report_Embedded_ProductList", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_ProductList.sql"), ReportLayout = "" },
                new DcReport { ReportId = 2, ReportTypeId = 0, ReportName = "Report_Embedded_CurrAccList", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_CurrAccList.sql"), ReportLayout = "" },
                new DcReport { ReportId = 3, ReportTypeId = 0, ReportName = "Report_Embedded_CashRegList", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_CashRegList.sql"), ReportLayout = "" },
                new DcReport { ReportId = 4, ReportTypeId = 0, ReportName = "Report_Embedded_InvoiceReport", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_InvoiceReport.sql"), ReportLayout = "" },
                new DcReport { ReportId = 5, ReportTypeId = 0, ReportName = "Report_Embedded_Barcode", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_Barcode.sql"), ReportLayout = "" },
                new DcReport { ReportId = 6, ReportTypeId = 0, ReportName = "Report_Embedded_InstallmentSale", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_InstallmentSale.sql"), ReportLayout = "" },
                new DcReport { ReportId = 7, ReportTypeId = 0, ReportName = "Report_Embedded_StoreList", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_StoreList.sql"), ReportLayout = "" },
                new DcReport { ReportId = 8, ReportTypeId = 0, ReportName = "Report_Embedded_BarcodeOperation", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_BarcodeOperation.sql"), ReportLayout = "" },
                new DcReport { ReportId = 9, ReportTypeId = 0, ReportName = "Report_Embedded_PaymentReport", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_PaymentReport.sql"), ReportLayout = "" },
                new DcReport { ReportId = 10, ReportTypeId = 0, ReportName = "Report_Embedded_PayrollReport", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Embedded_PayrollReport.sql"), ReportLayout = "" },
                new DcReport { ReportId = 11, ReportTypeId = 1, ReportCategoryId = 5, ReportName = "Xərclər", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_Expenses.sql"), ReportLayout = "" },
                new DcReport { ReportId = 12, ReportTypeId = 1, ReportCategoryId = 5, ReportName = "Pulun Hərəkəti", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_MoneyMovements.sql"), ReportLayout = "" },
                new DcReport { ReportId = 13, ReportTypeId = 1, ReportCategoryId = 1, ReportName = "Cari Hesab ilə Əməliyatlar", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_MovementsWithAccounts.sql"), ReportLayout = "" },
                new DcReport { ReportId = 14, ReportTypeId = 1, ReportCategoryId = 3, ReportName = "Məhsulun Hərəkəti", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_ProductMovements.sql"), ReportLayout = "" },
                new DcReport { ReportId = 15, ReportTypeId = 1, ReportCategoryId = 7, ReportName = "Gəlir", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_Profit.sql"), ReportLayout = "" },
                new DcReport { ReportId = 16, ReportTypeId = 1, ReportCategoryId = 3, ReportName = "Son Gələn Mallar", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_RecentGoods.sql"), ReportLayout = "" },
                new DcReport { ReportId = 17, ReportTypeId = 1, ReportCategoryId = 3, ReportName = "Depoların Qalığı", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_WarehouseBalance.sql"), ReportLayout = "" },
                new DcReport { ReportId = 18, ReportTypeId = 2, ReportCategoryId = 3, ReportName = "Məhsul Kartı", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Detail_ProductCard.sql"), ReportLayout = "" },
                new DcReport { ReportId = 19, ReportTypeId = 1, ReportCategoryId = 3, ReportName = "Məhsul Qalığı", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_ProductBalanceSerialNumber.sql"), ReportLayout = "" },
                new DcReport { ReportId = 20, ReportTypeId = 1, ReportCategoryId = 1, ReportName = "Alacaqlar", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_Receivables.sql"), ReportLayout = "" },
                new DcReport { ReportId = 21, ReportTypeId = 1, ReportCategoryId = 2, ReportName = "Verəcəklər", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_Payables.sql"), ReportLayout = "" },
                new DcReport { ReportId = 22, ReportTypeId = 1, ReportCategoryId = 2, ReportName = "Bonus Jurnalı", ReportQuery = cM.GetDataFromFile("Foxoft.AppCode.Report." + "Report_Grid_LoyaltyLedger.sql"), ReportLayout = "" }
               // reportlarin layoutlarin FormLogin de duzelt
               );

            modelBuilder.Entity<DcReportVariableType>().HasData(
                new DcReportVariableType { VariableTypeId = 1, VariableTypeDesc = "Parameter" },
                new DcReportVariableType { VariableTypeId = 2, VariableTypeDesc = "Filter" }
               );

            modelBuilder.Entity<DcReportVariable>().HasData(
                new DcReportVariable { VariableId = 1, ReportId = 4, VariableTypeId = 1, VariableProperty = "InvoiceHeaderId", Representative = "@InvoiceHeaderId", VariableValue = "", VariableOperator = "", VariableValueType = "System.Guid" },
                new DcReportVariable { VariableId = 2, ReportId = 13, VariableTypeId = 2, VariableProperty = "CurrAccCode", Representative = "{CurrAccCode}", VariableValue = "c-0000001", VariableOperator = "=", VariableValueType = "System.String" },
                new DcReportVariable { VariableId = 3, ReportId = 17, VariableTypeId = 2, VariableProperty = "DocumentDate", Representative = "{StartDate}", VariableValue = "08.01.2030", VariableOperator = "<=", VariableValueType = "System.DateTime" },
                new DcReportVariable { VariableId = 4, ReportId = 9, VariableTypeId = 1, VariableProperty = "PaymentHeaderId", Representative = "@PaymentHeaderId", VariableValue = "", VariableOperator = "", VariableValueType = "System.Guid" },
                new DcReportVariable { VariableId = 5, ReportId = 10, VariableTypeId = 1, VariableProperty = "PayrollHeaderId", Representative = "@PayrollHeaderId", VariableValue = "", VariableOperator = "", VariableValueType = "System.Guid" }
               );

            modelBuilder.Entity<DcReportCategory>().HasData(
                new DcReportCategory { ReportCategoryId = 1, ReportCategoryDesc = "Satış və Müştəri Hesabatları" },
                new DcReportCategory { ReportCategoryId = 2, ReportCategoryDesc = "Satınalma və Təchizatçı Hesabatları" },
                new DcReportCategory { ReportCategoryId = 3, ReportCategoryDesc = "Məhsul və Stok Hesabatları" },
                new DcReportCategory { ReportCategoryId = 4, ReportCategoryDesc = "İstehsal Hesabatları" },
                new DcReportCategory { ReportCategoryId = 5, ReportCategoryDesc = "Maliyyə Hesabatları" },
                new DcReportCategory { ReportCategoryId = 6, ReportCategoryDesc = "Kadr və İnsan Resursları Hesabatları" },
                new DcReportCategory { ReportCategoryId = 7, ReportCategoryDesc = "Mənfəət/Zərər və Rentabellik Hesabatları" }
            );

            modelBuilder.Entity<DcOffice>().HasData(
               new DcOffice { OfficeCode = "ofs01", OfficeDesc = "Mərkəz Ofisi" }
               );

            modelBuilder.Entity<DcPaymentKind>().HasData(
                new DcPaymentKind { PaymentKindId = PaymentKind.Unknown, PaymentKindDesc = "Unknown" },
                new DcPaymentKind { PaymentKindId = PaymentKind.Payment, PaymentKindDesc = "Payment" },
                new DcPaymentKind { PaymentKindId = PaymentKind.Invoice, PaymentKindDesc = "Invoice" },
                new DcPaymentKind { PaymentKindId = PaymentKind.Installment, PaymentKindDesc = "Installment" }
                );

            modelBuilder.Entity<DcPaymentType>().HasData(
                new DcPaymentType { PaymentTypeCode = PaymentType.Cash, PaymentTypeDesc = "Nağd" },
                new DcPaymentType { PaymentTypeCode = PaymentType.Cashless, PaymentTypeDesc = "Nağdsız" },
                new DcPaymentType { PaymentTypeCode = PaymentType.Bonus, PaymentTypeDesc = "Bonus" },
                new DcPaymentType { PaymentTypeCode = PaymentType.Commission, PaymentTypeDesc = "Komissiya" }
                );

            modelBuilder.Entity<DcPaymentMethod>().HasData(
                new DcPaymentMethod { PaymentMethodId = 1, PaymentTypeCode = PaymentType.Cash, PaymentMethodDesc = "Nağd" },
                new DcPaymentMethod { PaymentMethodId = 2, PaymentTypeCode = PaymentType.Cashless, PaymentMethodDesc = "Bir Kart", IsRedirected = true, RedirectedCurrAccCode = "C-000006" },
                new DcPaymentMethod { PaymentMethodId = 3, PaymentTypeCode = PaymentType.Cash, PaymentMethodDesc = "Çatdırılma zamanı nağd ödə" },
                new DcPaymentMethod { PaymentMethodId = 4, PaymentTypeCode = PaymentType.Cashless, PaymentMethodDesc = "Saytda nağd ödə" }
                );

            modelBuilder.Entity<DcPaymentPlan>().HasData(
                new DcPaymentPlan { PaymentPlanCode = "M03", PaymentPlanDesc = "3 AY", PaymentMethodId = 2, DurationInMonths = 3 },
                new DcPaymentPlan { PaymentPlanCode = "M06", PaymentPlanDesc = "6 AY", PaymentMethodId = 2, DurationInMonths = 6 },
                new DcPaymentPlan { PaymentPlanCode = "M09", PaymentPlanDesc = "9 AY", PaymentMethodId = 2, DurationInMonths = 9 },
                new DcPaymentPlan { PaymentPlanCode = "M12", PaymentPlanDesc = "12 AY", PaymentMethodId = 2, DurationInMonths = 12 },
                new DcPaymentPlan { PaymentPlanCode = "M18", PaymentPlanDesc = "18 AY", PaymentMethodId = 2, DurationInMonths = 18 },
                new DcPaymentPlan { PaymentPlanCode = "M24", PaymentPlanDesc = "24 AY", PaymentMethodId = 2, DurationInMonths = 24 },
                new DcPaymentPlan { PaymentPlanCode = "B03", PaymentPlanDesc = "3 AY", PaymentMethodId = 3, DurationInMonths = 3 },
                new DcPaymentPlan { PaymentPlanCode = "B06", PaymentPlanDesc = "6 AY", PaymentMethodId = 3, DurationInMonths = 6 },
                new DcPaymentPlan { PaymentPlanCode = "B09", PaymentPlanDesc = "9 AY", PaymentMethodId = 3, DurationInMonths = 9 },
                new DcPaymentPlan { PaymentPlanCode = "B12", PaymentPlanDesc = "12 AY", PaymentMethodId = 3, DurationInMonths = 12 },
                new DcPaymentPlan { PaymentPlanCode = "B18", PaymentPlanDesc = "18 AY", PaymentMethodId = 3, DurationInMonths = 18 },
                new DcPaymentPlan { PaymentPlanCode = "B24", PaymentPlanDesc = "24 AY", PaymentMethodId = 3, DurationInMonths = 24 }
                );

            modelBuilder.Entity<DcInstallmentPlan>().HasData(
                new DcInstallmentPlan { InstallmentPlanCode = "I00", InstallmentPlanDesc = "Təyin edilməyib", DurationInMonths = 0, InterestRate = 0f, IsDefault = true },
                new DcInstallmentPlan { InstallmentPlanCode = "I03", InstallmentPlanDesc = "3 AY", DurationInMonths = 3, InterestRate = 0f },
                new DcInstallmentPlan { InstallmentPlanCode = "I06", InstallmentPlanDesc = "6 AY", DurationInMonths = 6, InterestRate = 0f },
                new DcInstallmentPlan { InstallmentPlanCode = "I09", InstallmentPlanDesc = "9 AY", DurationInMonths = 9, InterestRate = 0f },
                new DcInstallmentPlan { InstallmentPlanCode = "I12", InstallmentPlanDesc = "12 AY", DurationInMonths = 12, InterestRate = 0f },
                new DcInstallmentPlan { InstallmentPlanCode = "I18", InstallmentPlanDesc = "18 AY", DurationInMonths = 18, InterestRate = 0f },
                new DcInstallmentPlan { InstallmentPlanCode = "I24", InstallmentPlanDesc = "24 AY", DurationInMonths = 24, InterestRate = 0f }
                );

            modelBuilder.Entity<DcProcess>().HasData(
                new DcProcess { ProcessCode = "RP", ProcessDesc = "Alış", ProcessDir = 1 },
                new DcProcess { ProcessCode = "RS", ProcessDesc = "Satış", ProcessDir = 2 },
                new DcProcess { ProcessCode = "RPO", ProcessDesc = "Alış Sifarişi", ProcessDir = 1 },
                new DcProcess { ProcessCode = "RSO", ProcessDesc = "Satış Sifarişi", ProcessDir = 2 },
                new DcProcess { ProcessCode = "SB", ProcessDesc = "Toptan Alış", ProcessDir = 1 },
                new DcProcess { ProcessCode = "WS", ProcessDesc = "Toptan Satış", ProcessDir = 2 },
                new DcProcess { ProcessCode = "SBO", ProcessDesc = "Toptan Alış Sifarişi", ProcessDir = 1 },
                new DcProcess { ProcessCode = "WSO", ProcessDesc = "Toptan Satış Sifarişi", ProcessDir = 2 },
                new DcProcess { ProcessCode = "CN", ProcessDesc = "Sayım", ProcessDir = 0 },
                new DcProcess { ProcessCode = "CI", ProcessDesc = "Sayım Artırma", ProcessDir = 1 },
                new DcProcess { ProcessCode = "CO", ProcessDesc = "Sayım Azaltma", ProcessDir = 2 },
                new DcProcess { ProcessCode = "WI", ProcessDesc = "Təhvil Alma", ProcessDir = 1 },
                new DcProcess { ProcessCode = "WO", ProcessDesc = "Təhvil Vermə", ProcessDir = 2 },
                new DcProcess { ProcessCode = "PA", ProcessDesc = "Ödəmə", ProcessDir = 2 },
                new DcProcess { ProcessCode = "EX", ProcessDesc = "Xərc", ProcessDir = 1 },
                new DcProcess { ProcessCode = "EI", ProcessDesc = "Faktura Xərci", ProcessDir = 1 },
                new DcProcess { ProcessCode = "PE", ProcessDesc = "Dovr", ProcessDir = 1 },
                new DcProcess { ProcessCode = "TF", ProcessDesc = "Transfer", ProcessDir = 2 },
                new DcProcess { ProcessCode = "IT", ProcessDesc = "Mal Transferi", ProcessDir = 2 },
                new DcProcess { ProcessCode = "CT", ProcessDesc = "Pul Transferi", ProcessDir = 2 },
                new DcProcess { ProcessCode = "PL", ProcessDesc = "Qiymət Cədvəli", ProcessDir = 0 },
                new DcProcess { ProcessCode = "IS", ProcessDesc = "Taksit Satışı", ProcessDir = 2 }
                );

            modelBuilder.Entity<DcProduct>().HasData(
                new DcProduct { ProductTypeCode = 1, ProductCode = "test01", DefaultUnitOfMeasureId = 1, ProductDesc = "Test Məhsul 01", RetailPrice = 4.5m, CreatedDate = new DateTime(1901, 01, 01) },
                new DcProduct { ProductTypeCode = 1, ProductCode = "test02", DefaultUnitOfMeasureId = 1, ProductDesc = "Test Məhsul 01", RetailPrice = 2.5m, CreatedDate = new DateTime(1901, 01, 01) },
                new DcProduct { ProductTypeCode = 2, ProductCode = "01", DefaultUnitOfMeasureId = 1, ProductDesc = "Ümumi Xərc", CreatedDate = new DateTime(1901, 01, 01) },
                new DcProduct { ProductTypeCode = 2, ProductCode = "02", DefaultUnitOfMeasureId = 1, ProductDesc = "Yer Pulu", CreatedDate = new DateTime(1901, 01, 01) }
            );

            modelBuilder.Entity<DcUnitOfMeasure>().HasData(
                new DcUnitOfMeasure { UnitOfMeasureId = 1, UnitOfMeasureDesc = "ədəd", ConversionRate = 1m, Level = 0, IsBasic = true },
                new DcUnitOfMeasure { UnitOfMeasureId = 2, UnitOfMeasureDesc = "kq", ConversionRate = 1m, Level = 0, IsBasic = true },
                new DcUnitOfMeasure { UnitOfMeasureId = 3, UnitOfMeasureDesc = "metr", ConversionRate = 1m, Level = 0, IsBasic = true },
                new DcUnitOfMeasure { UnitOfMeasureId = 4, UnitOfMeasureDesc = "litr", ConversionRate = 1m, Level = 0, IsBasic = true },
                new DcUnitOfMeasure { UnitOfMeasureId = 5, UnitOfMeasureDesc = "gram", ParentUnitOfMeasureId = 2, ConversionRate = 0.001m, Level = 1, IsBasic = false }
            );

            modelBuilder.Entity<DcBarcodeType>().HasData(
                new DcBarcodeType { BarcodeTypeCode = "Serbest", BarcodeTypeDesc = "Sərbəst", DefaultBarcodeType = false },
                new DcBarcodeType { BarcodeTypeCode = "EAN13", BarcodeTypeDesc = "EAN13", DefaultBarcodeType = true }
            );

            modelBuilder.Entity<DcProductType>().HasData(
                new DcProductType { ProductTypeCode = 1, ProductTypeDesc = "Məhsul" },
                new DcProductType { ProductTypeCode = 2, ProductTypeDesc = "Xərc" },
                new DcProductType { ProductTypeCode = 3, ProductTypeDesc = "Servis" }
            );

            modelBuilder.Entity<DcWarehouse>().HasData(
                new DcWarehouse { WarehouseCode = "depo-01", WarehouseDesc = "Mərkəz deposu", OfficeCode = "ofs01", StoreCode = "MGZ01", IsDefault = true });

            modelBuilder.Entity<DcReportType>().HasData(
                new DcReportType { ReportTypeId = 0, ReportTypeDesc = "Embedded" },
                new DcReportType { ReportTypeId = 1, ReportTypeDesc = "Grid" },
                new DcReportType { ReportTypeId = 2, ReportTypeDesc = "Detail" }
                );

            modelBuilder.Entity<DcPriceType>().HasData(
                new DcPriceType { PriceTypeCode = "STD", PriceTypeDesc = "Standart" }
                );

            CustomMethods customMethods = new();
            string gvListDefault = customMethods.GetDataFromFile("Foxoft.AppCode.GvListDefaultLayout.xml");

            modelBuilder.Entity<AppSetting>().HasData(
                new AppSetting { Id = 1, GridViewLayout = gvListDefault, AppFontSize = AppFontSettings.DefaultFontSize, DefaultUnitOfMeasureId = 1 });

            modelBuilder.Entity<DcVariable>().HasData(
                new DcVariable { VariableCode = "20", VariableDesc = "Barkod" },
                new DcVariable { VariableCode = "C", VariableDesc = "Cari" },
                new DcVariable { VariableCode = "CN", VariableDesc = "Sayım" },
                new DcVariable { VariableCode = "CI", VariableDesc = "Sayım Artırma" },
                new DcVariable { VariableCode = "CO", VariableDesc = "Sayım Azaltma" },
                new DcVariable { VariableCode = "WI", VariableDesc = "Təhvil Alma" },
                new DcVariable { VariableCode = "WO", VariableDesc = "Təhvil Vermə" },
                new DcVariable { VariableCode = "P", VariableDesc = "Məhsul" },
                new DcVariable { VariableCode = "RS", VariableDesc = "Pərakəndə Satış" },
                new DcVariable { VariableCode = "RP", VariableDesc = "Pərakəndə Alış" },
                new DcVariable { VariableCode = "PA", VariableDesc = "Ödəmə" },
                new DcVariable { VariableCode = "SB", VariableDesc = "Toptan Alış" },
                new DcVariable { VariableCode = "WS", VariableDesc = "Toptan Satış" },
                new DcVariable { VariableCode = "RSO", VariableDesc = "Pərakəndə Satış Sifarişi" },
                new DcVariable { VariableCode = "RPO", VariableDesc = "Pərakəndə Alış Sifarişi" },
                new DcVariable { VariableCode = "SBO", VariableDesc = "Toptan Alış Sifarişi" },
                new DcVariable { VariableCode = "WSO", VariableDesc = "Topdan Satış Sifarişi" },
                new DcVariable { VariableCode = "EX", VariableDesc = "Xərclər" },
                new DcVariable { VariableCode = "EI", VariableDesc = "Xərclər" },
                new DcVariable { VariableCode = "IT", VariableDesc = "Mal Transferi" },
                new DcVariable { VariableCode = "CT", VariableDesc = "Pul transferi" },
                new DcVariable { VariableCode = "IS", VariableDesc = "Taksit Satışı" },
                new DcVariable { VariableCode = "CP", VariableDesc = "Kampaniya" }
                );

            modelBuilder.Entity<DcCrmActivityType>().HasData(
                new DcCrmActivityType { ActivityTypeId = 1, ActivityTypeDesc = "Zəng", IsDisabled = false },
                new DcCrmActivityType { ActivityTypeId = 2, ActivityTypeDesc = "Görüş", IsDisabled = false },
                new DcCrmActivityType { ActivityTypeId = 3, ActivityTypeDesc = "Tapşırıq", IsDisabled = false },
                new DcCrmActivityType { ActivityTypeId = 4, ActivityTypeDesc = "Email", IsDisabled = false },
                new DcCrmActivityType { ActivityTypeId = 5, ActivityTypeDesc = "Ziyarət", IsDisabled = false }
            );

            // --- DcPosButton Seed Data ---
            modelBuilder.Entity<DcPosButton>().HasData(
                new DcPosButton { Id = 1,  ButtonName = "btn_ProductSearch",       ButtonDescription = "Məhsul Axtar",       IsVisible = true, SortOrder = 0 },
                new DcPosButton { Id = 2,  ButtonName = "btn_SalesPerson",         ButtonDescription = "Satıcı",             IsVisible = true, SortOrder = 1 },
                new DcPosButton { Id = 3,  ButtonName = "btn_DeleteLine",          ButtonDescription = "Sətri Sil",          IsVisible = true, SortOrder = 2 },
                new DcPosButton { Id = 4,  ButtonName = "btn_CancelInvoice",       ButtonDescription = "Çeki Ləğv Et",       IsVisible = true, SortOrder = 3 },
                new DcPosButton { Id = 5,  ButtonName = "btn_UncomplatedInvoices", ButtonDescription = "Natamam Fakturalar",  IsVisible = true, SortOrder = 4 },
                new DcPosButton { Id = 6,  ButtonName = "btn_Print",               ButtonDescription = "Çap",                IsVisible = true, SortOrder = 5 },
                new DcPosButton { Id = 7,  ButtonName = "btn_PrintPreview",        ButtonDescription = "Çap Görünüş",        IsVisible = true, SortOrder = 6 },
                new DcPosButton { Id = 8,  ButtonName = "btn_ReportZ",             ButtonDescription = "Gün Sonu",           IsVisible = true, SortOrder = 7 },
                new DcPosButton { Id = 9,  ButtonName = "btn_AddBasket",           ButtonDescription = "Səbətə At",          IsVisible = true, SortOrder = 8 },
                new DcPosButton { Id = 10, ButtonName = "btn_LineDiscount",        ButtonDescription = "Sətir Endirimi",     IsVisible = true, SortOrder = 9 },
                new DcPosButton { Id = 11, ButtonName = "btn_InvoiceDiscount",     ButtonDescription = "Qaimə Endirimi",     IsVisible = true, SortOrder = 10 },
                new DcPosButton { Id = 12, ButtonName = "btn_LoyaltyCard",         ButtonDescription = "Bonus Kart",         IsVisible = true, SortOrder = 11 },
                new DcPosButton { Id = 13, ButtonName = "btn_Desc",                ButtonDescription = "Faktura Açıqlama",   IsVisible = true, SortOrder = 12 },
                new DcPosButton { Id = 14, ButtonName = "btn_LineDesc",            ButtonDescription = "Sətir Açıqlama",     IsVisible = true, SortOrder = 13 },
                new DcPosButton { Id = 15, ButtonName = "btn_CampaignApply",       ButtonDescription = "Kampaniya Tətbiq Et",IsVisible = true, SortOrder = 14 },
                new DcPosButton { Id = 16, ButtonName = "btn_CampaignDelete",      ButtonDescription = "Kampaniyanı Sil",    IsVisible = true, SortOrder = 15 },
                new DcPosButton { Id = 17, ButtonName = "btn_CampaignLog",         ButtonDescription = "Kampaniya Log",      IsVisible = false, SortOrder = 16 },
                new DcPosButton { Id = 18, ButtonName = "btn_PromoCode",           ButtonDescription = "Promo Kod",          IsVisible = false, SortOrder = 17 }
            );
        }

        private static void ConfigureNotificationModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DcNotificationType>(entity =>
            {
                entity.ToTable("DcNotificationTypes");
                entity.HasIndex(x => x.CategoryCode);
            });

            modelBuilder.Entity<DcNotificationRule>(entity =>
            {
                entity.ToTable("DcNotificationRules");
                entity.HasIndex(x => new { x.NotificationTypeCode, x.StoreCode })
                      .IsUnique()
                      .HasFilter(null);
            });

            modelBuilder.Entity<DcNotificationRecipientRule>(entity =>
            {
                entity.ToTable("DcNotificationRecipientRules");
                entity.HasIndex(x => new { x.NotificationTypeCode, x.RoleCode, x.StoreCode })
                      .IsUnique()
                      .HasFilter(null);
            });

            modelBuilder.Entity<DcNotificationTemplate>(entity =>
            {
                entity.ToTable("DcNotificationTemplates");
                entity.HasIndex(x => new { x.NotificationTypeCode, x.LanguageCode })
                      .IsUnique();
            });

            modelBuilder.Entity<TrNotification>(entity =>
            {
                entity.ToTable("TrNotifications");
                entity.HasIndex(x => x.NotificationKey)
                      .IsUnique()
                      .HasFilter("[Status] = N'Active'");
                entity.HasIndex(x => new { x.NotificationTypeCode, x.Status, x.StoreCode });
                entity.Property(x => x.Status)
                      .HasDefaultValue(NotificationStatuses.Active);
                entity.Property(x => x.LastRaisedDate)
                      .HasDefaultValueSql("sysdatetime()");
            });

            modelBuilder.Entity<TrNotificationRecipient>(entity =>
            {
                entity.ToTable("TrNotificationRecipients");
                entity.HasIndex(x => new { x.NotificationId, x.CurrAccCode })
                      .IsUnique();
                entity.HasIndex(x => new { x.CurrAccCode, x.Status });
                entity.Property(x => x.Status)
                      .HasDefaultValue(NotificationRecipientStatuses.Unread);
            });

            modelBuilder.Entity<TrNotificationChannelOutbox>(entity =>
            {
                entity.ToTable("TrNotificationChannelOutboxes");
                entity.HasIndex(x => new { x.Status, x.CreatedDate });
                entity.Property(x => x.Status)
                      .HasDefaultValue(NotificationOutboxStatuses.Pending);
                entity.Property(x => x.TryCount)
                      .HasDefaultValue(0);
                entity.Property(x => x.CreatedDate)
                      .HasDefaultValueSql("sysdatetime()");
            });

            modelBuilder.Entity<TrNotificationAudit>(entity =>
            {
                entity.ToTable("TrNotificationAudits");
                entity.HasIndex(x => new { x.NotificationId, x.ActionDate });
                entity.Property(x => x.ActionDate)
                      .HasDefaultValueSql("sysdatetime()");
            });
        }

        private static DcNotificationType[] GetNotificationTypes()
        {
            return new[]
            {
                CreateNotificationType(NotificationTypeCodes.ProductStockWarning, NotificationCategories.Stock, "Product Stock Warning Level", NotificationSeverities.Warning, false, 10),
                CreateNotificationType(NotificationTypeCodes.ProductOutOfStock, NotificationCategories.Stock, "Product Out Of Stock", NotificationSeverities.Critical, true, 20, isEnabled: false),
                CreateNotificationType(NotificationTypeCodes.NegativeStock, NotificationCategories.Stock, "Negative Stock", NotificationSeverities.Critical, true, 30),
                CreateNotificationType(NotificationTypeCodes.OverStock, NotificationCategories.Stock, "Over Stock", NotificationSeverities.Warning, false, 40),
                CreateNotificationType(NotificationTypeCodes.ExpiredProduct, NotificationCategories.Stock, "Expired Product", NotificationSeverities.High, true, 50),
                CreateNotificationType(NotificationTypeCodes.ProductExpireSoon, NotificationCategories.Stock, "Product Expire Soon", NotificationSeverities.Warning, false, 60),
                CreateNotificationType(NotificationTypeCodes.SerialImeiMissing, NotificationCategories.Stock, "Serial/Imei Missing", NotificationSeverities.Warning, false, 70),
                CreateNotificationType(NotificationTypeCodes.StockTransferPending, NotificationCategories.Stock, "Stock Transfer Pending", NotificationSeverities.Info, false, 80),
                CreateNotificationType(NotificationTypeCodes.StockTransferRejected, NotificationCategories.Stock, "Stock Transfer Rejected", NotificationSeverities.High, true, 90),
                CreateNotificationType(NotificationTypeCodes.InventoryDifference, NotificationCategories.Stock, "Inventory Difference", NotificationSeverities.High, true, 100),
                CreateNotificationType(NotificationTypeCodes.SaleBelowMinimumPrice, NotificationCategories.Sale, "Sale Below Minimum Price", NotificationSeverities.High, true, 110),
                CreateNotificationType(NotificationTypeCodes.DiscountApprovalRequired, NotificationCategories.Sale, "Discount Approval Required", NotificationSeverities.Warning, false, 120),
                CreateNotificationType(NotificationTypeCodes.InvoiceNotPosted, NotificationCategories.Sale, "Invoice Not Posted", NotificationSeverities.Warning, false, 130),
                CreateNotificationType(NotificationTypeCodes.CustomerCreditLimitExceeded, NotificationCategories.Sale, "Customer Credit Limit Exceeded", NotificationSeverities.High, true, 140),
                CreateNotificationType(NotificationTypeCodes.LargeSaleCreated, NotificationCategories.Sale, "Large Sale Created", NotificationSeverities.Info, false, 150),
                CreateNotificationType(NotificationTypeCodes.ProductPurchase, NotificationCategories.Sale, "Product Purchase", NotificationSeverities.Info, false, 155),
                CreateNotificationType(NotificationTypeCodes.ReturnCreated, NotificationCategories.Sale, "Return Created", NotificationSeverities.Info, false, 160),
                CreateNotificationType(NotificationTypeCodes.PurchaseOrderPending, NotificationCategories.Purchase, "Purchase Order Pending", NotificationSeverities.Info, false, 170),
                CreateNotificationType(NotificationTypeCodes.SupplierDebtDue, NotificationCategories.Purchase, "Supplier Debt Due", NotificationSeverities.Warning, false, 180),
                CreateNotificationType(NotificationTypeCodes.PurchasePriceChanged, NotificationCategories.Purchase, "Purchase Price Changed", NotificationSeverities.Info, false, 190),
                CreateNotificationType(NotificationTypeCodes.SupplierInvoiceMissing, NotificationCategories.Purchase, "Supplier Invoice Missing", NotificationSeverities.Warning, false, 200),
                CreateNotificationType(NotificationTypeCodes.CashBalanceWarning, NotificationCategories.Payment, "Cash Balance Warning", NotificationSeverities.Warning, false, 210),
                CreateNotificationType(NotificationTypeCodes.PaymentNotConfirmed, NotificationCategories.Payment, "Payment Not Confirmed", NotificationSeverities.Warning, false, 220),
                CreateNotificationType(NotificationTypeCodes.BankPaymentImported, NotificationCategories.Payment, "Bank Payment Imported", NotificationSeverities.Info, false, 230),
                CreateNotificationType(NotificationTypeCodes.CashboxClosingMissing, NotificationCategories.Payment, "Cashbox Closing Missing", NotificationSeverities.High, true, 240),
                CreateNotificationType(NotificationTypeCodes.PaymentDifference, NotificationCategories.Payment, "Payment Difference", NotificationSeverities.High, true, 250),
                CreateNotificationType(NotificationTypeCodes.InstallmentDueSoon, NotificationCategories.Installment, "Installment Due Soon", NotificationSeverities.Warning, false, 260),
                CreateNotificationType(NotificationTypeCodes.InstallmentOverdue, NotificationCategories.Installment, "Installment Overdue", NotificationSeverities.High, true, 270),
                CreateNotificationType(NotificationTypeCodes.InstallmentPaid, NotificationCategories.Installment, "Installment Paid", NotificationSeverities.Info, false, 280),
                CreateNotificationType(NotificationTypeCodes.CreditClosed, NotificationCategories.Installment, "Credit Closed", NotificationSeverities.Info, false, 290),
                CreateNotificationType(NotificationTypeCodes.CustomerDebtIncreased, NotificationCategories.Installment, "Customer Debt Increased", NotificationSeverities.Warning, false, 300),
                CreateNotificationType(NotificationTypeCodes.CustomerBirthday, NotificationCategories.Customer, "Customer Birthday", NotificationSeverities.Info, false, 310),
                CreateNotificationType(NotificationTypeCodes.CustomerInactive, NotificationCategories.Customer, "Customer Inactive", NotificationSeverities.Info, false, 320),
                CreateNotificationType(NotificationTypeCodes.VipCustomerSale, NotificationCategories.Customer, "VIP Customer Sale", NotificationSeverities.Info, false, 330),
                CreateNotificationType(NotificationTypeCodes.NewCustomerCreated, NotificationCategories.Customer, "New Customer Created", NotificationSeverities.Info, false, 340),
                CreateNotificationType(NotificationTypeCodes.BackupFailed, NotificationCategories.System, "Backup Failed", NotificationSeverities.Critical, true, 350),
                CreateNotificationType(NotificationTypeCodes.IntegrationFailed, NotificationCategories.System, "Integration Failed", NotificationSeverities.High, true, 360),
                CreateNotificationType(NotificationTypeCodes.SyncFailed, NotificationCategories.System, "Sync Failed", NotificationSeverities.High, true, 370),
                CreateNotificationType(NotificationTypeCodes.LicenseExpireSoon, NotificationCategories.System, "License Expire Soon", NotificationSeverities.Warning, false, 380),
                CreateNotificationType(NotificationTypeCodes.UserLoginFailedManyTimes, NotificationCategories.System, "User Login Failed Many Times", NotificationSeverities.Critical, true, 390),
                CreateNotificationType(NotificationTypeCodes.InstallmentDueToday, NotificationCategories.Installment, "Installment Due Today", NotificationSeverities.Warning, false, 265)
            };
        }

        private static DcNotificationRule[] GetNotificationRules()
        {
            return GetNotificationTypes()
                .Select((notificationType, index) => new DcNotificationRule
                {
                    NotificationRuleId = index + 1,
                    RuleName = notificationType.NotificationTypeDesc,
                    NotificationTypeCode = notificationType.NotificationTypeCode,
                    StoreCode = null,
                    IsEnabled = notificationType.IsEnabled,
                    ThrottleMinutes = GetDefaultNotificationThrottleMinutes(notificationType.NotificationTypeCode),
                    ChannelCodes = GetDefaultNotificationChannelCodes(notificationType),
                    PopupMinSeverity = NotificationSeverities.High
                })
                .ToArray();
        }

        private static DcNotificationTemplate[] GetNotificationTemplates()
        {
            return new[]
            {
                new DcNotificationTemplate
                {
                    NotificationTemplateId = 1,
                    NotificationTypeCode = NotificationTypeCodes.ProductStockWarning,
                    LanguageCode = "az",
                    TitleTemplate = "Məhsul qalığı azalıb",
                    BodyTemplate = "{ProductDesc} məhsulunun {WarehouseDesc} anbarında qalığı xəbərdarlıq limitindən aşağı düşüb.\n\nMəhsul kodu: {ProductCode}\nMövcud qalıq: {AvailableQty}\nMinimum limit: {WarningQty}",
                    IsEnabled = true
                },
                new DcNotificationTemplate
                {
                    NotificationTemplateId = 2,
                    NotificationTypeCode = NotificationTypeCodes.ProductOutOfStock,
                    LanguageCode = "az",
                    TitleTemplate = "Məhsul anbarda bitib",
                    BodyTemplate = "{ProductDesc} məhsulunun {WarehouseDesc} anbarında satışa yararlı qalığı 0-dır.\n\nMəhsul kodu: {ProductCode}\nAnbar: {WarehouseDesc}",
                    IsEnabled = true
                },
                new DcNotificationTemplate
                {
                    NotificationTemplateId = 3,
                    NotificationTypeCode = NotificationTypeCodes.NegativeStock,
                    LanguageCode = "az",
                    TitleTemplate = "Məhsul qalığı mənfidir",
                    BodyTemplate = "{ProductDesc} məhsulunun {WarehouseDesc} anbarında qalığı mənfiyə düşüb.\n\nMəhsul kodu: {ProductCode}\nMövcud qalıq: {AvailableQty}",
                    IsEnabled = true
                },
                new DcNotificationTemplate
                {
                    NotificationTemplateId = 4,
                    NotificationTypeCode = NotificationTypeCodes.InstallmentDueSoon,
                    LanguageCode = "az",
                    TitleTemplate = "Kredit ödənişinə xatırlatma",
                    BodyTemplate = "Hörmətli müştəri! {StoreDesc} mağazasından götürdüyünüz məhsulun aylıq ödənişinə {day} gün qalıb. Əlaqə nömrəsi: {StorePhone}",
                    IsEnabled = true
                },
                new DcNotificationTemplate
                {
                    NotificationTemplateId = 5,
                    NotificationTypeCode = NotificationTypeCodes.InstallmentDueToday,
                    LanguageCode = "az",
                    TitleTemplate = "Kredit ödəniş günü",
                    BodyTemplate = "{StoreDesc} mağazasından götürdüyünüz məhsulun ödənişinin bu gün vaxtıdır. Xahiş edirik, ödənişinizi vaxtında ödəyəsiniz. Əlaqə nömrəsi: {StorePhone}",
                    IsEnabled = true
                },
                new DcNotificationTemplate
                {
                    NotificationTemplateId = 6,
                    NotificationTypeCode = NotificationTypeCodes.ProductPurchase,
                    LanguageCode = "az",
                    TitleTemplate = "Məhsul satışı",
                    BodyTemplate = "Yeni cihazınız xeyirli olsun. Bizi seçdiyiniz üçün təşəkkür edirik.",
                    IsEnabled = true
                },
                new DcNotificationTemplate
                {
                    NotificationTemplateId = 7,
                    NotificationTypeCode = NotificationTypeCodes.CreditClosed,
                    LanguageCode = "az",
                    TitleTemplate = "Kredit bağlandı",
                    BodyTemplate = "Hörmətli müştəri, sizin kreditiniz tam bağlandı. Bizi seçdiyiniz üçün təşəkkürlər! {StorePhone}",
                    IsEnabled = true
                },
                new DcNotificationTemplate
                {
                    NotificationTemplateId = 8,
                    NotificationTypeCode = NotificationTypeCodes.InstallmentPaid,
                    LanguageCode = "az",
                    TitleTemplate = "Kredit ödənişi",
                    BodyTemplate = "{StoreDesc} mağazasından götürdüyünüz məhsulun {paid} AZN aylıq krediti ödəndi. Qalıq borcunuz {debit} AZN-dir.",
                    IsEnabled = true
                },
                new DcNotificationTemplate
                {
                    NotificationTemplateId = 9,
                    NotificationTypeCode = NotificationTypeCodes.CustomerBirthday,
                    LanguageCode = "az",
                    TitleTemplate = "Ad günü təbriki",
                    BodyTemplate = "Dəyərli müştərimiz, sizi ad günü münasibətilə {StoreDesc} adından təbrik edirik.",
                    IsEnabled = true
                }
            };
        }

        private static DcNotificationRecipientRule[] GetNotificationRecipientRules()
        {
            List<DcNotificationRecipientRule> rules = GetNotificationTypes()
                .Select((notificationType, index) => new DcNotificationRecipientRule
                {
                    NotificationRecipientRuleId = index + 1,
                    NotificationTypeCode = notificationType.NotificationTypeCode,
                    RoleCode = "Admin",
                    StoreCode = null,
                    IsEnabled = true
                })
                .ToList();

            rules.AddRange(new[]
            {
                CreateNotificationRecipientRule(1001, NotificationTypeCodes.ProductStockWarning, "PurchaseManager"),
                CreateNotificationRecipientRule(1002, NotificationTypeCodes.ProductOutOfStock, "PurchaseManager"),
                CreateNotificationRecipientRule(1003, NotificationTypeCodes.NegativeStock, "Warehouseman"),
                CreateNotificationRecipientRule(1004, NotificationTypeCodes.StockTransferPending, "Warehouseman"),
                CreateNotificationRecipientRule(1005, NotificationTypeCodes.StockTransferRejected, "Warehouseman"),
                CreateNotificationRecipientRule(1006, NotificationTypeCodes.InventoryDifference, "Warehouseman"),
                CreateNotificationRecipientRule(1101, NotificationTypeCodes.ProductStockWarning, "StoreManager", "MGZ01"),
                CreateNotificationRecipientRule(1102, NotificationTypeCodes.ProductOutOfStock, "StoreManager", "MGZ01"),
                CreateNotificationRecipientRule(1103, NotificationTypeCodes.ProductStockWarning, "Warehouseman", "MGZ01"),
                CreateNotificationRecipientRule(1104, NotificationTypeCodes.ProductOutOfStock, "Warehouseman", "MGZ01")
            });

            return rules.ToArray();
        }

        private static DcNotificationType CreateNotificationType(string code, string category, string desc, string severity, bool allowPopup, int displayOrder, bool isEnabled = true)
        {
            return new DcNotificationType
            {
                NotificationTypeCode = code,
                CategoryCode = category,
                NotificationTypeDesc = desc,
                DefaultSeverity = severity,
                AllowPopup = allowPopup,
                IsEnabled = isEnabled,
                DisplayOrder = displayOrder
            };
        }

        private static int GetDefaultNotificationThrottleMinutes(string notificationTypeCode)
        {
            if (notificationTypeCode == NotificationTypeCodes.CustomerBirthday
                || notificationTypeCode == NotificationTypeCodes.InstallmentDueSoon
                || notificationTypeCode == NotificationTypeCodes.InstallmentDueToday)
                return 1440;

            return 60;
        }

        private static string GetDefaultNotificationChannelCodes(DcNotificationType notificationType)
        {
            if (notificationType.NotificationTypeCode == NotificationTypeCodes.InstallmentDueSoon
                || notificationType.NotificationTypeCode == NotificationTypeCodes.InstallmentDueToday
                || notificationType.NotificationTypeCode == NotificationTypeCodes.InstallmentPaid
                || notificationType.NotificationTypeCode == NotificationTypeCodes.CreditClosed
                || notificationType.NotificationTypeCode == NotificationTypeCodes.ProductPurchase
                || notificationType.NotificationTypeCode == NotificationTypeCodes.CustomerBirthday)
                return NotificationChannels.InApp + "," + NotificationChannels.WhatsApp;

            return notificationType.AllowPopup
                ? NotificationChannels.InApp + "," + NotificationChannels.Popup
                : NotificationChannels.InApp;
        }

        private static DcNotificationRecipientRule CreateNotificationRecipientRule(int id, string notificationTypeCode, string roleCode, string? storeCode = null)
        {
            return new DcNotificationRecipientRule
            {
                NotificationRecipientRuleId = id,
                NotificationTypeCode = notificationTypeCode,
                RoleCode = roleCode,
                StoreCode = storeCode,
                IsEnabled = true
            };
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

        private static void ConfigurePaymentTypeMappings(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DcPaymentType>()
                .Property(x => x.PaymentTypeCode)
                .HasConversion<byte>()
                .HasColumnType("tinyint");
            modelBuilder.Entity<DcPaymentMethod>()
                .Property(x => x.PaymentTypeCode)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            modelBuilder.Entity<TrPaymentLine>()
                .Property(x => x.PaymentTypeCode)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            modelBuilder.Entity<DcCurrAcc>()
                .Property(x => x.CashRegPaymentTypeCode)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            modelBuilder.Entity<DcContactType>()
                .Property(x => x.Id)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            modelBuilder.Entity<DcCurrAccContactDetail>()
                .Property(x => x.ContactTypeId)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            modelBuilder.Entity<DcPaymentKind>()
                .Property(x => x.PaymentKindId)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            modelBuilder.Entity<TrPaymentHeader>()
                .Property(x => x.PaymentKindId)
                .HasConversion<byte>()
                .HasColumnType("tinyint");

            modelBuilder.Entity<TrCurrAccRelation>(entity =>
            {
                entity.HasOne(d => d.DcCurrAcc)
                    .WithMany(p => p.TrCurrAccRelations)
                    .HasForeignKey(d => d.CurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.RelatedDcCurrAcc)
                    .WithMany(p => p.RelatedTrCurrAccRelations)
                    .HasForeignKey(d => d.RelatedCurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.DcCurrAccRelationType)
                    .WithMany(p => p.TrCurrAccRelations)
                    .HasForeignKey(d => d.RelationTypeId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }

        private static void ConfigureAttendanceModel(ModelBuilder modelBuilder)
        {
            var schedule5DayId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var schedule6DayId = Guid.Parse("22222222-2222-2222-2222-222222222222");

            modelBuilder.Entity<DcWorkSchedule>().HasData(
                new DcWorkSchedule
                {
                    Id = schedule5DayId,
                    ScheduleCode = "WS-5DAY",
                    ScheduleName = "Standart 5 günlük (09:00 - 18:00)",
                    ScheduleType = WorkScheduleType.Standard5Days,
                    WeeklyHours = 40.00m,
                    IsActive = true,
                    Description = "Bazar ertəsi - Cümə 09:00 - 18:00, 13:00 - 14:00 nahar"
                },
                new DcWorkSchedule
                {
                    Id = schedule6DayId,
                    ScheduleCode = "WS-6DAY",
                    ScheduleName = "Standart 6 günlük (09:00 - 17:00)",
                    ScheduleType = WorkScheduleType.Standard6Days,
                    WeeklyHours = 48.00m,
                    IsActive = true,
                    Description = "Bazar ertəsi - Şənbə 09:00 - 17:00"
                }
            );

            // 5 Günlük Qrafik Günləri
            modelBuilder.Entity<DcWorkScheduleDay>().HasData(
                new DcWorkScheduleDay { Id = Guid.Parse("11111111-1111-1111-1111-000000000001"), WorkScheduleId = schedule5DayId, DayOfWeek = DayOfWeek.Monday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 480 },
                new DcWorkScheduleDay { Id = Guid.Parse("11111111-1111-1111-1111-000000000002"), WorkScheduleId = schedule5DayId, DayOfWeek = DayOfWeek.Tuesday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 480 },
                new DcWorkScheduleDay { Id = Guid.Parse("11111111-1111-1111-1111-000000000003"), WorkScheduleId = schedule5DayId, DayOfWeek = DayOfWeek.Wednesday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 480 },
                new DcWorkScheduleDay { Id = Guid.Parse("11111111-1111-1111-1111-000000000004"), WorkScheduleId = schedule5DayId, DayOfWeek = DayOfWeek.Thursday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 480 },
                new DcWorkScheduleDay { Id = Guid.Parse("11111111-1111-1111-1111-000000000005"), WorkScheduleId = schedule5DayId, DayOfWeek = DayOfWeek.Friday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(18, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 480 },
                new DcWorkScheduleDay { Id = Guid.Parse("11111111-1111-1111-1111-000000000006"), WorkScheduleId = schedule5DayId, DayOfWeek = DayOfWeek.Saturday, IsWorkDay = false, StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, BreakDurationMinutes = 0, PlannedWorkMinutes = 0 },
                new DcWorkScheduleDay { Id = Guid.Parse("11111111-1111-1111-1111-000000000000"), WorkScheduleId = schedule5DayId, DayOfWeek = DayOfWeek.Sunday, IsWorkDay = false, StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, BreakDurationMinutes = 0, PlannedWorkMinutes = 0 },

                // 6 Günlük Qrafik Günləri
                new DcWorkScheduleDay { Id = Guid.Parse("22222222-2222-2222-2222-000000000001"), WorkScheduleId = schedule6DayId, DayOfWeek = DayOfWeek.Monday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 420 },
                new DcWorkScheduleDay { Id = Guid.Parse("22222222-2222-2222-2222-000000000002"), WorkScheduleId = schedule6DayId, DayOfWeek = DayOfWeek.Tuesday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 420 },
                new DcWorkScheduleDay { Id = Guid.Parse("22222222-2222-2222-2222-000000000003"), WorkScheduleId = schedule6DayId, DayOfWeek = DayOfWeek.Wednesday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 420 },
                new DcWorkScheduleDay { Id = Guid.Parse("22222222-2222-2222-2222-000000000004"), WorkScheduleId = schedule6DayId, DayOfWeek = DayOfWeek.Thursday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 420 },
                new DcWorkScheduleDay { Id = Guid.Parse("22222222-2222-2222-2222-000000000005"), WorkScheduleId = schedule6DayId, DayOfWeek = DayOfWeek.Friday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 420 },
                new DcWorkScheduleDay { Id = Guid.Parse("22222222-2222-2222-2222-000000000006"), WorkScheduleId = schedule6DayId, DayOfWeek = DayOfWeek.Saturday, IsWorkDay = true, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(17, 0, 0), BreakStartTime = new TimeSpan(13, 0, 0), BreakEndTime = new TimeSpan(14, 0, 0), BreakDurationMinutes = 60, PlannedWorkMinutes = 420 },
                new DcWorkScheduleDay { Id = Guid.Parse("22222222-2222-2222-2222-000000000000"), WorkScheduleId = schedule6DayId, DayOfWeek = DayOfWeek.Sunday, IsWorkDay = false, StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, BreakDurationMinutes = 0, PlannedWorkMinutes = 0 }
            );

            // Məzuniyyət və İcazə Növləri
            modelBuilder.Entity<HrLeaveType>().HasData(
                new HrLeaveType { Id = Guid.Parse("33333333-3333-3333-3333-333333333331"), TypeCode = "AnnualLeave", TypeName = "Əsas Məzuniyyət", IsPaid = true, AffectAttendance = true, RequiresApproval = true, IsHourly = false, DefaultDaysPerYear = 21, IsActive = true },
                new HrLeaveType { Id = Guid.Parse("33333333-3333-3333-3333-333333333332"), TypeCode = "SickLeave", TypeName = "Xəstəlik Məzuniyyəti", IsPaid = true, AffectAttendance = true, RequiresApproval = true, IsHourly = false, DefaultDaysPerYear = 14, IsActive = true },
                new HrLeaveType { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), TypeCode = "UnpaidLeave", TypeName = "Ödənişsiz İcazə", IsPaid = false, AffectAttendance = true, RequiresApproval = true, IsHourly = false, DefaultDaysPerYear = 0, IsActive = true },
                new HrLeaveType { Id = Guid.Parse("33333333-3333-3333-3333-333333333334"), TypeCode = "PersonalPermission", TypeName = "Şəxsi İcazə (Saatlıq/Günlük)", IsPaid = false, AffectAttendance = true, RequiresApproval = true, IsHourly = true, DefaultDaysPerYear = 0, IsActive = true },
                new HrLeaveType { Id = Guid.Parse("33333333-3333-3333-3333-333333333335"), TypeCode = "BusinessTrip", TypeName = "Ezamiyyət", IsPaid = true, AffectAttendance = true, RequiresApproval = true, IsHourly = false, DefaultDaysPerYear = 0, IsActive = true },
                new HrLeaveType { Id = Guid.Parse("33333333-3333-3333-3333-333333333336"), TypeCode = "DayOff", TypeName = "İstirahət / Əvəzləmə Günü", IsPaid = true, AffectAttendance = true, RequiresApproval = true, IsHourly = false, DefaultDaysPerYear = 0, IsActive = true }
            );

            // Standart Davamiyyət Ayarları
            modelBuilder.Entity<DcAttendanceSetting>().HasData(
                new DcAttendanceSetting
                {
                    Id = 1,
                    AttendanceEnabled = true,
                    DefaultWorkScheduleId = schedule5DayId,
                    AttendanceMethod = AttendanceMethod.Both,
                    RequireApproval = false,
                    AllowManualEntry = true,
                    AllowAttendanceCorrection = true,
                    AutoCalculateAttendance = true,
                    AutoCloseDay = false,
                    DebounceMinutes = 2,
                    GracePeriodMinutes = 5,
                    LateCalculationMethod = LateCalculationMethod.Actual,
                    LateRoundingMethod = LateRoundingMethod.None,
                    AllowLateCorrection = true,
                    LateApprovalRequired = false,
                    EarlyExitGracePeriodMinutes = 5,
                    OvertimePolicy = OvertimePolicy.Auto,
                    MinOvertimeMinutes = 15,
                    OvertimeRoundingMinutes = 0,
                    NotifyHrOnLate = false,
                    NotifyManagerOnAbsence = false,
                    NotifyOnMissingCheckOut = false,
                    AutoFloatingRestDayEnabled = true,
                    MaxWeeklyRestDays = 1,
                    RequireDynamicQrCode = true,
                    RequireGpsGeofencing = true,
                    RequireDeviceLock = true
                }
            );

            // Foreign Key and Delete Behaviors
            modelBuilder.Entity<DcWorkScheduleDay>(entity =>
            {
                entity.HasOne(d => d.WorkSchedule)
                    .WithMany(p => p.Days)
                    .HasForeignKey(d => d.WorkScheduleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TrEmployeeWorkSchedule>(entity =>
            {
                entity.HasOne(d => d.DcCurrAcc)
                    .WithMany(p => p.TrEmployeeWorkSchedules)
                    .HasForeignKey(d => d.CurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.WorkSchedule)
                    .WithMany(p => p.EmployeeWorkSchedules)
                    .HasForeignKey(d => d.WorkScheduleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HrLeaveRequest>(entity =>
            {
                entity.HasOne(d => d.DcCurrAcc)
                    .WithMany(p => p.HrLeaveRequests)
                    .HasForeignKey(d => d.CurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.LeaveType)
                    .WithMany(p => p.LeaveRequests)
                    .HasForeignKey(d => d.LeaveTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HrLeaveRequestDay>(entity =>
            {
                entity.HasOne(d => d.LeaveRequest)
                    .WithMany(p => p.RequestDays)
                    .HasForeignKey(d => d.LeaveRequestId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<HrLeaveApproval>(entity =>
            {
                entity.HasOne(d => d.LeaveRequest)
                    .WithMany(p => p.Approvals)
                    .HasForeignKey(d => d.LeaveRequestId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.ApproverCurrAcc)
                    .WithMany()
                    .HasForeignKey(d => d.ApproverCurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HrEmployeeLeaveBalance>(entity =>
            {
                entity.HasOne(d => d.DcCurrAcc)
                    .WithMany(p => p.HrEmployeeLeaveBalances)
                    .HasForeignKey(d => d.CurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.LeaveType)
                    .WithMany(p => p.Balances)
                    .HasForeignKey(d => d.LeaveTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TrAttendanceLog>(entity =>
            {
                entity.HasOne(d => d.DcCurrAcc)
                    .WithMany(p => p.TrAttendanceLogs)
                    .HasForeignKey(d => d.CurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TrAttendance>(entity =>
            {
                entity.HasOne(d => d.DcCurrAcc)
                    .WithMany(p => p.TrAttendances)
                    .HasForeignKey(d => d.CurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.WorkSchedule)
                    .WithMany(p => p.Attendances)
                    .HasForeignKey(d => d.WorkScheduleId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(d => d.LeaveRequest)
                    .WithMany(p => p.Attendances)
                    .HasForeignKey(d => d.LeaveRequestId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<TrOvertimeRequest>(entity =>
            {
                entity.HasOne(d => d.DcCurrAcc)
                    .WithMany(p => p.TrOvertimeRequests)
                    .HasForeignKey(d => d.CurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.ApprovedByCurrAcc)
                    .WithMany()
                    .HasForeignKey(d => d.ApprovedByCurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TrMonthlyTimesheet>(entity =>
            {
                entity.HasOne(d => d.DcCurrAcc)
                    .WithMany(p => p.TrMonthlyTimesheets)
                    .HasForeignKey(d => d.CurrAccCode)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.PayrollPeriod)
                    .WithMany()
                    .HasForeignKey(d => d.PayrollPeriodId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
