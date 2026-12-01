using QuanLyTuyenDung.Web.Controllers.Base;
using QuanLyTuyenDung.Web.Data;
using QuanLyTuyenDung.Web.Models.Entities;

namespace QuanLyTuyenDung.Web.Controllers;

public class XaPhuongController(AppDbContext db) : DanhMucController<XaPhuong>(db)
{
    protected override string TieuDe => "Xã/phường";
    protected override string BieuTuong => "fa-map-location-dot";
}
