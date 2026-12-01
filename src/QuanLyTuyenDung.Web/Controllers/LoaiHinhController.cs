using QuanLyTuyenDung.Web.Controllers.Base;
using QuanLyTuyenDung.Web.Data;
using QuanLyTuyenDung.Web.Models.Entities;

namespace QuanLyTuyenDung.Web.Controllers;

public class LoaiHinhController(AppDbContext db) : DanhMucController<LoaiHinh>(db)
{
    protected override string TieuDe => "Loại hình doanh nghiệp";
    protected override string BieuTuong => "fa-list-ul";
}
