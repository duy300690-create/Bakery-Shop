using BakeryShop.Web.DichVu;
using BakeryShop.Web.Models.Enum;
using BakeryShop.Web.Models.ThucThe;
using BakeryShop.Web.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace BakeryShop.Web.Controllers;

public class DanhMucController : Controller
{
    private readonly DichVuSanPham _dichVuSanPham;

    public DanhMucController(DichVuSanPham dichVuSanPham)
    {
        _dichVuSanPham = dichVuSanPham;
    }

    [HttpGet("/danh-muc")]
    public IActionResult Index(
        string? loai,
        string? phanKhuc,
        string? nhom,
        string? tuKhoa,
        string? sapXep)
    {
        List<LoaiSanPham> danhSachLoai = _dichVuSanPham.LayTatCaLoai();
        List<PhanKhuc> danhSachPhanKhuc = _dichVuSanPham.LayTatCaPhanKhuc();

        NhomLocSanPham boLocNhom = BoChuyenDoiEnum.ChuyenSangNhomLoc(nhom);
        KieuSapXepSanPham kieuSapXep = BoChuyenDoiEnum.ChuyenSangKieuSapXep(sapXep);

        string tieuDeTrang = BoChuyenDoiEnum.LayTieuDeNhom(boLocNhom);
        if (string.IsNullOrWhiteSpace(loai) == false)
        {
            for (int i = 0; i < danhSachLoai.Count; i++)
            {
                if (danhSachLoai[i].DuongDan.Equals(loai, StringComparison.OrdinalIgnoreCase) == true)
                {
                    tieuDeTrang = danhSachLoai[i].TenLoai;
                    break;
                }
            }
        }
        else if (string.IsNullOrWhiteSpace(phanKhuc) == false)
        {
            for (int i = 0; i < danhSachPhanKhuc.Count; i++)
            {
                if (danhSachPhanKhuc[i].DuongDan.Equals(phanKhuc, StringComparison.OrdinalIgnoreCase) == true)
                {
                    tieuDeTrang = "Phân khúc " + danhSachPhanKhuc[i].TenPhanKhuc;
                    break;
                }
            }
        }

        DanhMucViewModel duLieu = new DanhMucViewModel
        {
            TieuDeTrang = tieuDeTrang,
            DuongDanLoaiDangChon = loai == null ? string.Empty : loai,
            DuongDanPhanKhucDangChon = phanKhuc == null ? string.Empty : phanKhuc,
            BoLocNhom = boLocNhom,
            TuKhoa = tuKhoa == null ? string.Empty : tuKhoa,
            SapXep = kieuSapXep,
            DanhSachLoai = danhSachLoai,
            DanhSachPhanKhuc = danhSachPhanKhuc,
            DanhSachSanPham = _dichVuSanPham.LocSanPham(loai, phanKhuc, boLocNhom, tuKhoa, kieuSapXep)
        };

        return View(duLieu);
    }
}
