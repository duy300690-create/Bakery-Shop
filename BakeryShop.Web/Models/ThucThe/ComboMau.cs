using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BakeryShop.Web.Models.ThucThe;

[Table("combo_mau")]
public class ComboMau
{
    [Key]
    [Column("ma_combo")]
    public int MaCombo { get; set; }

    [Required]
    [MaxLength(180)]
    [Column("ten_combo")]
    public string TenCombo { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("duong_dan")]
    public string DuongDan { get; set; } = string.Empty;

    [Column("ma_vo_hop")]
    public int MaVoHop { get; set; }

    [MaxLength(500)]
    [Column("mo_ta")]
    public string MoTa { get; set; } = string.Empty;

    [Column("gia_combo", TypeName = "numeric(14,0)")]
    public decimal GiaCombo { get; set; }

    [MaxLength(500)]
    [Column("anh_url")]
    public string AnhUrl { get; set; } = string.Empty;

    [ForeignKey(nameof(MaVoHop))]
    public VoHopQua? VoHopQua { get; set; }

    public List<ChiTietComboMau> DanhSachChiTiet { get; set; } = new List<ChiTietComboMau>();
}
