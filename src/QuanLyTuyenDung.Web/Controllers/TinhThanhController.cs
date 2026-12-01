using QuanLyTuyenDung.Web.Controllers.Base;
using QuanLyTuyenDung.Web.Data;
using QuanLyTuyenDung.Web.Models.Entities;

namespace QuanLyTuyenDung.Web.Controllers;

public class TinhThanhController(AppDbContext db) : DanhMucController<TinhThanh>(db)
{
    protected override string TieuDe => "Tỉnh/thành";
    protected override string BieuTuong => "fa-list-ul";
}
