using BakeryShop.Web.DuLieu;
using BakeryShop.Web.Models.Dto;
using BakeryShop.Web.Models.ThucThe;
using Microsoft.EntityFrameworkCore;

namespace BakeryShop.Web.DichVu;

public class DichVuHopQua
{
    private readonly BoBoiCanhDuLieu? _boiCanh;
    private readonly DichVuSanPham _dichVuSanPham;

    public DichVuHopQua(IServiceProvider boCungCapDichVu, DichVuSanPham dichVuSanPham)
    {
        _boiCanh = boCungCapDichVu.GetService<BoBoiCanhDuLieu>();
        _dichVuSanPham = dichVuSanPham;
    }

    public List<VoHopQua> LayDanhSachVoHop()
    {
        if (_boiCanh != null)
        {
            return _boiCanh.BangVoHopQua.AsNoTracking().ToList();
        }

        return KhoiTaoDuLieuMau.LayDanhSachVoHopMau();
    }

    public List<ComboMau> LayDanhSachComboMau()
    {
        List<ComboMau> danhSachCombo;
        List<VoHopQua> danhSachVoHop;

        if (_boiCanh != null)
        {
            danhSachCombo = _boiCanh.BangComboMau
                .AsNoTracking()
                .Include(c => c.VoHopQua)
                .Include(c => c.DanhSachChiTiet)
                .ToList();

            if (danhSachCombo.Count > 0)
            {
                return danhSachCombo;
            }
        }

        danhSachCombo = KhoiTaoDuLieuMau.LayDanhSachComboMau();
        danhSachVoHop = KhoiTaoDuLieuMau.LayDanhSachVoHopMau();

        for (int i = 0; i < danhSachCombo.Count; i++)
        {
            ComboMau combo = danhSachCombo[i];
            for (int j = 0; j < danhSachVoHop.Count; j++)
            {
                if (danhSachVoHop[j].MaVoHop == combo.MaVoHop)
                {
                    combo.VoHopQua = danhSachVoHop[j];
                    break;
                }
            }
        }

        return danhSachCombo;
    }

    public Dictionary<int, int> PhanTichDanhSachChon(string? chuoiChon)
    {
        Dictionary<int, int> ketQua = new Dictionary<int, int>();

        if (string.IsNullOrWhiteSpace(chuoiChon) == true)
        {
            return ketQua;
        }

        string[] danhSachCap = chuoiChon.Split(',', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < danhSachCap.Length; i++)
        {
            string cap = danhSachCap[i].Trim();
            string[] thanhPhan = cap.Split(':', StringSplitOptions.RemoveEmptyEntries);
            if (thanhPhan.Length != 2)
            {
                continue;
            }

            int maSanPham;
            int soLuong;
            bool parseMaThanhCong = int.TryParse(thanhPhan[0], out maSanPham);
            bool parseSoLuongThanhCong = int.TryParse(thanhPhan[1], out soLuong);

            if (parseMaThanhCong == false || parseSoLuongThanhCong == false)
            {
                continue;
            }

            if (maSanPham <= 0 || soLuong <= 0)
            {
                continue;
            }

            if (ketQua.ContainsKey(maSanPham) == true)
            {
                ketQua[maSanPham] = ketQua[maSanPham] + soLuong;
            }
            else
            {
                ketQua[maSanPham] = soLuong;
            }
        }

        return ketQua;
    }

    public KetQuaKiemTraComboDto KiemTraHopQua(int maVoHop, string? danhSachChonChuoi)
    {
        KetQuaKiemTraComboDto ketQua = new KetQuaKiemTraComboDto();

        List<VoHopQua> tatCaVoHop = LayDanhSachVoHop();
        VoHopQua? voHopDangChon = null;
        for (int i = 0; i < tatCaVoHop.Count; i++)
        {
            if (tatCaVoHop[i].MaVoHop == maVoHop)
            {
                voHopDangChon = tatCaVoHop[i];
                break;
            }
        }

        if (voHopDangChon == null)
        {
            ketQua.HopLe = false;
            ketQua.ThongBao = "Vỏ hộp quà không tồn tại. Vui lòng chọn lại.";
            return ketQua;
        }

        ketQua.SoNganToiDa = voHopDangChon.SoNganToiDa;
        ketQua.TrongLuongToiDaGram = voHopDangChon.TrongLuongToiDaGram;
        ketQua.GiaVoHop = voHopDangChon.GiaVoHop;

        Dictionary<int, int> banDoChon = PhanTichDanhSachChon(danhSachChonChuoi);
        if (banDoChon.Count == 0)
        {
            ketQua.HopLe = false;
            ketQua.ThongBao = "Bạn chưa chọn sản phẩm nào để xếp vào hộp quà.";
            return ketQua;
        }

        List<SanPhamDto> tatCaSanPham = _dichVuSanPham.LayTatCaSanPhamDto();
        int tongSoNgan = 0;
        int tongTrongLuong = 0;
        decimal tongTienSanPham = 0;

        foreach (KeyValuePair<int, int> muc in banDoChon)
        {
            SanPhamDto? sanPhamTimThay = null;
            for (int i = 0; i < tatCaSanPham.Count; i++)
            {
                if (tatCaSanPham[i].MaSanPham == muc.Key)
                {
                    sanPhamTimThay = tatCaSanPham[i];
                    break;
                }
            }

            if (sanPhamTimThay == null)
            {
                continue;
            }

            int soLuong = muc.Value;
            decimal thanhTien = sanPhamTimThay.GiaBanCuoi * soLuong;
            int trongLuongMuc = sanPhamTimThay.TrongLuongGram * soLuong;

            tongSoNgan = tongSoNgan + soLuong;
            tongTrongLuong = tongTrongLuong + trongLuongMuc;
            tongTienSanPham = tongTienSanPham + thanhTien;

            ketQua.DanhSachMuc.Add(new MucComboDto
            {
                MaSanPham = sanPhamTimThay.MaSanPham,
                TenSanPham = sanPhamTimThay.TenSanPham,
                SoLuong = soLuong,
                TrongLuongGram = trongLuongMuc,
                DonGia = sanPhamTimThay.GiaBanCuoi,
                ThanhTien = thanhTien
            });
        }

        ketQua.TongSoNganDaDung = tongSoNgan;
        ketQua.TongTrongLuongGram = tongTrongLuong;
        ketQua.TongTienSanPham = tongTienSanPham;
        ketQua.TongTienCombo = tongTienSanPham + voHopDangChon.GiaVoHop;

        if (ketQua.DanhSachMuc.Count == 0)
        {
            ketQua.HopLe = false;
            ketQua.ThongBao = "Danh sách sản phẩm trong hộp không hợp lệ.";
            return ketQua;
        }

        if (tongSoNgan > voHopDangChon.SoNganToiDa)
        {
            ketQua.HopLe = false;
            ketQua.ThongBao = "Số sản phẩm đã vượt quá " + voHopDangChon.SoNganToiDa + " ngăn của hộp quà.";
            return ketQua;
        }

        if (tongTrongLuong > voHopDangChon.TrongLuongToiDaGram)
        {
            ketQua.HopLe = false;
            ketQua.ThongBao = "Tổng trọng lượng (" + tongTrongLuong + "g) vượt quá giới hạn " + voHopDangChon.TrongLuongToiDaGram + "g của hộp.";
            return ketQua;
        }

        ketQua.HopLe = true;
        ketQua.ThongBao = "Hộp quà hợp lệ và sẵn sàng đóng gói.";
        return ketQua;
    }
}
