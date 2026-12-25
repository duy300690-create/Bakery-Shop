using BakeryShop.Web.Models.Dto;

namespace BakeryShop.Web.Models.ViewModel;

public class KeSanPhamViewModel
{
    public string TieuDeKe { get; set; } = string.Empty;
    public string PhuDeKe { get; set; } = string.Empty;
    public string NhanBadge { get; set; } = string.Empty;
    public string DuongDanXemThem { get; set; } = string.Empty;
    public string MaVungId { get; set; } = string.Empty;
    public List<SanPhamDto> DanhSachSanPham { get; set; } = new List<SanPhamDto>();
}
