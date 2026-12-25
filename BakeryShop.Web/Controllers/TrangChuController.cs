using System.Diagnostics;
using BakeryShop.Web.DichVu;
using BakeryShop.Web.Models;
using BakeryShop.Web.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace BakeryShop.Web.Controllers;

public class TrangChuController : Controller
{
    private readonly DichVuSanPham _dichVuSanPham;
    private readonly DichVuHopQua _dichVuHopQua;

    public TrangChuController(DichVuSanPham dichVuSanPham, DichVuHopQua dichVuHopQua)
    {
        _dichVuSanPham = dichVuSanPham;
        _dichVuHopQua = dichVuHopQua;
    }

    public IActionResult Index()
    {
        TrangChuViewModel duLieuTrang = new TrangChuViewModel
        {
            DanhSachNoiBat = _dichVuSanPham.LayDanhSachNoiBat(4),
            DanhSachHangMoi = _dichVuSanPham.LayDanhSachHangMoi(4),
            DanhSachLoaiMoi = _dichVuSanPham.LayDanhSachLoaiMoi(4),
            DanhSachBanChay = _dichVuSanPham.LayDanhSachBanChay(4),
            DanhSachComboMau = _dichVuHopQua.LayDanhSachComboMau(),
            DanhSachLoai = _dichVuSanPham.LayTatCaLoai()
        };

        return View(duLieuTrang);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Loi()
    {
        ErrorViewModel thongTinLoi = new ErrorViewModel
        {
            RequestId = Activity.Current == null ? HttpContext.TraceIdentifier : Activity.Current.Id
        };
        return View("Error", thongTinLoi);
    }
}
