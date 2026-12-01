using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

public class NguoiLienHe
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string MaNLH { get; set; } = string.Empty;
    [Required, StringLength(50)] public string HoTenNLH { get; set; } = string.Empty;
    [StringLength(10)] public string? GioiTinh { get; set; }
    [StringLength(100)] public string? ChucVu { get; set; }
    [StringLength(100)] public string? PhongBan { get; set; }
    [Phone, StringLength(15)] public string? SDT { get; set; }
    [EmailAddress, StringLength(100)] public string? Email { get; set; }
    public bool LaLienHeChinh { get; set; }
    public int DoanhNghiepId { get; set; }
    public DoanhNghiep? DoanhNghiep { get; set; }
}
