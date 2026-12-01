using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

/// <summary>Danh mục: Yêu cầu kiến thức.</summary>
public class KienThuc : DanhMucBase
{

    [StringLength(100)] public string? LinhVuc { get; set; }
}
