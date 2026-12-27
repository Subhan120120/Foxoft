using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;
using Foxoft.Properties;
using Microsoft.EntityFrameworkCore;

namespace Foxoft.Models.Entity.Report
{
    [Index(nameof(UserName))]
    [Display(Name = nameof(Resources.Entity_ReportCustomization), ResourceType = typeof(Resources))]
    public partial class TrReportCustomization : BaseEntity
    {
        [Key]
        [Display(Name = nameof(Resources.Entity_ReportCustomization_Id), ResourceType = typeof(Resources))]
        public int ReportCustomizationId { get; set; }

        [Display(Name = nameof(Resources.Entity_ReportCustomization_Desc), ResourceType = typeof(Resources))]
        public string ReportCustomizationDesc { get; set; }

        [ForeignKey(nameof(DcReport))]
        [Display(Name = nameof(Resources.Entity_ReportCustomization_ReportId), ResourceType = typeof(Resources))]
        public int ReportId { get; set; }

        [Display(Name = nameof(Resources.Entity_ReportCustomization_DesignFileName), ResourceType = typeof(Resources))]
        public string? ReportDesignFileName { get; set; }

        [Display(Name = nameof(Resources.Entity_ReportCustomization_Filter), ResourceType = typeof(Resources))]
        public string? ReportFilter { get; set; }

        [StringLength(30)]
        [Display(Name = nameof(Resources.Entity_User_UserName), ResourceType = typeof(Resources))]
        public string UserName { get; set; } = null!;

        [DeleteBehavior(DeleteBehavior.Cascade)]
        public virtual DcReport DcReport { get; set; }
    }
}
