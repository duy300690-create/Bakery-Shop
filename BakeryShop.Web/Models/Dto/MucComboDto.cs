namespace BakeryShop.Web.Models.Dto;

public class MucComboDto
{
    public int MaSanPham { get; set; }
    public string TenSanPham { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public int TrongLuongGram { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
}
