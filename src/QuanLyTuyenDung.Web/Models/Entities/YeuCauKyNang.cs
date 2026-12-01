using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.Models.Entities;

public class YeuCauKyNang
{
    public int ChiTietTuyenDungId { get; set; }
    public int KyNangId { get; set; }
    [StringLength(50)] public string? MucDoThanhThao { get; set; }
    public int? SoNamKinhNghiem { get; set; }
    public bool BatBuoc { get; set; }
}
