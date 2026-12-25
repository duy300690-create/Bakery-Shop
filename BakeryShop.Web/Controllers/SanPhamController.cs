using BakeryShop.Web.DichVu;
using BakeryShop.Web.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BakeryShop.Web.Controllers;

public class SanPhamController : Controller
{
    private readonly DichVuSanPham _dichVuSanPham;

    public SanPhamController(DichVuSanPham dichVuSanPham)
    {
        _dichVuSanPham = dichVuSanPham;
    }

    [HttpGet("/san-pham/{duongDan}")]
    public IActionResult ChiTiet(string duongDan)
    {
        ChiTietSanPhamDto? chiTiet = _dichVuSanPham.LayChiTietTheoDuongDan(duongDan);
        if (chiTiet == null)
        {
            return NotFound();
        }

        return View(chiTiet);
    }
}
