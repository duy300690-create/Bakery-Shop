using BakeryShop.Web.DuLieu;
using BakeryShop.Web.Models.Dto;
using BakeryShop.Web.Models.Enum;
using BakeryShop.Web.Models.ThucThe;
using Microsoft.EntityFrameworkCore;

namespace BakeryShop.Web.DichVu;

public class DichVuSanPham
{
    private readonly BoBoiCanhDuLieu? _boiCanh;
    private readonly DichVuTinhGia _dichVuTinhGia;

    public DichVuSanPham(IServiceProvider boCungCapDichVu, DichVuTinhGia dichVuTinhGia)
    {
        _boiCanh = boCungCapDichVu.GetService<BoBoiCanhDuLieu>();
        _dichVuTinhGia = dichVuTinhGia;
    }

    private bool CoTheDungDatabase()
    {
        if (_boiCanh == null)
        {
            return false;
        }

        return true;
    }

    public List<LoaiSanPham> LayTatCaLoai()
    {
        List<LoaiSanPham> ketQua;

        if (CoTheDungDatabase() == true && _boiCanh != null)
        {
            ketQua = _boiCanh.BangLoaiSanPham.AsNoTracking().ToList();
        }
        else
        {
            ketQua = KhoiTaoDuLieuMau.LayDanhSachLoaiMau();
        }

        ketQua.Sort(SoSanhThuTuLoai);
        return ketQua;
    }

    private int SoSanhThuTuLoai(LoaiSanPham a, LoaiSanPham b)
    {
        return a.ThuTuHienThi.CompareTo(b.ThuTuHienThi);
    }

    public List<PhanKhuc> LayTatCaPhanKhuc()
    {
        if (CoTheDungDatabase() == true && _boiCanh != null)
        {
            return _boiCanh.BangPhanKhuc.AsNoTracking().ToList();
        }

        return KhoiTaoDuLieuMau.LayDanhSachPhanKhucMau();
    }

    private List<SanPham> LayDanhSachThucTheDayDu()
    {
        if (CoTheDungDatabase() == true && _boiCanh != null)
        {
            return _boiCanh.BangSanPham
                .AsNoTracking()
                .Include(sp => sp.LoaiSanPham)
                .Include(sp => sp.PhanKhuc)
                .ToList();
        }

        List<LoaiSanPham> danhSachLoai = KhoiTaoDuLieuMau.LayDanhSachLoaiMau();
        List<PhanKhuc> danhSachPhanKhuc = KhoiTaoDuLieuMau.LayDanhSachPhanKhucMau();
        List<SanPham> danhSachSanPham = KhoiTaoDuLieuMau.LayDanhSachSanPhamMau();

        for (int i = 0; i < danhSachSanPham.Count; i++)
        {
            SanPham sp = danhSachSanPham[i];
            for (int j = 0; j < danhSachLoai.Count; j++)
            {
                if (danhSachLoai[j].MaLoai == sp.MaLoai)
                {
                    sp.LoaiSanPham = danhSachLoai[j];
                    break;
                }
            }

            for (int j = 0; j < danhSachPhanKhuc.Count; j++)
            {
                if (danhSachPhanKhuc[j].MaPhanKhuc == sp.MaPhanKhuc)
                {
                    sp.PhanKhuc = danhSachPhanKhuc[j];
                    break;
                }
            }
        }

        return danhSachSanPham;
    }

    private SanPhamDto ChuyenSangDto(SanPham sp)
    {
        decimal giaBanCuoi = _dichVuTinhGia.TinhGiaBanCuoi(sp.GiaGoc, sp.GiaKhuyenMai, sp.DangKhuyenMai);
        int phanTramGiam = _dichVuTinhGia.TinhPhanTramGiam(sp.GiaGoc, giaBanCuoi);

        string tenLoai = string.Empty;
        string duongDanLoai = string.Empty;
        if (sp.LoaiSanPham != null)
        {
            tenLoai = sp.LoaiSanPham.TenLoai;
            duongDanLoai = sp.LoaiSanPham.DuongDan;
        }

        string tenPhanKhuc = string.Empty;
        if (sp.PhanKhuc != null)
        {
            tenPhanKhuc = sp.PhanKhuc.TenPhanKhuc;
        }

        SanPhamDto dto = new SanPhamDto
        {
            MaSanPham = sp.MaSanPham,
            MaLoai = sp.MaLoai,
            TenLoai = tenLoai,
            DuongDanLoai = duongDanLoai,
            MaPhanKhuc = sp.MaPhanKhuc,
            TenPhanKhuc = tenPhanKhuc,
            TenSanPham = sp.TenSanPham,
            DuongDan = sp.DuongDan,
            XuatXu = sp.XuatXu,
            TrongLuongGram = sp.TrongLuongGram,
            GiaGoc = sp.GiaGoc,
            GiaKhuyenMai = sp.GiaKhuyenMai,
            GiaBanCuoi = giaBanCuoi,
            DangKhuyenMai = phanTramGiam > 0,
            PhanTramGiam = phanTramGiam,
            LaNoiBat = sp.LaNoiBat,
            LaHangMoi = sp.LaHangMoi,
            LaBanChay = sp.LaBanChay,
            AnhDaiDienUrl = sp.AnhDaiDienUrl,
            AnhBenTrongUrl = string.IsNullOrWhiteSpace(sp.AnhBenTrongUrl) == true ? sp.AnhDaiDienUrl : sp.AnhBenTrongUrl,
            SoLuongTon = sp.SoLuongTon
        };

        return dto;
    }

    public List<SanPhamDto> LayTatCaSanPhamDto()
    {
        List<SanPham> danhSachThucThe = LayDanhSachThucTheDayDu();
        List<SanPhamDto> ketQua = new List<SanPhamDto>();

        for (int i = 0; i < danhSachThucThe.Count; i++)
        {
            if (danhSachThucThe[i].TrangThaiHienThi == true)
            {
                ketQua.Add(ChuyenSangDto(danhSachThucThe[i]));
            }
        }

        return ketQua;
    }

    public List<SanPhamDto> LayDanhSachNoiBat(int soLuongToiDa)
    {
        List<SanPhamDto> tatCa = LayTatCaSanPhamDto();
        List<SanPhamDto> ketQua = new List<SanPhamDto>();

        for (int i = 0; i < tatCa.Count; i++)
        {
            if (tatCa[i].LaNoiBat == true)
            {
                ketQua.Add(tatCa[i]);
                if (ketQua.Count >= soLuongToiDa)
                {
                    break;
                }
            }
        }

        return ketQua;
    }

    public List<SanPhamDto> LayDanhSachHangMoi(int soLuongToiDa)
    {
        List<SanPhamDto> tatCa = LayTatCaSanPhamDto();
        List<SanPhamDto> ketQua = new List<SanPhamDto>();

        for (int i = 0; i < tatCa.Count; i++)
        {
            if (tatCa[i].LaHangMoi == true)
            {
                ketQua.Add(tatCa[i]);
                if (ketQua.Count >= soLuongToiDa)
                {
                    break;
                }
            }
        }

        return ketQua;
    }

    public List<SanPhamDto> LayDanhSachLoaiMoi(int soLuongToiDa)
    {
        List<SanPham> tatCa = LayDanhSachThucTheDayDu();
        List<SanPhamDto> ketQua = new List<SanPhamDto>();

        for (int i = 0; i < tatCa.Count; i++)
        {
            SanPham sp = tatCa[i];
            if (sp.TrangThaiHienThi == false)
            {
                continue;
            }

            if (sp.LoaiSanPham != null && sp.LoaiSanPham.LaLoaiMoi == true)
            {
                ketQua.Add(ChuyenSangDto(sp));
                if (ketQua.Count >= soLuongToiDa)
                {
                    break;
                }
            }
        }

        return ketQua;
    }

    public List<SanPhamDto> LayDanhSachBanChay(int soLuongToiDa)
    {
        List<SanPhamDto> tatCa = LayTatCaSanPhamDto();
        List<SanPhamDto> ketQua = new List<SanPhamDto>();

        for (int i = 0; i < tatCa.Count; i++)
        {
            if (tatCa[i].LaBanChay == true)
            {
                ketQua.Add(tatCa[i]);
                if (ketQua.Count >= soLuongToiDa)
                {
                    break;
                }
            }
        }

        return ketQua;
    }

    public ChiTietSanPhamDto? LayChiTietTheoDuongDan(string duongDan)
    {
        if (string.IsNullOrWhiteSpace(duongDan) == true)
        {
            return null;
        }

        List<SanPham> tatCa = LayDanhSachThucTheDayDu();
        SanPham? timThay = null;

        for (int i = 0; i < tatCa.Count; i++)
        {
            if (tatCa[i].DuongDan.Equals(duongDan, StringComparison.OrdinalIgnoreCase) == true)
            {
                timThay = tatCa[i];
                break;
            }
        }

        if (timThay == null)
        {
            return null;
        }

        SanPhamDto dtoCoBan = ChuyenSangDto(timThay);
        ChiTietSanPhamDto chiTiet = new ChiTietSanPhamDto
        {
            MaSanPham = dtoCoBan.MaSanPham,
            MaLoai = dtoCoBan.MaLoai,
            TenLoai = dtoCoBan.TenLoai,
            DuongDanLoai = dtoCoBan.DuongDanLoai,
            MaPhanKhuc = dtoCoBan.MaPhanKhuc,
            TenPhanKhuc = dtoCoBan.TenPhanKhuc,
            TenSanPham = dtoCoBan.TenSanPham,
            DuongDan = dtoCoBan.DuongDan,
            XuatXu = dtoCoBan.XuatXu,
            TrongLuongGram = dtoCoBan.TrongLuongGram,
            GiaGoc = dtoCoBan.GiaGoc,
            GiaKhuyenMai = dtoCoBan.GiaKhuyenMai,
            GiaBanCuoi = dtoCoBan.GiaBanCuoi,
            DangKhuyenMai = dtoCoBan.DangKhuyenMai,
            PhanTramGiam = dtoCoBan.PhanTramGiam,
            LaNoiBat = dtoCoBan.LaNoiBat,
            LaHangMoi = dtoCoBan.LaHangMoi,
            LaBanChay = dtoCoBan.LaBanChay,
            AnhDaiDienUrl = dtoCoBan.AnhDaiDienUrl,
            AnhBenTrongUrl = dtoCoBan.AnhBenTrongUrl,
            SoLuongTon = dtoCoBan.SoLuongTon,
            ThanhPhan = timThay.ThanhPhan,
            CanhBaoDiUng = timThay.CanhBaoDiUng,
            HanSuDung = timThay.HanSuDung,
            MoTaChiTiet = timThay.MoTaChiTiet
        };

        List<SanPhamDto> lienQuan = new List<SanPhamDto>();
        for (int i = 0; i < tatCa.Count; i++)
        {
            SanPham ungVien = tatCa[i];
            if (ungVien.MaSanPham == timThay.MaSanPham)
            {
                continue;
            }

            if (ungVien.MaLoai == timThay.MaLoai || ungVien.MaPhanKhuc == timThay.MaPhanKhuc)
            {
                lienQuan.Add(ChuyenSangDto(ungVien));
                if (lienQuan.Count >= 4)
                {
                    break;
                }
            }
        }

        chiTiet.SanPhamLienQuan = lienQuan;
        return chiTiet;
    }

    public List<SanPhamDto> LocSanPham(
        string? duongDanLoai,
        string? duongDanPhanKhuc,
        NhomLocSanPham boLocNhom,
        string? tuKhoa,
        KieuSapXepSanPham sapXep)
    {
        List<SanPham> tatCa = LayDanhSachThucTheDayDu();
        List<SanPhamDto> ketQua = new List<SanPhamDto>();

        string tuKhoaChuan = string.Empty;
        if (string.IsNullOrWhiteSpace(tuKhoa) == false)
        {
            tuKhoaChuan = tuKhoa.Trim().ToLowerInvariant();
        }

        for (int i = 0; i < tatCa.Count; i++)
        {
            SanPham sp = tatCa[i];
            if (sp.TrangThaiHienThi == false)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(duongDanLoai) == false)
            {
                if (sp.LoaiSanPham == null)
                {
                    continue;
                }

                if (sp.LoaiSanPham.DuongDan.Equals(duongDanLoai, StringComparison.OrdinalIgnoreCase) == false)
                {
                    continue;
                }
            }

            if (string.IsNullOrWhiteSpace(duongDanPhanKhuc) == false)
            {
                if (sp.PhanKhuc == null)
                {
                    continue;
                }

                if (sp.PhanKhuc.DuongDan.Equals(duongDanPhanKhuc, StringComparison.OrdinalIgnoreCase) == false)
                {
                    continue;
                }
            }

            if (boLocNhom != NhomLocSanPham.TatCa)
            {
                if (boLocNhom == NhomLocSanPham.NoiBat && sp.LaNoiBat == false)
                {
                    continue;
                }
                else if (boLocNhom == NhomLocSanPham.HangMoi && sp.LaHangMoi == false)
                {
                    continue;
                }
                else if (boLocNhom == NhomLocSanPham.BanChay && sp.LaBanChay == false)
                {
                    continue;
                }
                else if (boLocNhom == NhomLocSanPham.LoaiMoi)
                {
                    if (sp.LoaiSanPham == null || sp.LoaiSanPham.LaLoaiMoi == false)
                    {
                        continue;
                    }
                }
                else if (boLocNhom == NhomLocSanPham.KhuyenMai && sp.DangKhuyenMai == false)
                {
                    continue;
                }
            }

            if (tuKhoaChuan.Length > 0)
            {
                string tenThuong = sp.TenSanPham.ToLowerInvariant();
                string xuatXuThuong = sp.XuatXu.ToLowerInvariant();
                if (tenThuong.Contains(tuKhoaChuan) == false && xuatXuThuong.Contains(tuKhoaChuan) == false)
                {
                    continue;
                }
            }

            ketQua.Add(ChuyenSangDto(sp));
        }

        if (sapXep == KieuSapXepSanPham.GiaTang)
        {
            ketQua.Sort(SoSanhGiaTang);
        }
        else if (sapXep == KieuSapXepSanPham.GiaGiam)
        {
            ketQua.Sort(SoSanhGiaGiam);
        }

        return ketQua;
    }

    private int SoSanhGiaTang(SanPhamDto a, SanPhamDto b)
    {
        return a.GiaBanCuoi.CompareTo(b.GiaBanCuoi);
    }

    private int SoSanhGiaGiam(SanPhamDto a, SanPhamDto b)
    {
        return b.GiaBanCuoi.CompareTo(a.GiaBanCuoi);
    }
}
