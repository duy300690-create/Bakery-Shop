namespace BakeryShop.Web.Models.Dto;

public class KetQuaKiemTraComboDto
{
    public bool HopLe { get; set; }
    public string ThongBao { get; set; } = string.Empty;
    public int TongSoNganDaDung { get; set; }
    public int SoNganToiDa { get; set; }
    public int TongTrongLuongGram { get; set; }
    public int TrongLuongToiDaGram { get; set; }
    public decimal GiaVoHop { get; set; }
    public decimal TongTienSanPham { get; set; }
    public decimal TongTienCombo { get; set; }
    public List<MucComboDto> DanhSachMuc { get; set; } = new List<MucComboDto>();
}
