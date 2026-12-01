using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

/// <summary>Danh mục: Chứng chỉ.</summary>
public class ChungChi : DanhMucBase
{

    [StringLength(100)] public string? ToChucCap { get; set; }
}
