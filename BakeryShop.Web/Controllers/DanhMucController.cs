using BakeryShop.Web.DichVu;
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

        string tieuDeTrang = "Tất cả bánh kẹo nhập khẩu Tết 2027";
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
        else if (nhom == "noi-bat")
        {
            tieuDeTrang = "Tuyển tập nổi bật Tết 2027";
        }
        else if (nhom == "hang-moi")
        {
            tieuDeTrang = "Hàng mới về mùa Xuân 2027";
        }
        else if (nhom == "loai-moi")
        {
            tieuDeTrang = "Dòng sản phẩm mới ra mắt";
        }
        else if (nhom == "ban-chay")
        {
            tieuDeTrang = "Sản phẩm bán chạy nhất";
        }
        else if (nhom == "khuyen-mai")
        {
            tieuDeTrang = "Ưu đãi đặc biệt mùa Tết";
        }

        DanhMucViewModel duLieu = new DanhMucViewModel
        {
            TieuDeTrang = tieuDeTrang,
            DuongDanLoaiDangChon = loai == null ? string.Empty : loai,
            DuongDanPhanKhucDangChon = phanKhuc == null ? string.Empty : phanKhuc,
            BoLocNhom = nhom == null ? string.Empty : nhom,
            TuKhoa = tuKhoa == null ? string.Empty : tuKhoa,
            SapXep = string.IsNullOrWhiteSpace(sapXep) == true ? "mac-dinh" : sapXep,
            DanhSachLoai = danhSachLoai,
            DanhSachPhanKhuc = danhSachPhanKhuc,
            DanhSachSanPham = _dichVuSanPham.LocSanPham(loai, phanKhuc, nhom, tuKhoa, sapXep)
        };

        return View(duLieu);
    }
}
