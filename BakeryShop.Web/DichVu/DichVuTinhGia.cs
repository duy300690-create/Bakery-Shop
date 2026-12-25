using System.Globalization;

namespace BakeryShop.Web.DichVu;

public class DichVuTinhGia
{
    public decimal TinhGiaBanCuoi(decimal giaGoc, decimal? giaKhuyenMai, bool dangKhuyenMai)
    {
        if (dangKhuyenMai == false)
        {
            return giaGoc;
        }

        if (giaKhuyenMai == null)
        {
            return giaGoc;
        }

        if (giaKhuyenMai.Value >= giaGoc)
        {
            return giaGoc;
        }

        if (giaKhuyenMai.Value <= 0)
        {
            return giaGoc;
        }

        return giaKhuyenMai.Value;
    }

    public int TinhPhanTramGiam(decimal giaGoc, decimal giaBanCuoi)
    {
        if (giaGoc <= 0)
        {
            return 0;
        }

        if (giaBanCuoi >= giaGoc)
        {
            return 0;
        }

        decimal phanTram = ((giaGoc - giaBanCuoi) / giaGoc) * 100m;
        return (int)Math.Round(phanTram, MidpointRounding.AwayFromZero);
    }

    public static string DinhDangTienVnd(decimal soTien)
    {
        CultureInfo dinhDangViet = CultureInfo.GetCultureInfo("vi-VN");
        return soTien.ToString("#,##0", dinhDangViet) + "₫";
    }
}
