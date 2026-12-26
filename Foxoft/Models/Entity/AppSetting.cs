using Foxoft.Properties;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Foxoft.Models
{
    public partial class AppSetting
    {

        [Key]
        public int Id { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_GridViewLayout), ResourceType = typeof(Resources))]
        public string? GridViewLayout { get; set; }

        [DefaultValueSql("10")]
        [Column(TypeName = "decimal(4,1)")]
        [Display(Name = nameof(Resources.Entity_AppSetting_AppFontSize), ResourceType = typeof(Resources))]
        public decimal AppFontSize { get; set; } = 10M;

        [Display(Name = nameof(Resources.Entity_AppSetting_AutoPrint), ResourceType = typeof(Resources))]
        public bool AutoPrint { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_PrintCount), ResourceType = typeof(Resources))]
        public int PrintCount { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_PrintDesignPath), ResourceType = typeof(Resources))]
        public string? PrintDesignPath { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_LocalCurrencyCode), ResourceType = typeof(Resources))]
        public string? LocalCurrencyCode { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_WhatsappChromeProfileName), ResourceType = typeof(Resources))]
        public string? WhatsappChromeProfileName { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_License), ResourceType = typeof(Resources))]
        public string? License { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_DueDate), ResourceType = typeof(Resources))]
        public string? DueDate { get; set; }  // lazimsiz prop, silinecek

        [DefaultValueSql("0")]
        [Display(Name = nameof(Resources.Entity_AppSetting_UsePriceList), ResourceType = typeof(Resources))]
        public bool UsePriceList { get; set; }

        [DefaultValueSql("0")]
        [Display(Name = nameof(Resources.Entity_AppSetting_AutoSave), ResourceType = typeof(Resources))]
        public bool AutoSave { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_InvoiceEditGraceDays), ResourceType = typeof(Resources))]
        public int? InvoiceEditGraceDays { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_PaymentEditGraceDays), ResourceType = typeof(Resources))]
        public int? PaymentEditGraceDays { get; set; }

        public int? InstallmentReminderDaysBefore { get; set; } = 2;

        [ForeignKey("DcUnitOfMeasure")]
        [Display(Name = nameof(Resources.Entity_AppSetting_DefaultUnitOfMeasureId), ResourceType = typeof(Resources))]
        public int DefaultUnitOfMeasureId { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_UseScales), ResourceType = typeof(Resources))]
        public bool UseScales { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_UseBarcode), ResourceType = typeof(Resources))]
        public bool UseBarcode { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_UseCampaign), ResourceType = typeof(Resources))]
        public bool UseCampaign { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_POSShowQuantityDialog), ResourceType = typeof(Resources))]
        public bool POSShowQuantityDialog { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_POSShowSalesmanDialog), ResourceType = typeof(Resources))]
        public bool POSShowSalesmanCodeDialog { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_POSFindProductBy), ResourceType = typeof(Resources))]
        public string? POSFindProductBy { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_POSMergeSameProducts), ResourceType = typeof(Resources))]
        public bool POSMergeSameProducts { get; set; }

        [DefaultValueSql("0")]
        [Display(Name = nameof(Resources.Entity_AppSetting_ProductsFormKeepActive), ResourceType = typeof(Resources))]
        public bool ProductsFormKeepActive { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_OverpaymentMode), ResourceType = typeof(Resources))]
        public OverpaymentMode OverpaymentMode { get; set; } = OverpaymentMode.AskEachTime;


        [DefaultValueSql("1")]
        [Display(Name = nameof(Resources.Entity_AppSetting_UseWhatsApp), ResourceType = typeof(Resources))]
        public bool UseWhatsApp { get; set; } = false;

        [DefaultValueSql("0")]
        [Display(Name = "WhatsApp Provider")]
        public WhatsAppProvider WhatsAppProvider { get; set; } = WhatsAppProvider.Chrome;

        [DefaultValueSql("0")]
        [Display(Name = "Stok Xəbərdarlığı")]
        public bool NotifyBalanceWarningLevel { get; set; }

        [DefaultValueSql("0")]
        [Display(Name = "Qaytarılan Formu Kilidlə")]
        public bool LockReturnDocument { get; set; }

        [DefaultValueSql("1")]
        [Display(Name = nameof(Resources.Entity_AppSetting_TransferAutoApprove), ResourceType = typeof(Resources))]
        public bool TransferAutoApprove { get; set; } = true;

        [DefaultValueSql("1")]
        [Display(Name = nameof(Resources.Entity_AppSetting_UseLoyalty), ResourceType = typeof(Resources))]
        public bool UseLoyalty { get; set; } = false;

        [DefaultValueSql("1")]
        [Display(Name = nameof(Resources.Entity_AppSetting_UseInvoiceExpenses), ResourceType = typeof(Resources))]
        public bool UseInvoiceExpenses { get; set; } = false;

        [DefaultValueSql("0")]
        [Display(Name = nameof(Resources.Entity_AppSetting_ShowInvoiceLineNumbers), ResourceType = typeof(Resources))]
        public bool ShowInvoiceLineNumbers { get; set; }

        [DefaultValueSql("1")]
        [Display(Name = nameof(Resources.Entity_AppSetting_AutoSendUnsentMessages), ResourceType = typeof(Resources))]
        public bool AutoSendUnsentMessages { get; set; } = true;

        [DefaultValueSql("30")]
        [Display(Name = nameof(Resources.Entity_AppSetting_AutoSendIntervalSeconds), ResourceType = typeof(Resources))]
        public int AutoSendIntervalSeconds { get; set; } = 30;

        [DefaultValueSql("5")]
        [Display(Name = nameof(Resources.Entity_AppSetting_AutoSendMaxRetries), ResourceType = typeof(Resources))]
        public int AutoSendMaxRetries { get; set; } = 5;

        [DefaultValueSql("1")]
        [Display(Name = nameof(Resources.Entity_AppSetting_AutoBackupEnabled), ResourceType = typeof(Resources))]
        public bool AutoBackupEnabled { get; set; } = true;

        [Display(Name = nameof(Resources.Entity_AppSetting_RarExePath), ResourceType = typeof(Resources))]
        public string? RarExePath { get; set; }

        [DefaultValueSql("0")]
        [Display(Name = nameof(Resources.Entity_AppSetting_AutoCreateGoogleContact), ResourceType = typeof(Resources))]
        public bool AutoCreateGoogleContact { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        [Display(Name = nameof(Resources.Entity_AppSetting_GoogleToken), ResourceType = typeof(Resources))]
        public string? GoogleToken { get; set; }

        [Column(TypeName = "nvarchar(max)")]
        [Display(Name = nameof(Resources.Entity_AppSetting_OpenAIApiKey), ResourceType = typeof(Resources))]
        public string? OpenAIApiKey { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        [Display(Name = nameof(Resources.Entity_AppSetting_OpenAIModel), ResourceType = typeof(Resources))]
        public string? OpenAIModel { get; set; } = "gpt-4o";

        [Column(TypeName = "nvarchar(10)")]
        [Display(Name = nameof(Resources.Entity_AppSetting_NumberDecimalSeparator), ResourceType = typeof(Resources))]
        public string? NumberDecimalSeparator { get; set; }

        [Column(TypeName = "nvarchar(10)")]
        [Display(Name = nameof(Resources.Entity_AppSetting_NumberGroupSeparator), ResourceType = typeof(Resources))]
        public string? NumberGroupSeparator { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_AmountDecimalDigits), ResourceType = typeof(Resources))]
        public int? NumberDecimalDigits { get; set; }

        [Display(Name = nameof(Resources.Entity_AppSetting_QuantityDecimalDigits), ResourceType = typeof(Resources))]
        public int? QuantityDecimalDigits { get; set; }



        [ForeignKey("LocalCurrencyCode")]
        public virtual DcCurrency DcCurrency { get; set; }

        [ForeignKey("DefaultUnitOfMeasureId")]
        public virtual DcUnitOfMeasure DcUnitOfMeasure { get; set; }


    }
}
