using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

public class YeuCauBangCap
{
    public int ChiTietTuyenDungId { get; set; }
    public int BangCapId { get; set; }
    public BangCap? BangCap { get; set; }
    [StringLength(100)] public string? ChuyenNganhYeuCau { get; set; }
    public bool BatBuoc { get; set; }
}
