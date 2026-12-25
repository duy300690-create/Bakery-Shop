namespace BakeryShop.Web.Models.Enum;

public static class BoChuyenDoiEnum
{
    public const string MaNhomNoiBat = "noi-bat";
    public const string MaNhomHangMoi = "hang-moi";
    public const string MaNhomLoaiMoi = "loai-moi";
    public const string MaNhomBanChay = "ban-chay";
    public const string MaNhomKhuyenMai = "khuyen-mai";

    public const string MaSapXepMacDinh = "mac-dinh";
    public const string MaSapXepGiaTang = "gia-tang";
    public const string MaSapXepGiaGiam = "gia-giam";

    public static NhomLocSanPham ChuyenSangNhomLoc(string? giaTri)
    {
        if (string.IsNullOrWhiteSpace(giaTri) == true)
        {
            return NhomLocSanPham.TatCa;
        }

        string chuanHoa = giaTri.Trim().ToLowerInvariant();
        if (chuanHoa == MaNhomNoiBat)
        {
            return NhomLocSanPham.NoiBat;
        }
        else if (chuanHoa == MaNhomHangMoi)
        {
            return NhomLocSanPham.HangMoi;
        }
        else if (chuanHoa == MaNhomLoaiMoi)
        {
            return NhomLocSanPham.LoaiMoi;
        }
        else if (chuanHoa == MaNhomBanChay)
        {
            return NhomLocSanPham.BanChay;
        }
        else if (chuanHoa == MaNhomKhuyenMai)
        {
            return NhomLocSanPham.KhuyenMai;
        }

        return NhomLocSanPham.TatCa;
    }

    public static string LayMaDuongDanNhom(NhomLocSanPham nhom)
    {
        if (nhom == NhomLocSanPham.NoiBat)
        {
            return MaNhomNoiBat;
        }
        else if (nhom == NhomLocSanPham.HangMoi)
        {
            return MaNhomHangMoi;
        }
        else if (nhom == NhomLocSanPham.LoaiMoi)
        {
            return MaNhomLoaiMoi;
        }
        else if (nhom == NhomLocSanPham.BanChay)
        {
            return MaNhomBanChay;
        }
        else if (nhom == NhomLocSanPham.KhuyenMai)
        {
            return MaNhomKhuyenMai;
        }

        return string.Empty;
    }

    public static string LayTieuDeNhom(NhomLocSanPham nhom)
    {
        if (nhom == NhomLocSanPham.NoiBat)
        {
            return "Tuyển tập nổi bật Tết 2027";
        }
        else if (nhom == NhomLocSanPham.HangMoi)
        {
            return "Hàng mới về mùa Xuân 2027";
        }
        else if (nhom == NhomLocSanPham.LoaiMoi)
        {
            return "Dòng sản phẩm mới ra mắt";
        }
        else if (nhom == NhomLocSanPham.BanChay)
        {
            return "Sản phẩm bán chạy nhất";
        }
        else if (nhom == NhomLocSanPham.KhuyenMai)
        {
            return "Ưu đãi đặc biệt mùa Tết";
        }

        return "Tất cả bánh kẹo nhập khẩu Tết 2027";
    }

    public static KieuSapXepSanPham ChuyenSangKieuSapXep(string? giaTri)
    {
        if (string.IsNullOrWhiteSpace(giaTri) == true)
        {
            return KieuSapXepSanPham.MacDinh;
        }

        string chuanHoa = giaTri.Trim().ToLowerInvariant();
        if (chuanHoa == MaSapXepGiaTang)
        {
            return KieuSapXepSanPham.GiaTang;
        }
        else if (chuanHoa == MaSapXepGiaGiam)
        {
            return KieuSapXepSanPham.GiaGiam;
        }

        return KieuSapXepSanPham.MacDinh;
    }

    public static string LayMaDuongDanSapXep(KieuSapXepSanPham kieu)
    {
        if (kieu == KieuSapXepSanPham.GiaTang)
        {
            return MaSapXepGiaTang;
        }
        else if (kieu == KieuSapXepSanPham.GiaGiam)
        {
            return MaSapXepGiaGiam;
        }

        return MaSapXepMacDinh;
    }
}
