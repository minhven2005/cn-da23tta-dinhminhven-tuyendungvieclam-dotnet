using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

public class YeuCauKienThuc
{
    public int ChiTietTuyenDungId { get; set; }
    public int KienThucId { get; set; }
    [StringLength(50)] public string? MucDoYeuCau { get; set; }
    public bool BatBuoc { get; set; }
}
