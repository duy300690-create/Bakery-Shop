using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BakeryShop.Web.Models.ThucThe;

[Table("san_pham")]
public class SanPham
{
    [Key]
    [Column("ma_san_pham")]
    public int MaSanPham { get; set; }

    [Column("ma_loai")]
    public int MaLoai { get; set; }

    [Column("ma_phan_khuc")]
    public int MaPhanKhuc { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("ten_san_pham")]
    public string TenSanPham { get; set; } = string.Empty;

    [Required]
    [MaxLength(220)]
    [Column("duong_dan")]
    public string DuongDan { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("xuat_xu")]
    public string XuatXu { get; set; } = string.Empty;

    [MaxLength(600)]
    [Column("thanh_phan")]
    public string ThanhPhan { get; set; } = string.Empty;

    [MaxLength(300)]
    [Column("canh_bao_di_ung")]
    public string CanhBaoDiUng { get; set; } = string.Empty;

    [Column("trong_luong_gram")]
    public int TrongLuongGram { get; set; }

    [MaxLength(100)]
    [Column("han_su_dung")]
    public string HanSuDung { get; set; } = string.Empty;

    [Column("gia_goc", TypeName = "numeric(14,0)")]
    public decimal GiaGoc { get; set; }

    [Column("gia_khuyen_mai", TypeName = "numeric(14,0)")]
    public decimal? GiaKhuyenMai { get; set; }

    [Column("dang_khuyen_mai")]
    public bool DangKhuyenMai { get; set; }

    [Column("la_noi_bat")]
    public bool LaNoiBat { get; set; }

    [Column("la_hang_moi")]
    public bool LaHangMoi { get; set; }

    [Column("la_ban_chay")]
    public bool LaBanChay { get; set; }

    [MaxLength(500)]
    [Column("anh_dai_dien_url")]
    public string AnhDaiDienUrl { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("anh_ben_trong_url")]
    public string AnhBenTrongUrl { get; set; } = string.Empty;

    [MaxLength(800)]
    [Column("mo_ta_chi_tiet")]
    public string MoTaChiTiet { get; set; } = string.Empty;

    [Column("so_luong_ton")]
    public int SoLuongTon { get; set; }

    [Column("trang_thai_hien_thi")]
    public bool TrangThaiHienThi { get; set; }

    [ForeignKey(nameof(MaLoai))]
    public LoaiSanPham? LoaiSanPham { get; set; }

    [ForeignKey(nameof(MaPhanKhuc))]
    public PhanKhuc? PhanKhuc { get; set; }
}
