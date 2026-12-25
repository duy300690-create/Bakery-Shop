namespace BakeryShop.Web.Models.Dto;

public class SanPhamDto
{
    public int MaSanPham { get; set; }
    public int MaLoai { get; set; }
    public string TenLoai { get; set; } = string.Empty;
    public string DuongDanLoai { get; set; } = string.Empty;
    public int MaPhanKhuc { get; set; }
    public string TenPhanKhuc { get; set; } = string.Empty;
    public string TenSanPham { get; set; } = string.Empty;
    public string DuongDan { get; set; } = string.Empty;
    public string XuatXu { get; set; } = string.Empty;
    public int TrongLuongGram { get; set; }
    public decimal GiaGoc { get; set; }
    public decimal? GiaKhuyenMai { get; set; }
    public decimal GiaBanCuoi { get; set; }
    public bool DangKhuyenMai { get; set; }
    public int PhanTramGiam { get; set; }
    public bool LaNoiBat { get; set; }
    public bool LaHangMoi { get; set; }
    public bool LaBanChay { get; set; }
    public string AnhDaiDienUrl { get; set; } = string.Empty;
    public string AnhBenTrongUrl { get; set; } = string.Empty;
    public int SoLuongTon { get; set; }
}
