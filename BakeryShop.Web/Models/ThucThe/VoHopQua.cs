using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BakeryShop.Web.Models.ThucThe;

[Table("vo_hop_qua")]
public class VoHopQua
{
    [Key]
    [Column("ma_vo_hop")]
    public int MaVoHop { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("ten_vo_hop")]
    public string TenVoHop { get; set; } = string.Empty;

    [MaxLength(400)]
    [Column("mo_ta")]
    public string MoTa { get; set; } = string.Empty;

    [Column("so_ngan_toi_da")]
    public int SoNganToiDa { get; set; }

    [Column("trong_luong_toi_da_gram")]
    public int TrongLuongToiDaGram { get; set; }

    [Column("gia_vo_hop", TypeName = "numeric(14,0)")]
    public decimal GiaVoHop { get; set; }

    [MaxLength(500)]
    [Column("anh_url")]
    public string AnhUrl { get; set; } = string.Empty;
}
