using System.ComponentModel.DataAnnotations;

namespace BakeryShop.Web.Models.Dto;

public class YeuCauDatGioHangDto
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên người đặt.")]
    [MaxLength(120)]
    public string HoTenKhachHang { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại liên hệ.")]
    [MaxLength(30)]
    public string SoDienThoai { get; set; } = string.Empty;

    [MaxLength(300)]
    public string DiaChiGiaoHang { get; set; } = string.Empty;

    [MaxLength(300)]
    public string GhiChu { get; set; } = string.Empty;

    // Dinh dang chuoi form POST thuong: "maSanPham:soLuong,maSanPham:soLuong"
    public string DanhSachGioHangChuoi { get; set; } = string.Empty;
}
