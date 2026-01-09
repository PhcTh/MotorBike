using demo2.Data;
using demo2.Models;
using demo2.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace demo2.Controllers;

public class NhapHangController : Controller
{
    private readonly AppDbContext _db;
    public NhapHangController(AppDbContext db) => _db = db;

    // Danh sách hóa đơn nhập
    public async Task<IActionResult> Index()
    {
        var list = await _db.Hoadonnhaps
            .Include(x => x.ManvNavigation)
            .OrderByDescending(x => x.Ngaynhap)
            .ToListAsync();

        return View(list);
    }

    // Form tạo
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.NhanViens = await _db.Nhanviens.ToListAsync();
        ViewBag.XeMays = await _db.Xemays.ToListAsync();
        ViewBag.PhuTungs = await _db.Phutungs.ToListAsync();

        var vm = new NhapHangCreateVm();
        vm.XeItems.Add(new NhapXeItemVm());
        vm.PtItems.Add(new NhapPtItemVm());
        return View(vm);
    }

    // Lưu
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(NhapHangCreateVm vm)
    {
        // lọc dòng rỗng
        vm.XeItems = vm.XeItems.Where(x => !string.IsNullOrWhiteSpace(x.Maxe) && x.Soluong > 0).ToList();
        vm.PtItems = vm.PtItems.Where(x => !string.IsNullOrWhiteSpace(x.Mapt) && x.Soluong > 0).ToList();

        if (vm.XeItems.Count == 0 && vm.PtItems.Count == 0)
            ModelState.AddModelError("", "Phải có ít nhất 1 dòng xe hoặc phụ tùng.");

        if (!ModelState.IsValid)
        {
            ViewBag.NhanViens = await _db.Nhanviens.ToListAsync();
            ViewBag.XeMays = await _db.Xemays.ToListAsync();
            ViewBag.PhuTungs = await _db.Phutungs.ToListAsync();
            return View(vm);
        }

        using var tx = await _db.Database.BeginTransactionAsync();

        try
        {
            var mahdn = $"HDN{DateTime.Now:yyyyMMddHHmmss}";

            var hdn = new Hoadonnhap
            {
                Mahdn = mahdn,
                Manv = vm.Manv,
                Ngaynhap = DateTime.Now,
                Loainhap = vm.Loainhap,
                Ghichu = vm.Ghichu,
                Tongtien = 0
            };

            _db.Hoadonnhaps.Add(hdn);

            decimal tong = 0;

            // nhập xe
            foreach (var it in vm.XeItems)
            {
                var xe = await _db.Xemays.FirstOrDefaultAsync(x => x.Maxe == it.Maxe);
                if (xe == null) throw new Exception($"Không tìm thấy xe: {it.Maxe}");

                var tt = it.Soluong * it.Dongianhap;
                tong += tt;

                _db.Cthdnxes.Add(new Cthdnxe
                {
                    Macthdn = $"NX{Guid.NewGuid():N}".Substring(0, 20),
                    Mahdn = mahdn,
                    Maxe = it.Maxe,
                    Soluong = it.Soluong,
                    Dongianhap = it.Dongianhap,
                    Thanhtien = tt
                });

                // cập nhật tồn kho xe
                xe.Soluong += it.Soluong;
            }

            // nhập phụ tùng
            foreach (var it in vm.PtItems)
            {
                var pt = await _db.Phutungs.FirstOrDefaultAsync(x => x.Mapt == it.Mapt);
                if (pt == null) throw new Exception($"Không tìm thấy phụ tùng: {it.Mapt}");

                var tt = it.Soluong * it.Dongianhap;
                tong += tt;

                _db.Cthdnpts.Add(new Cthdnpt
                {
                    Macthdn = $"NP{Guid.NewGuid():N}".Substring(0, 20),
                    Mahdn = mahdn,
                    Mapt = it.Mapt,
                    Soluong = it.Soluong,
                    Dongianhap = it.Dongianhap,
                    Thanhtien = tt
                });

                // cập nhật tồn kho phụ tùng
                pt.Tonkho += it.Soluong;
                // tùy bạn: cập nhật giá nhập mới nhất
                pt.Gianhap = it.Dongianhap;
            }

            hdn.Tongtien = tong;

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return RedirectToAction(nameof(Details), new { id = mahdn });
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            ModelState.AddModelError("", ex.Message);

            ViewBag.NhanViens = await _db.Nhanviens.ToListAsync();
            ViewBag.XeMays = await _db.Xemays.ToListAsync();
            ViewBag.PhuTungs = await _db.Phutungs.ToListAsync();
            return View(vm);
        }
    }

    public async Task<IActionResult> Details(string id)
    {
        var hdn = await _db.Hoadonnhaps
            .Include(x => x.ManvNavigation)
            .FirstOrDefaultAsync(x => x.Mahdn == id);

        if (hdn == null) return NotFound();

        ViewBag.CtXe = await _db.Cthdnxes.Include(x => x.MaxeNavigation).Where(x => x.Mahdn == id).ToListAsync();
        ViewBag.CtPt = await _db.Cthdnpts.Include(x => x.MaptNavigation).Where(x => x.Mahdn == id).ToListAsync();

        return View(hdn);
    }
}
