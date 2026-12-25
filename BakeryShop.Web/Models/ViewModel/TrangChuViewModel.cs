using BakeryShop.Web.Models.Dto;
using BakeryShop.Web.Models.ThucThe;

namespace BakeryShop.Web.Models.ViewModel;

public class TrangChuViewModel
{
    public List<SanPhamDto> DanhSachNoiBat { get; set; } = new List<SanPhamDto>();
    public List<SanPhamDto> DanhSachHangMoi { get; set; } = new List<SanPhamDto>();
    public List<SanPhamDto> DanhSachLoaiMoi { get; set; } = new List<SanPhamDto>();
    public List<SanPhamDto> DanhSachBanChay { get; set; } = new List<SanPhamDto>();
    public List<ComboMau> DanhSachComboMau { get; set; } = new List<ComboMau>();
    public List<LoaiSanPham> DanhSachLoai { get; set; } = new List<LoaiSanPham>();
}
