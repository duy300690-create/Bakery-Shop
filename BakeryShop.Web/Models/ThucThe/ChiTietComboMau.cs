using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BakeryShop.Web.Models.ThucThe;

[Table("chi_tiet_combo_mau")]
public class ChiTietComboMau
{
    [Key]
    [Column("ma_chi_tiet")]
    public int MaChiTiet { get; set; }

    [Column("ma_combo")]
    public int MaCombo { get; set; }

    [Column("ma_san_pham")]
    public int MaSanPham { get; set; }

    [Column("so_luong")]
    public int SoLuong { get; set; }

    [ForeignKey(nameof(MaCombo))]
    public ComboMau? ComboMau { get; set; }

    [ForeignKey(nameof(MaSanPham))]
    public SanPham? SanPham { get; set; }
}
