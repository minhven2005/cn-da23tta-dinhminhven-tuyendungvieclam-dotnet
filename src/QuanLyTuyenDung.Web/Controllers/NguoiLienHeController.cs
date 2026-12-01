using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyTuyenDung.Web.Data;
using QuanLyTuyenDung.Web.Models.Entities;

namespace QuanLyTuyenDung.Web.Controllers;

public class NguoiLienHeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Form(int doanhNghiepId, int? id)
    {
        if (!await db.DoanhNghieps.AnyAsync(x => x.Id == doanhNghiepId))
            return NotFound();

        if (id is null)
            return View(new NguoiLienHe { DoanhNghiepId = doanhNghiepId });

        var item = await db.NguoiLienHes.FirstOrDefaultAsync(x => x.Id == id && x.DoanhNghiepId == doanhNghiepId);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Luu([Bind("Id,DoanhNghiepId,MaNLH,HoTenNLH,GioiTinh,ChucVu,PhongBan,SDT,Email,LaLienHeChinh")] NguoiLienHe item)
    {
        if (!await db.DoanhNghieps.AnyAsync(x => x.Id == item.DoanhNghiepId))
            return NotFound();

        if (await db.NguoiLienHes.AnyAsync(x => x.MaNLH == item.MaNLH && x.Id != item.Id))
            ModelState.AddModelError(nameof(item.MaNLH), "Mã người liên hệ đã tồn tại.");

        if (!ModelState.IsValid)
            return View("Form", item);

        if (item.Id == 0)
            db.NguoiLienHes.Add(item);
        else
        {
            var current = await db.NguoiLienHes.FirstOrDefaultAsync(x => x.Id == item.Id && x.DoanhNghiepId == item.DoanhNghiepId);
            if (current is null)
                return NotFound();

            db.Entry(current).CurrentValues.SetValues(item);
        }

        await db.SaveChangesAsync();
        return RedirectToAction("Details", "DoanhNghiep", new { id = item.DoanhNghiepId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Xoa(int id)
    {
        var item = await db.NguoiLienHes.FindAsync(id);
        if (item is null)
            return NotFound();

        db.NguoiLienHes.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction("Details", "DoanhNghiep", new { id = item.DoanhNghiepId });
    }
}
