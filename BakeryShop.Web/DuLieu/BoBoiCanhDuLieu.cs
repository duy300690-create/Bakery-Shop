using BakeryShop.Web.Models.ThucThe;
using Microsoft.EntityFrameworkCore;

namespace BakeryShop.Web.DuLieu;

public class BoBoiCanhDuLieu : DbContext
{
    public BoBoiCanhDuLieu(DbContextOptions<BoBoiCanhDuLieu> tuyChon) : base(tuyChon)
    {
    }

    public DbSet<LoaiSanPham> BangLoaiSanPham { get; set; } = null!;
    public DbSet<PhanKhuc> BangPhanKhuc { get; set; } = null!;
    public DbSet<SanPham> BangSanPham { get; set; } = null!;
    public DbSet<VoHopQua> BangVoHopQua { get; set; } = null!;
    public DbSet<ComboMau> BangComboMau { get; set; } = null!;
    public DbSet<ChiTietComboMau> BangChiTietComboMau { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder boDungMoHinh)
    {
        base.OnModelCreating(boDungMoHinh);

        boDungMoHinh.Entity<LoaiSanPham>().HasIndex(x => x.DuongDan).IsUnique();
        boDungMoHinh.Entity<PhanKhuc>().HasIndex(x => x.DuongDan).IsUnique();
        boDungMoHinh.Entity<SanPham>().HasIndex(x => x.DuongDan).IsUnique();
        boDungMoHinh.Entity<ComboMau>().HasIndex(x => x.DuongDan).IsUnique();

        boDungMoHinh.Entity<SanPham>()
            .HasOne(x => x.LoaiSanPham)
            .WithMany(l => l.DanhSachSanPham)
            .HasForeignKey(x => x.MaLoai)
            .OnDelete(DeleteBehavior.Restrict);

        boDungMoHinh.Entity<SanPham>()
            .HasOne(x => x.PhanKhuc)
            .WithMany(p => p.DanhSachSanPham)
            .HasForeignKey(x => x.MaPhanKhuc)
            .OnDelete(DeleteBehavior.Restrict);

        boDungMoHinh.Entity<ComboMau>()
            .HasOne(x => x.VoHopQua)
            .WithMany()
            .HasForeignKey(x => x.MaVoHop)
            .OnDelete(DeleteBehavior.Restrict);

        boDungMoHinh.Entity<ChiTietComboMau>()
            .HasOne(x => x.ComboMau)
            .WithMany(c => c.DanhSachChiTiet)
            .HasForeignKey(x => x.MaCombo)
            .OnDelete(DeleteBehavior.Cascade);

        boDungMoHinh.Entity<ChiTietComboMau>()
            .HasOne(x => x.SanPham)
            .WithMany()
            .HasForeignKey(x => x.MaSanPham)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
