using BakeryShop.Web.DichVu;
using BakeryShop.Web.Models.Dto;
using BakeryShop.Web.Models.ThucThe;
using BakeryShop.Web.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace BakeryShop.Web.Controllers;

public class HopQuaController : Controller
{
    private readonly DichVuHopQua _dichVuHopQua;
    private readonly DichVuSanPham _dichVuSanPham;

    public HopQuaController(DichVuHopQua dichVuHopQua, DichVuSanPham dichVuSanPham)
    {
        _dichVuHopQua = dichVuHopQua;
        _dichVuSanPham = dichVuSanPham;
    }

    [HttpGet("/hop-qua")]
    public IActionResult Index(int? maVoHop)
    {
        List<VoHopQua> danhSachVoHop = _dichVuHopQua.LayDanhSachVoHop();
        int voHopChon = 1;
        if (maVoHop != null && maVoHop.Value > 0)
        {
            voHopChon = maVoHop.Value;
        }
        else if (danhSachVoHop.Count > 0)
        {
            voHopChon = danhSachVoHop[0].MaVoHop;
        }

        HopQuaViewModel duLieu = new HopQuaViewModel
        {
            DanhSachVoHop = danhSachVoHop,
            DanhSachSanPham = _dichVuSanPham.LayTatCaSanPhamDto(),
            DanhSachComboMau = _dichVuHopQua.LayDanhSachComboMau(),
            MaVoHopMacDinh = voHopChon,
            BieuMauDat = new YeuCauDatComboDto { MaVoHop = voHopChon }
        };

        return View(duLieu);
    }

    [HttpPost("/hop-qua/gui-yeu-cau")]
    [ValidateAntiForgeryToken]
    public IActionResult GuiYeuCau(YeuCauDatComboDto bieuMauDat)
    {
        List<VoHopQua> danhSachVoHop = _dichVuHopQua.LayDanhSachVoHop();
        KetQuaKiemTraComboDto ketQuaKiemTra = _dichVuHopQua.KiemTraHopQua(
            bieuMauDat.MaVoHop,
            bieuMauDat.DanhSachChonChuoi);

        HopQuaViewModel duLieu = new HopQuaViewModel
        {
            DanhSachVoHop = danhSachVoHop,
            DanhSachSanPham = _dichVuSanPham.LayTatCaSanPhamDto(),
            DanhSachComboMau = _dichVuHopQua.LayDanhSachComboMau(),
            MaVoHopMacDinh = bieuMauDat.MaVoHop,
            BieuMauDat = bieuMauDat,
            KetQuaKiemTra = ketQuaKiemTra
        };

        if (ModelState.IsValid == false)
        {
            duLieu.ThongBaoLoi = "Vui lòng điền đầy đủ họ tên và số điện thoại liên hệ.";
            return View("Index", duLieu);
        }

        if (ketQuaKiemTra.HopLe == false)
        {
            duLieu.ThongBaoLoi = ketQuaKiemTra.ThongBao;
            return View("Index", duLieu);
        }

        duLieu.DaGuiThanhCong = true;
        duLieu.MaDonTam = "TET27-HQ-" + DateTime.Now.ToString("MMddHHmmss");
        return View("Index", duLieu);
    }
}
