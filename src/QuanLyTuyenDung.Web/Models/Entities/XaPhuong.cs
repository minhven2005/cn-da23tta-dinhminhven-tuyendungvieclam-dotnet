using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

public class XaPhuong : DanhMucBase
{
    [StringLength(20)] public string? LoaiDonVi { get; set; }
    public int TinhThanhId { get; set; }
    public TinhThanh? TinhThanh { get; set; }
}
