namespace BakeryShop.Web.Models.Dto;

public class ChiTietSanPhamDto : SanPhamDto
{
    public string ThanhPhan { get; set; } = string.Empty;
    public string CanhBaoDiUng { get; set; } = string.Empty;
    public string HanSuDung { get; set; } = string.Empty;
    public string MoTaChiTiet { get; set; } = string.Empty;
    public List<SanPhamDto> SanPhamLienQuan { get; set; } = new List<SanPhamDto>();
}
