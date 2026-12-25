using BakeryShop.Web.Models.Dto;
using BakeryShop.Web.Models.Enum;
using BakeryShop.Web.Models.ThucThe;

namespace BakeryShop.Web.Models.ViewModel;

public class DanhMucViewModel
{
    public string TieuDeTrang { get; set; } = "Tất cả sản phẩm Tết 2027";
    public string DuongDanLoaiDangChon { get; set; } = string.Empty;
    public string DuongDanPhanKhucDangChon { get; set; } = string.Empty;
    public NhomLocSanPham BoLocNhom { get; set; } = NhomLocSanPham.TatCa;
    public string TuKhoa { get; set; } = string.Empty;
    public KieuSapXepSanPham SapXep { get; set; } = KieuSapXepSanPham.MacDinh;
    public List<LoaiSanPham> DanhSachLoai { get; set; } = new List<LoaiSanPham>();
    public List<PhanKhuc> DanhSachPhanKhuc { get; set; } = new List<PhanKhuc>();
    public List<SanPhamDto> DanhSachSanPham { get; set; } = new List<SanPhamDto>();
}
