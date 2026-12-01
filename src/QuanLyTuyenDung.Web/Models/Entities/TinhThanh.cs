using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

public class TinhThanh : DanhMucBase
{
    [StringLength(30)] public string? CapHanhChinh { get; set; }
}
