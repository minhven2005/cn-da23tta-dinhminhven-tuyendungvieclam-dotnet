using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

/// <summary>Danh mục: Vị trí tuyển dụng.</summary>
public class ViTriTuyenDung : DanhMucBase
{

    [StringLength(50)] public string? CapBac { get; set; }
    public int? NganhNgheId { get; set; }
    public NganhNghe? NganhNghe { get; set; }
}
