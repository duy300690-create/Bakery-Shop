using BakeryShop.Web.Models.Dto;
using BakeryShop.Web.Models.ThucThe;

namespace BakeryShop.Web.Models.ViewModel;

public class HopQuaViewModel
{
    public List<VoHopQua> DanhSachVoHop { get; set; } = new List<VoHopQua>();
    public List<SanPhamDto> DanhSachSanPham { get; set; } = new List<SanPhamDto>();
    public List<ComboMau> DanhSachComboMau { get; set; } = new List<ComboMau>();
    public int MaVoHopMacDinh { get; set; }
    public YeuCauDatComboDto BieuMauDat { get; set; } = new YeuCauDatComboDto();
    public KetQuaKiemTraComboDto? KetQuaKiemTra { get; set; }
    public string MaDonTam { get; set; } = string.Empty;
    public bool DaGuiThanhCong { get; set; }
    public string ThongBaoLoi { get; set; } = string.Empty;
}
