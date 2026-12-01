using Microsoft.EntityFrameworkCore;

namespace QuanLyTuyenDung.Web.Models.Entities;

public class YeuCauChungChi
{
    public int ChiTietTuyenDungId { get; set; }
    public int ChungChiId { get; set; }
    [Precision(5, 2)] public decimal? DiemToiThieu { get; set; }
    public bool BatBuoc { get; set; }
}
