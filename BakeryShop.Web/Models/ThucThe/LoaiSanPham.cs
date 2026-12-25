using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BakeryShop.Web.Models.ThucThe;

[Table("loai_san_pham")]
public class LoaiSanPham
{
    [Key]
    [Column("ma_loai")]
    public int MaLoai { get; set; }

    [Required]
    [MaxLength(120)]
    [Column("ten_loai")]
    public string TenLoai { get; set; } = string.Empty;

    [Required]
    [MaxLength(140)]
    [Column("duong_dan")]
    public string DuongDan { get; set; } = string.Empty;

    [MaxLength(300)]
    [Column("mo_ta_ngan")]
    public string MoTaNgan { get; set; } = string.Empty;

    [Column("la_loai_moi")]
    public bool LaLoaiMoi { get; set; }

    [Column("thu_tu_hien_thi")]
    public int ThuTuHienThi { get; set; }

    public List<SanPham> DanhSachSanPham { get; set; } = new List<SanPham>();
}
