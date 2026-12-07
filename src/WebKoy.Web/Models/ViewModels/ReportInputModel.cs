using System.ComponentModel.DataAnnotations;
using WebKoy.Model.Enums;

namespace WebKoy.Web.Models.ViewModels;

public class ReportInputModel
{
    public ReportReason Reason { get; set; }

    [StringLength(2000)]
    public string? Details { get; set; }
}
