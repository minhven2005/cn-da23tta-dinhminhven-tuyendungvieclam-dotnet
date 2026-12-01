using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

/// <summary>Danh mục: Yêu cầu kỹ năng.</summary>
public class KyNang : DanhMucBase
{

    [StringLength(50)] public string? LoaiKyNang { get; set; }
}
