using System.ComponentModel.DataAnnotations;

namespace QuanLyTuyenDung.Web.ViewModels;

public class YeuCauTuyenDungViewModel
{
    public int ChiTietId { get; set; }
    public int HoSoId { get; set; }
    public List<DongYeuCau> BangCap { get; set; } = [];
    public List<DongYeuCau> ChungChi { get; set; } = [];
    public List<DongYeuCau> KyNang { get; set; } = [];
    public List<DongYeuCau> KienThuc { get; set; } = [];
}

public class DongYeuCau
{
    public int Id { get; set; }
    public string? Ten { get; set; }
    public bool DaChon { get; set; }
    public bool BatBuoc { get; set; }
    [StringLength(100)] public string? ChuyenNganhYeuCau { get; set; }
    [Range(0, 999.99)] public decimal? DiemToiThieu { get; set; }
    [StringLength(50)] public string? MucDoThanhThao { get; set; }
    [Range(0, int.MaxValue)] public int? SoNamKinhNghiem { get; set; }
    [StringLength(50)] public string? MucDoYeuCau { get; set; }
}
