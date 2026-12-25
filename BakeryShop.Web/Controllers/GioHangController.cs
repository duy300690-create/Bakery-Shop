using BakeryShop.Web.DichVu;
using BakeryShop.Web.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BakeryShop.Web.Controllers;

public class GioHangController : Controller
{
    private readonly DichVuHopQua _dichVuHopQua;
    private readonly DichVuSanPham _dichVuSanPham;

    public GioHangController(DichVuHopQua dichVuHopQua, DichVuSanPham dichVuSanPham)
    {
        _dichVuHopQua = dichVuHopQua;
        _dichVuSanPham = dichVuSanPham;
    }

    [HttpGet("/gio-hang")]
    public IActionResult Index()
    {
        ViewBag.DanhSachSanPham = _dichVuSanPham.LayTatCaSanPhamDto();
        return View(new YeuCauDatGioHangDto());
    }

    [HttpPost("/gio-hang/gui-don")]
    [ValidateAntiForgeryToken]
    public IActionResult GuiDon(YeuCauDatGioHangDto bieuMau)
    {
        List<SanPhamDto> tatCaSanPham = _dichVuSanPham.LayTatCaSanPhamDto();
        ViewBag.DanhSachSanPham = tatCaSanPham;

        if (ModelState.IsValid == false)
        {
            ViewBag.ThongBaoLoi = "Vui lòng nhập đầy đủ họ tên và số điện thoại để xác nhận yêu cầu.";
            return View("Index", bieuMau);
        }

        Dictionary<int, int> banDoGioHang = _dichVuHopQua.PhanTichDanhSachChon(bieuMau.DanhSachGioHangChuoi);
        if (banDoGioHang.Count == 0)
        {
            ViewBag.ThongBaoLoi = "Giỏ hàng của bạn đang trống. Vui lòng chọn sản phẩm trước khi gửi đơn.";
            return View("Index", bieuMau);
        }

        List<MucComboDto> danhSachMuc = new List<MucComboDto>();
        decimal tongTien = 0;

        foreach (KeyValuePair<int, int> cap in banDoGioHang)
        {
            SanPhamDto? timThay = null;
            for (int i = 0; i < tatCaSanPham.Count; i++)
            {
                if (tatCaSanPham[i].MaSanPham == cap.Key)
                {
                    timThay = tatCaSanPham[i];
                    break;
                }
            }

            if (timThay == null)
            {
                continue;
            }

            decimal thanhTien = timThay.GiaBanCuoi * cap.Value;
            tongTien = tongTien + thanhTien;
            danhSachMuc.Add(new MucComboDto
            {
                MaSanPham = timThay.MaSanPham,
                TenSanPham = timThay.TenSanPham,
                SoLuong = cap.Value,
                TrongLuongGram = timThay.TrongLuongGram * cap.Value,
                DonGia = timThay.GiaBanCuoi,
                ThanhTien = thanhTien
            });
        }

        if (danhSachMuc.Count == 0)
        {
            ViewBag.ThongBaoLoi = "Không tìm thấy sản phẩm hợp lệ trong giỏ hàng.";
            return View("Index", bieuMau);
        }

        ViewBag.DaGuiThanhCong = true;
        ViewBag.MaDonTam = "TET27-GH-" + DateTime.Now.ToString("MMddHHmmss");
        ViewBag.DanhSachMucDaDat = danhSachMuc;
        ViewBag.TongTienDaDat = tongTien;
        return View("Index", bieuMau);
    }
}
