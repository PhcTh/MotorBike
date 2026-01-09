using demo2.Data;
using demo2.Models;
using demo2.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace demo2.Controllers;

public class XuatHangController : Controller
{
    private readonly AppDbContext _db;
    public XuatHangController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var list = await _db.Hoadonbans
            .Include(x => x.ManvNavigation)
            .Include(x => x.MakhNavigation)
            .OrderByDescending(x => x.Ngayban)
            .ToListAsync();

        return View(list);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.NhanViens = await _db.Nhanviens.ToListAsync();
        ViewBag.KhachHangs = await _db.Khachhangs.ToListAsync();
        ViewBag.XeMays = await _db.Xemays.ToListAsync();
        ViewBag.PhuTungs = await _db.Phutungs.ToListAsync();

        var vm = new XuatHangCreateVm();
        vm.XeItems.Add(new XuatXeItemVm());
        vm.PtItems.Add(new XuatPtItemVm());
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(XuatHangCreateVm vm)
    {
        vm.XeItems = vm.XeItems.Where(x => !string.IsNullOrWhiteSpace(x.Maxe) && x.Soluong > 0).ToList();
        vm.PtItems = vm.PtItems.Where(x => !string.IsNullOrWhiteSpace(x.Mapt) && x.Soluong > 0).ToList();

        if (vm.XeItems.Count == 0 && vm.PtItems.Count == 0)
            ModelState.AddModelError("", "Phải có ít nhất 1 dòng xe hoặc phụ tùng.");

        if (!ModelState.IsValid)
        {
            ViewBag.NhanViens = await _db.Nhanviens.ToListAsync();
            ViewBag.KhachHangs = await _db.Khachhangs.ToListAsync();
            ViewBag.XeMays = await _db.Xemays.ToListAsync();
            ViewBag.PhuTungs = await _db.Phutungs.ToListAsync();
            return View(vm);
        }

        using var tx = await _db.Database.BeginTransactionAsync();

        try
        {
            var mahdb = $"HDB{DateTime.Now:yyyyMMddHHmmss}";
            var hdb = new Hoadonban
            {
                Mahdb = mahdb,
                Makh = vm.Makh,
                Manv = vm.Manv,
                Ngayban = DateTime.Now,
                Tongtien = 0
            };
            _db.Hoadonbans.Add(hdb);

            decimal tong = 0;

            // bán xe
            foreach (var it in vm.XeItems)
            {
                var xe = await _db.Xemays.FirstOrDefaultAsync(x => x.Maxe == it.Maxe);
                if (xe == null) throw new Exception($"Không tìm thấy xe: {it.Maxe}");
                if (xe.Soluong < it.Soluong) throw new Exception($"Xe {it.Maxe} không đủ tồn kho. Hiện có: {xe.Soluong}");

                var tt = it.Soluong * it.Dongiaban;
                tong += tt;

                _db.Cthdbxes.Add(new Cthdbxe
                {
                    Macthdb = $"BX{Guid.NewGuid():N}".Substring(0, 20),
                    Mahdb = mahdb,
                    Maxe = it.Maxe,
                    Soluong = it.Soluong,
                    Dongiaban = it.Dongiaban,
                    Thanhtien = tt
                });

                xe.Soluong -= it.Soluong;
            }

            // bán phụ tùng
            foreach (var it in vm.PtItems)
            {
                var pt = await _db.Phutungs.FirstOrDefaultAsync(x => x.Mapt == it.Mapt);
                if (pt == null) throw new Exception($"Không tìm thấy phụ tùng: {it.Mapt}");
                if (pt.Tonkho < it.Soluong) throw new Exception($"Phụ tùng {it.Mapt} không đủ tồn kho. Hiện có: {pt.Tonkho}");

                var tt = it.Soluong * it.Dongiaban;
                tong += tt;

                _db.Cthdbpts.Add(new Cthdbpt
                {
                    Macthdb = $"BP{Guid.NewGuid():N}".Substring(0, 20),
                    Mahdb = mahdb,
                    Mapt = it.Mapt,
                    Soluong = it.Soluong,
                    Dongiaban = it.Dongiaban,
                    Thanhtien = tt
                });

                pt.Tonkho -= it.Soluong;
            }

            hdb.Tongtien = tong;

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return RedirectToAction(nameof(Details), new { id = mahdb });
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            ModelState.AddModelError("", ex.Message);

            ViewBag.NhanViens = await _db.Nhanviens.ToListAsync();
            ViewBag.KhachHangs = await _db.Khachhangs.ToListAsync();
            ViewBag.XeMays = await _db.Xemays.ToListAsync();
            ViewBag.PhuTungs = await _db.Phutungs.ToListAsync();
            return View(vm);
        }
    }

    public async Task<IActionResult> Details(string id)
    {
        var hdb = await _db.Hoadonbans
            .Include(x => x.ManvNavigation)
            .Include(x => x.MakhNavigation)
            .FirstOrDefaultAsync(x => x.Mahdb == id);

        if (hdb == null) return NotFound();

        ViewBag.CtXe = await _db.Cthdbxes.Include(x => x.MaxeNavigation).Where(x => x.Mahdb == id).ToListAsync();
        ViewBag.CtPt = await _db.Cthdbpts.Include(x => x.MaptNavigation).Where(x => x.Mahdb == id).ToListAsync();

        return View(hdb);
    }
}
