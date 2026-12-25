using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BakeryShop.Web.Models.ThucThe;

[Table("phan_khuc")]
public class PhanKhuc
{
    [Key]
    [Column("ma_phan_khuc")]
    public int MaPhanKhuc { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ten_phan_khuc")]
    public string TenPhanKhuc { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    [Column("duong_dan")]
    public string DuongDan { get; set; } = string.Empty;

    [MaxLength(400)]
    [Column("mo_ta")]
    public string MoTa { get; set; } = string.Empty;

    public List<SanPham> DanhSachSanPham { get; set; } = new List<SanPham>();
}
