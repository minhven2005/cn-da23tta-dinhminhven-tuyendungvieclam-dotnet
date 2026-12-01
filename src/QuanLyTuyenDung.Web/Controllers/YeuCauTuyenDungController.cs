using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyTuyenDung.Web.Data;
using QuanLyTuyenDung.Web.Models.Entities;
using QuanLyTuyenDung.Web.ViewModels;

namespace QuanLyTuyenDung.Web.Controllers;

public class YeuCauTuyenDungController(AppDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var chiTiet = await db.ChiTietTuyenDungs.FindAsync(id);
        if (chiTiet is null)
            return NotFound();

        var model = new YeuCauTuyenDungViewModel { ChiTietId = id, HoSoId = chiTiet.HoSoTuyenDungId };
        await NapDanhMuc(model, true);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, YeuCauTuyenDungViewModel model)
    {
        var chiTiet = await db.ChiTietTuyenDungs.FindAsync(id);
        if (chiTiet is null || id != model.ChiTietId)
            return NotFound();

        model.HoSoId = chiTiet.HoSoTuyenDungId;
        await NapDanhMuc(model, false);
        if (!ModelState.IsValid)
            return View(model);

        await CapNhat(model.BangCap, db.Set<YeuCauBangCap>().Where(x => x.ChiTietTuyenDungId == id),
            x => x.BangCapId, ma => new YeuCauBangCap { ChiTietTuyenDungId = id, BangCapId = ma },
            (x, dong) =>
            {
                x.BatBuoc = dong.BatBuoc;
                x.ChuyenNganhYeuCau = dong.ChuyenNganhYeuCau;
            });
        await CapNhat(model.ChungChi, db.Set<YeuCauChungChi>().Where(x => x.ChiTietTuyenDungId == id),
            x => x.ChungChiId, ma => new YeuCauChungChi { ChiTietTuyenDungId = id, ChungChiId = ma },
            (x, dong) =>
            {
                x.BatBuoc = dong.BatBuoc;
                x.DiemToiThieu = dong.DiemToiThieu;
            });
        await CapNhat(model.KyNang, db.Set<YeuCauKyNang>().Where(x => x.ChiTietTuyenDungId == id),
            x => x.KyNangId, ma => new YeuCauKyNang { ChiTietTuyenDungId = id, KyNangId = ma },
            (x, dong) =>
            {
                x.BatBuoc = dong.BatBuoc;
                x.MucDoThanhThao = dong.MucDoThanhThao;
                x.SoNamKinhNghiem = dong.SoNamKinhNghiem;
            });
        await CapNhat(model.KienThuc, db.Set<YeuCauKienThuc>().Where(x => x.ChiTietTuyenDungId == id),
            x => x.KienThucId, ma => new YeuCauKienThuc { ChiTietTuyenDungId = id, KienThucId = ma },
            (x, dong) =>
            {
                x.BatBuoc = dong.BatBuoc;
                x.MucDoYeuCau = dong.MucDoYeuCau;
            });
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "HoSoTuyenDung", new { id = model.HoSoId });
    }

    private async Task NapDanhMuc(YeuCauTuyenDungViewModel model, bool docTuCoSoDuLieu)
    {
        var id = model.ChiTietId;
        model.BangCap = await NapDong(db.BangCaps, docTuCoSoDuLieu
            ? await db.Set<YeuCauBangCap>().Where(x => x.ChiTietTuyenDungId == id)
                .Select(x => new DongYeuCau
                {
                    Id = x.BangCapId,
                    DaChon = true,
                    BatBuoc = x.BatBuoc,
                    ChuyenNganhYeuCau = x.ChuyenNganhYeuCau,
                }).ToListAsync()
            : model.BangCap, docTuCoSoDuLieu);
        model.ChungChi = await NapDong(db.ChungChis, docTuCoSoDuLieu
            ? await db.Set<YeuCauChungChi>().Where(x => x.ChiTietTuyenDungId == id)
                .Select(x => new DongYeuCau
                {
                    Id = x.ChungChiId,
                    DaChon = true,
                    BatBuoc = x.BatBuoc,
                    DiemToiThieu = x.DiemToiThieu,
                }).ToListAsync()
            : model.ChungChi, docTuCoSoDuLieu);
        model.KyNang = await NapDong(db.KyNangs, docTuCoSoDuLieu
            ? await db.Set<YeuCauKyNang>().Where(x => x.ChiTietTuyenDungId == id)
                .Select(x => new DongYeuCau
                {
                    Id = x.KyNangId,
                    DaChon = true,
                    BatBuoc = x.BatBuoc,
                    MucDoThanhThao = x.MucDoThanhThao,
                    SoNamKinhNghiem = x.SoNamKinhNghiem,
                }).ToListAsync()
            : model.KyNang, docTuCoSoDuLieu);
        model.KienThuc = await NapDong(db.KienThucs, docTuCoSoDuLieu
            ? await db.Set<YeuCauKienThuc>().Where(x => x.ChiTietTuyenDungId == id)
                .Select(x => new DongYeuCau
                {
                    Id = x.KienThucId,
                    DaChon = true,
                    BatBuoc = x.BatBuoc,
                    MucDoYeuCau = x.MucDoYeuCau,
                }).ToListAsync()
            : model.KienThuc, docTuCoSoDuLieu);
    }

    private async Task<List<DongYeuCau>> NapDong<T>(
        DbSet<T> danhMuc, List<DongYeuCau> daChon, bool docTuCoSoDuLieu) where T : DanhMucBase
    {
        var theoId = daChon.GroupBy(x => x.Id).ToDictionary(x => x.Key, x => x.First());
        var items = await danhMuc.AsNoTracking().OrderBy(x => x.Ten).ToListAsync();
        if (docTuCoSoDuLieu)
            return items.Select(x => GanTen(theoId.GetValueOrDefault(x.Id) ?? new DongYeuCau { Id = x.Id }, x.Ten)).ToList();

        var tenTheoId = items.ToDictionary(x => x.Id, x => x.Ten);
        foreach (var dong in daChon)
        {
            dong.Ten = tenTheoId.GetValueOrDefault(dong.Id);
            if (dong.Ten is null)
                ModelState.AddModelError(string.Empty, "Một mục yêu cầu không còn trong danh mục.");
        }
        if (theoId.Count != daChon.Count)
            ModelState.AddModelError(string.Empty, "Danh sách yêu cầu chứa mục trùng lặp.");

        return daChon;
    }

    private static DongYeuCau GanTen(DongYeuCau dong, string ten)
    {
        dong.Ten = ten;
        return dong;
    }

    private async Task CapNhat<T>(List<DongYeuCau> cacDong, IQueryable<T> query,
        Func<T, int> layMa, Func<int, T> tao, Action<T, DongYeuCau> ganThuocTinh) where T : class
    {
        var hienTai = (await query.ToListAsync()).ToDictionary(layMa);
        var duocChon = cacDong.Where(x => x.DaChon).ToDictionary(x => x.Id);
        db.RemoveRange(hienTai.Where(x => !duocChon.ContainsKey(x.Key)).Select(x => x.Value));
        foreach (var dong in duocChon.Values)
        {
            if (!hienTai.TryGetValue(dong.Id, out var entity))
            {
                entity = tao(dong.Id);
                db.Add(entity);
            }
            ganThuocTinh(entity, dong);
        }
    }
}
