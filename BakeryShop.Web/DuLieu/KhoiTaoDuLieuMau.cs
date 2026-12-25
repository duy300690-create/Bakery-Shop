using BakeryShop.Web.Models.ThucThe;

namespace BakeryShop.Web.DuLieu;

public static class KhoiTaoDuLieuMau
{
    public static List<LoaiSanPham> LayDanhSachLoaiMau()
    {
        List<LoaiSanPham> danhSach = new List<LoaiSanPham>();

        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 1,
            TenLoai = "Bánh Quy Bơ Nhập Khẩu",
            DuongDan = "banh-quy-bo",
            MoTaNgan = "Hộp thiếc bánh quy bơ Đan Mạch, Pháp và Nhật Bản ép kim sang trọng.",
            LaLoaiMoi = false,
            ThuTuHienThi = 1
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 2,
            TenLoai = "Socola Nghệ Nhân",
            DuongDan = "socola-nghe-nhan",
            MoTaNgan = "Hộp nhung Praline Bỉ, Truffle Thụy Sĩ và Gianduja Ý phiên bản Tết.",
            LaLoaiMoi = false,
            ThuTuHienThi = 2
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 3,
            TenLoai = "Kẹo Mềm & Nougat",
            DuongDan = "keo-mem-nougat",
            MoTaNgan = "Kẹo hạnh nhân sữa Đài Loan, kẹo trái cây Nhật Bản và caramel Pháp.",
            LaLoaiMoi = true,
            ThuTuHienThi = 3
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 4,
            TenLoai = "Hạt Dinh Dưỡng Cao Cấp",
            DuongDan = "hat-dinh-duong",
            MoTaNgan = "Hộp thiếc hạt macca Úc, hạnh nhân, hạt điều và hạt dẻ cười tuyển chọn.",
            LaLoaiMoi = false,
            ThuTuHienThi = 4
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 5,
            TenLoai = "Trà & Matcha Thưởng Xuân",
            DuongDan = "tra-matcha",
            MoTaNgan = "Trà ô long sơn mài Đài Loan, matcha Uji và trà hoa hồng Anh Quốc.",
            LaLoaiMoi = true,
            ThuTuHienThi = 5
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 6,
            TenLoai = "Bánh Xốp & Mille-Feuille",
            DuongDan = "banh-wafer",
            MoTaNgan = "Bánh xốp kem hạt phỉ Ý, bánh quế Đức và Mille-Feuille ngàn lớp Nhật Bản.",
            LaLoaiMoi = false,
            ThuTuHienThi = 6
        });

        return danhSach;
    }

    public static List<PhanKhuc> LayDanhSachPhanKhucMau()
    {
        List<PhanKhuc> danhSach = new List<PhanKhuc>();

        danhSach.Add(new PhanKhuc
        {
            MaPhanKhuc = 1,
            TenPhanKhuc = "Phổ thông",
            DuongDan = "pho-thong",
            MoTa = "Hộp quà trang nhã, giá dễ tiếp cận, phù hợp biếu bạn bè và gia đình."
        });
        danhSach.Add(new PhanKhuc
        {
            MaPhanKhuc = 2,
            TenPhanKhuc = "Cao cấp",
            DuongDan = "cao-cap",
            MoTa = "Nguyên liệu tuyển chọn châu Âu & Nhật Bản, hộp thiếc ép kim cầu kỳ."
        });
        danhSach.Add(new PhanKhuc
        {
            MaPhanKhuc = 3,
            TenPhanKhuc = "Doanh nghiệp VIP",
            DuongDan = "doanh-nghiep-vip",
            MoTa = "Phiên bản giới hạn Tết 2027, phù hợp tri ân đối tác và khách hàng VIP."
        });

        return danhSach;
    }

    public static List<SanPham> LayDanhSachSanPhamMau()
    {
        List<SanPham> danhSach = new List<SanPham>();

        danhSach.Add(new SanPham
        {
            MaSanPham = 1,
            MaLoai = 1,
            MaPhanKhuc = 2,
            TenSanPham = "Hộp Thiếc Bánh Quy Bơ Hoàng Gia Đan Mạch 454g",
            DuongDan = "banh-quy-bo-hoang-gia-dan-mach-454g",
            XuatXu = "Đan Mạch",
            ThanhPhan = "Bột mì, bơ lạt Đan Mạch 26%, đường mía, trứng gà tươi, vani tự nhiên, muối biển.",
            CanhBaoDiUng = "Chứa lúa mì, sữa và trứng. Có thể chứa vết hạnh nhân.",
            TrongLuongGram = 454,
            HanSuDung = "18 tháng kể từ ngày sản xuất",
            GiaGoc = 450000,
            GiaKhuyenMai = 385000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hop-banh-quy-do.jpg",
            AnhBenTrongUrl = "/anh/san-pham/banh-quy-phap.jpg",
            MoTaChiTiet = "Hộp thiếc đỏ rượu vang ép kim họa tiết hoa mai phiên bản Tết 2027. Bên trong là từng chiếc bánh quy bơ giòn rụm, thơm béo đúng chuẩn Đan Mạch.",
            SoLuongTon = 85,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 2,
            MaLoai = 1,
            MaPhanKhuc = 2,
            TenSanPham = "Hộp Bánh Quy Bơ Muối Biển Bretagne",
            DuongDan = "banh-quy-bo-muoi-bien-bretagne",
            XuatXu = "Pháp",
            ThanhPhan = "Bột mì Pháp, bơ Bretagne 28%, đường, muối biển Fleur de Sel, lòng đỏ trứng.",
            CanhBaoDiUng = "Chứa gluten, sữa và trứng.",
            TrongLuongGram = 320,
            HanSuDung = "12 tháng kể từ ngày sản xuất",
            GiaGoc = 410000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = true,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hop-banh-quy-vang.jpg",
            AnhBenTrongUrl = "/anh/san-pham/banh-quy-phap.jpg",
            MoTaChiTiet = "Bao bì hộp thiếc ép kim sang trọng. Vị mặn nhẹ tinh tế của muối biển hòa quyện cùng bơ béo mịn, tuyệt hảo khi thưởng kèm trà nóng đầu xuân.",
            SoLuongTon = 60,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 3,
            MaLoai = 1,
            MaPhanKhuc = 1,
            TenSanPham = "Hộp Thiếc Bánh Quy Langue De Chat Matcha",
            DuongDan = "banh-quy-langue-de-chat-matcha",
            XuatXu = "Nhật Bản",
            ThanhPhan = "Lòng trắng trứng, bột mì, bơ tươi, bột matcha Uji, socola trắng.",
            CanhBaoDiUng = "Chứa trứng, sữa, lúa mì và đậu nành.",
            TrongLuongGram = 240,
            HanSuDung = "9 tháng kể từ ngày sản xuất",
            GiaGoc = 315000,
            GiaKhuyenMai = 275000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hop-matcha-xanh.jpg",
            AnhBenTrongUrl = "/anh/san-pham/banh-matcha-nhat.jpg",
            MoTaChiTiet = "Hộp thiếc xanh ngọc bích họa tiết hoa anh đào dát vàng. Bên trong là những chiếc bánh kẹp kem matcha thanh mát từ Kyoto.",
            SoLuongTon = 110,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 4,
            MaLoai = 2,
            MaPhanKhuc = 3,
            TenSanPham = "Hộp Nhung Socola Praline Bỉ 24 Viên",
            DuongDan = "hop-socola-praline-bi-24-vien",
            XuatXu = "Bỉ",
            ThanhPhan = "Bơ cacao, cacao nguyên chất 55%, hạt phỉ rang, kem tươi, sữa bột nguyên kem.",
            CanhBaoDiUng = "Chứa sữa, hạt phỉ và lecithin đậu nành.",
            TrongLuongGram = 300,
            HanSuDung = "10 tháng kể từ ngày sản xuất",
            GiaGoc = 720000,
            GiaKhuyenMai = 620000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hop-socola-nhung.jpg",
            AnhBenTrongUrl = "/anh/san-pham/socola-y.jpg",
            MoTaChiTiet = "Hộp nhung đỏ rượu vang ép kim nơ lụa thủ công. Bên trong là bộ sưu tập 24 viên praline Bỉ tạo hình nghệ thuật.",
            SoLuongTon = 45,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 5,
            MaLoai = 2,
            MaPhanKhuc = 3,
            TenSanPham = "Hộp Socola Truffle Vàng 72% Cacao",
            DuongDan = "socola-truffle-vang-72-cacao",
            XuatXu = "Thụy Sĩ",
            ThanhPhan = "Khối cacao 72%, bơ cacao, kem sữa, bột cacao phủ ngoài, chiết xuất vani Madagascar.",
            CanhBaoDiUng = "Chứa sữa. Có thể chứa vết các loại hạt cây.",
            TrongLuongGram = 250,
            HanSuDung = "9 tháng kể từ ngày sản xuất",
            GiaGoc = 780000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = true,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hop-socola-nhung.jpg",
            AnhBenTrongUrl = "/anh/san-pham/socola-thuy-si.jpg",
            MoTaChiTiet = "Vỏ hộp nhung cao cấp sang trọng. Hương cacao đậm sâu, hậu vị đắng thanh tan chậm nơi đầu lưỡi đúng chuẩn nghệ nhân Thụy Sĩ.",
            SoLuongTon = 38,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 6,
            MaLoai = 2,
            MaPhanKhuc = 2,
            TenSanPham = "Hộp Socola Hạt Phỉ Gianduja Milan",
            DuongDan = "socola-hat-phi-gianduja-milan",
            XuatXu = "Ý",
            ThanhPhan = "Socola sữa, hạt phỉ Piedmont 30%, đường, bơ cacao, vani.",
            CanhBaoDiUng = "Chứa hạt phỉ, sữa và đậu nành.",
            TrongLuongGram = 220,
            HanSuDung = "12 tháng kể từ ngày sản xuất",
            GiaGoc = 480000,
            GiaKhuyenMai = 415000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/socola-bi.jpg",
            AnhBenTrongUrl = "/anh/san-pham/socola-y.jpg",
            MoTaChiTiet = "Hộp quà socola nhập khẩu thiết kế thanh lịch. Bên trong là từng viên Gianduja béo ngậy vị hạt phỉ rang thơm.",
            SoLuongTon = 72,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 7,
            MaLoai = 3,
            MaPhanKhuc = 1,
            TenSanPham = "Hộp Kẹo Nougat Hạnh Nhân Nam Việt Quất",
            DuongDan = "keo-nougat-hanh-nhan-nam-viet-quat",
            XuatXu = "Đài Loan",
            ThanhPhan = "Mạch nha, sữa bột New Zealand, lòng trắng trứng, hạnh nhân rang, nam việt quất sấy.",
            CanhBaoDiUng = "Chứa sữa, trứng và hạnh nhân.",
            TrongLuongGram = 280,
            HanSuDung = "8 tháng kể từ ngày sản xuất",
            GiaGoc = 275000,
            GiaKhuyenMai = 239000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = true,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hop-banh-quy-do.jpg",
            AnhBenTrongUrl = "/anh/san-pham/keo-nougat.jpg",
            MoTaChiTiet = "Hộp quà đỏ ánh kim rực rỡ. Bên trong là kẹo nougat sữa mềm dẻo ít ngọt, đầy đặn hạt hạnh nhân và quả mọng.",
            SoLuongTon = 140,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 8,
            MaLoai = 3,
            MaPhanKhuc = 1,
            TenSanPham = "Hộp Kẹo Dẻo Trái Cây Nhật Đào & Yuzu",
            DuongDan = "keo-deo-trai-cay-nhat-dao-yuzu",
            XuatXu = "Nhật Bản",
            ThanhPhan = "Nước ép đào trắng, tinh chất vỏ cam yuzu, đường, pectin thực vật.",
            CanhBaoDiUng = "Không chứa gluten. Sản xuất trên dây chuyền có sử dụng sữa.",
            TrongLuongGram = 180,
            HanSuDung = "12 tháng kể từ ngày sản xuất",
            GiaGoc = 195000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hop-hat-kem.jpg",
            AnhBenTrongUrl = "/anh/san-pham/keo-trai-cay.jpg",
            MoTaChiTiet = "Hộp bát giác kem ngà trang nhã. Hương trái cây Nhật tươi mát, dễ thương cho bàn tiếp khách ngày Tết.",
            SoLuongTon = 160,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 9,
            MaLoai = 3,
            MaPhanKhuc = 2,
            TenSanPham = "Hộp Kẹo Caramel Muối Bơ Sữa Normandy",
            DuongDan = "keo-caramel-muoi-bo-sua-normandy",
            XuatXu = "Pháp",
            ThanhPhan = "Kem tươi Normandy, bơ mặn, đường mía nâu, siro glucose, muối Guérande.",
            CanhBaoDiUng = "Chứa sữa.",
            TrongLuongGram = 200,
            HanSuDung = "14 tháng kể từ ngày sản xuất",
            GiaGoc = 320000,
            GiaKhuyenMai = 285000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hop-banh-quy-vang.jpg",
            AnhBenTrongUrl = "/anh/san-pham/keo-nougat.jpg",
            MoTaChiTiet = "Hộp thiếc vàng sang trọng. Viên caramel mềm béo nấu chậm trong nồi đồng truyền thống vùng Normandy.",
            SoLuongTon = 64,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 10,
            MaLoai = 4,
            MaPhanKhuc = 2,
            TenSanPham = "Hộp Thiếc Hạt Macca Úc Nứt Vỏ Rang Mộc 350g",
            DuongDan = "hat-macca-uc-nut-vo-rang-moc-350g",
            XuatXu = "Úc",
            ThanhPhan = "100% nhân hạt macca tuyển chọn vùng Queensland, không muối, không chất bảo quản.",
            CanhBaoDiUng = "Chứa hạt cây (macca).",
            TrongLuongGram = 350,
            HanSuDung = "12 tháng kể từ ngày sản xuất",
            GiaGoc = 385000,
            GiaKhuyenMai = 335000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hop-hat-do.jpg",
            AnhBenTrongUrl = "/anh/san-pham/hat-macca.jpg",
            MoTaChiTiet = "Hộp thiếc tròn đỏ rượu vang ép kim cầu kỳ. Bên trong là hạt macca Úc to đều, béo giòn tự nhiên kèm dụng cụ tách vỏ.",
            SoLuongTon = 95,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 11,
            MaLoai = 4,
            MaPhanKhuc = 3,
            TenSanPham = "Hộp Thiếc Hạt Dẻ Cười California",
            DuongDan = "hat-de-cuoi-california-hop-thiec",
            XuatXu = "Mỹ",
            ThanhPhan = "Hạt dẻ cười nguyên vỏ 99%, muối biển tinh khiết 1%.",
            CanhBaoDiUng = "Chứa hạt dẻ cười (pistachio).",
            TrongLuongGram = 380,
            HanSuDung = "12 tháng kể từ ngày sản xuất",
            GiaGoc = 460000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = false,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hop-matcha-xanh.jpg",
            AnhBenTrongUrl = "/anh/san-pham/hat-de-cuoi.jpg",
            MoTaChiTiet = "Hộp thiếc xanh ngọc ép kim sang trọng. Hạt nở đều xanh mướt, rang khô giữ trọn vị ngọt bùi tự nhiên.",
            SoLuongTon = 70,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 12,
            MaLoai = 4,
            MaPhanKhuc = 2,
            TenSanPham = "Hộp Thiếc Hạnh Nhân Rang Bơ Mật Ong Jeju",
            DuongDan = "hanh-nhan-rang-bo-mat-ong-jeju",
            XuatXu = "Hàn Quốc",
            ThanhPhan = "Hạnh nhân Mỹ, bơ tươi, mật ong hoa dại đảo Jeju, đường nâu.",
            CanhBaoDiUng = "Chứa hạnh nhân và sữa.",
            TrongLuongGram = 280,
            HanSuDung = "10 tháng kể từ ngày sản xuất",
            GiaGoc = 265000,
            GiaKhuyenMai = 229000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hop-hat-kem.jpg",
            AnhBenTrongUrl = "/anh/san-pham/hanh-nhan.jpg",
            MoTaChiTiet = "Hộp thiếc bát giác kem ngà lót lụa đỏ. Bên trong là hạnh nhân áo bơ mật ong vàng óng, giòn rụm thơm dịu.",
            SoLuongTon = 125,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 13,
            MaLoai = 5,
            MaPhanKhuc = 3,
            TenSanPham = "Hộp Sơn Mài Trà Ô Long Alishan",
            DuongDan = "tra-o-long-alishan-hop-son-mai",
            XuatXu = "Đài Loan",
            ThanhPhan = "100% búp trà ô long núi cao Alishan thu hoạch vụ đông.",
            CanhBaoDiUng = "Không chứa chất gây dị ứng phổ biến.",
            TrongLuongGram = 150,
            HanSuDung = "24 tháng kể từ ngày sản xuất",
            GiaGoc = 620000,
            GiaKhuyenMai = 549000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hop-tra-son-mai.jpg",
            AnhBenTrongUrl = "/anh/san-pham/matcha-uji.jpg",
            MoTaChiTiet = "Hũ trà sơn mài đỏ rượu vang núm đồng tinh xảo. Nước trà vàng trong, hương hoa lan dịu nhẹ và hậu ngọt sâu.",
            SoLuongTon = 42,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 14,
            MaLoai = 5,
            MaPhanKhuc = 2,
            TenSanPham = "Lon Thiếc Trà Hoa Hồng & Quả Mọng Anh Quốc",
            DuongDan = "tra-hoa-hong-qua-mong-anh-quoc",
            XuatXu = "Anh",
            ThanhPhan = "Hồng trà Ceylon, cánh hoa hồng Damask, vỏ cam khô, hương quả mọng tự nhiên.",
            CanhBaoDiUng = "Không chứa chất gây dị ứng phổ biến.",
            TrongLuongGram = 120,
            HanSuDung = "24 tháng kể từ ngày sản xuất",
            GiaGoc = 390000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hop-tra-son-mai.jpg",
            AnhBenTrongUrl = "/anh/san-pham/tra-anh.jpg",
            MoTaChiTiet = "Lon thiếc họa tiết hoàng gia sang trọng, mang phong vị tiệc trà chiều London ấm áp ngày đầu năm.",
            SoLuongTon = 58,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 15,
            MaLoai = 5,
            MaPhanKhuc = 2,
            TenSanPham = "Hộp Thiếc Bột Matcha Nghiền Đá Uji",
            DuongDan = "bot-matcha-nghien-da-uji-cao-cap",
            XuatXu = "Nhật Bản",
            ThanhPhan = "100% lá trà Tencha vùng Uji nghiền chậm bằng cối đá granite.",
            CanhBaoDiUng = "Không chứa chất gây dị ứng phổ biến.",
            TrongLuongGram = 80,
            HanSuDung = "12 tháng kể từ ngày sản xuất",
            GiaGoc = 430000,
            GiaKhuyenMai = 385000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hop-matcha-xanh.jpg",
            AnhBenTrongUrl = "/anh/san-pham/matcha-uji.jpg",
            MoTaChiTiet = "Hộp thiếc xanh ngọc dát vàng chống ẩm tuyệt đối. Sắc xanh ngọc bích tự nhiên, vị umami đậm đà không chát gắt.",
            SoLuongTon = 50,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 16,
            MaLoai = 6,
            MaPhanKhuc = 1,
            TenSanPham = "Hộp Bánh Xốp Wafer Kem Hạt Phỉ Ý",
            DuongDan = "banh-xop-wafer-kem-hat-phi-y",
            XuatXu = "Ý",
            ThanhPhan = "Bột mì, dầu dừa, đường, hạt phỉ rang 12%, bột whey, cacao ít béo.",
            CanhBaoDiUng = "Chứa lúa mì, sữa, hạt phỉ và đậu nành.",
            TrongLuongGram = 250,
            HanSuDung = "15 tháng kể từ ngày sản xuất",
            GiaGoc = 215000,
            GiaKhuyenMai = 185000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hop-hat-kem.jpg",
            AnhBenTrongUrl = "/anh/san-pham/banh-wafer.jpg",
            MoTaChiTiet = "Hộp quà trang nhã gọn đẹp. Năm lớp bánh xốp siêu giòn xen kẽ kem hạt phỉ Ý mịn màng.",
            SoLuongTon = 180,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 17,
            MaLoai = 6,
            MaPhanKhuc = 2,
            TenSanPham = "Hộp Bánh Quế Cuộn Socola Đen Đức",
            DuongDan = "banh-que-cuon-phu-socola-den-duc",
            XuatXu = "Đức",
            ThanhPhan = "Bột mì, socola đen 42%, bơ, đường, trứng, hương quế tự nhiên.",
            CanhBaoDiUng = "Chứa lúa mì, sữa, trứng và đậu nành.",
            TrongLuongGram = 260,
            HanSuDung = "12 tháng kể từ ngày sản xuất",
            GiaGoc = 345000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hop-banh-quy-vang.jpg",
            AnhBenTrongUrl = "/anh/san-pham/banh-wafer.jpg",
            MoTaChiTiet = "Vỏ quế giòn rụm thơm nồng nhúng trong socola đen mịn bóng, đóng hộp thiếc Tết cao cấp.",
            SoLuongTon = 68,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 18,
            MaLoai = 6,
            MaPhanKhuc = 3,
            TenSanPham = "Hộp Bánh Xốp Mille-Feuille Bơ Vani",
            DuongDan = "hop-banh-xop-mille-feuille-bo-vani",
            XuatXu = "Nhật Bản",
            ThanhPhan = "Bột mì, bơ lên men Hokkaido, socola sữa, hạt vani, kem phô mai.",
            CanhBaoDiUng = "Chứa lúa mì, sữa, trứng và đậu nành.",
            TrongLuongGram = 310,
            HanSuDung = "6 tháng kể từ ngày sản xuất",
            GiaGoc = 580000,
            GiaKhuyenMai = 515000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hop-banh-quy-do.jpg",
            AnhBenTrongUrl = "/anh/san-pham/mille-feuille.jpg",
            MoTaChiTiet = "Hộp quà đỏ rượu vang ép kim sang trọng. Bên trong là bánh ngàn lớp Hokkaido phủ socola lụa tinh tế.",
            SoLuongTon = 52,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 19,
            MaLoai = 4,
            MaPhanKhuc = 2,
            TenSanPham = "Hộp Thiếc Hạt Điều Vỏ Lụa Rang Củi W240",
            DuongDan = "hat-dieu-vo-lua-rang-cui-hop-thiec",
            XuatXu = "Việt Nam (Xuất khẩu)",
            ThanhPhan = "Hạt điều Bình Phước size lớn W240 (99%), muối biển tinh khiết (1%).",
            CanhBaoDiUng = "Chứa hạt điều (cashew).",
            TrongLuongGram = 360,
            HanSuDung = "12 tháng kể từ ngày sản xuất",
            GiaGoc = 350000,
            GiaKhuyenMai = 299000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = true,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hop-hat-do.jpg",
            AnhBenTrongUrl = "/anh/san-pham/hat-macca.jpg",
            MoTaChiTiet = "Hộp thiếc tròn ép kim đỏ rượu vang cao cấp. Hạt điều rang củi giòn rụm, thơm bùi đậm vị, không dầu chiên.",
            SoLuongTon = 115,
            TrangThaiHienThi = true
        });

        return danhSach;
    }

    public static List<VoHopQua> LayDanhSachVoHopMau()
    {
        List<VoHopQua> danhSach = new List<VoHopQua>();

        danhSach.Add(new VoHopQua
        {
            MaVoHop = 1,
            TenVoHop = "Hộp Xuân An Khang (4 Ngăn)",
            MoTa = "Hộp nhung đỏ rượu vang kèm túi xách đồng bộ, nơ lụa vàng ép kim Tết 2027.",
            SoNganToiDa = 4,
            TrongLuongToiDaGram = 1500,
            GiaVoHop = 120000,
            AnhUrl = "/anh/hop-qua/hop-4-ngan.jpg"
        });
        danhSach.Add(new VoHopQua
        {
            MaVoHop = 2,
            TenVoHop = "Hộp Phú Quý Đoàn Viên (6 Ngăn)",
            MoTa = "Hộp cứng hai tầng lót nhung đỏ, có ngăn riêng đặt thiệp chúc Tết viết tay.",
            SoNganToiDa = 6,
            TrongLuongToiDaGram = 2400,
            GiaVoHop = 220000,
            AnhUrl = "/anh/hop-qua/hop-6-ngan.jpg"
        });
        danhSach.Add(new VoHopQua
        {
            MaVoHop = 3,
            TenVoHop = "Rương Hoàng Kim Doanh Nghiệp (8 Ngăn)",
            MoTa = "Rương sơn mài cao cấp khóa đồng, thích hợp làm quà tặng đối tác VIP.",
            SoNganToiDa = 8,
            TrongLuongToiDaGram = 3600,
            GiaVoHop = 480000,
            AnhUrl = "/anh/hop-qua/hop-8-ngan.jpg"
        });

        return danhSach;
    }

    public static List<ComboMau> LayDanhSachComboMau()
    {
        List<ComboMau> danhSach = new List<ComboMau>();

        danhSach.Add(new ComboMau
        {
            MaCombo = 1,
            TenCombo = "Combo All-in-One Lộc Xuân 4 Hộp",
            DuongDan = "combo-loc-xuan-nhe-nhang",
            MaVoHop = 1,
            MoTa = "Trọn bộ hộp nhung đỏ gồm 4 hộp thiếc: Bánh matcha, Kẹo nougat, Hạnh nhân mật ong và Hạt điều rang củi.",
            GiaCombo = 1090000,
            AnhUrl = "/anh/hop-qua/combo-loc-xuan.jpg",
            DanhSachChiTiet = new List<ChiTietComboMau>
            {
                new ChiTietComboMau { MaChiTiet = 1, MaCombo = 1, MaSanPham = 3, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 2, MaCombo = 1, MaSanPham = 19, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 3, MaCombo = 1, MaSanPham = 12, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 4, MaCombo = 1, MaSanPham = 7, SoLuong = 1 }
            }
        });
        danhSach.Add(new ComboMau
        {
            MaCombo = 2,
            TenCombo = "Combo All-in-One Trà Bánh Hoàng Gia",
            DuongDan = "combo-tra-banh-hoang-gia",
            MaVoHop = 2,
            MoTa = "Set quà biếu gia đình gồm các hộp thiếc lớn: Bánh quy Đan Mạch, Macca Úc, Trà sơn mài Alishan và Hạt dẻ cười.",
            GiaCombo = 1950000,
            AnhUrl = "/anh/hop-qua/combo-hoang-gia.jpg",
            DanhSachChiTiet = new List<ChiTietComboMau>
            {
                new ChiTietComboMau { MaChiTiet = 5, MaCombo = 2, MaSanPham = 1, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 6, MaCombo = 2, MaSanPham = 10, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 7, MaCombo = 2, MaSanPham = 13, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 8, MaCombo = 2, MaSanPham = 11, SoLuong = 1 }
            }
        });
        danhSach.Add(new ComboMau
        {
            MaCombo = 3,
            TenCombo = "Combo All-in-One Nghệ Nhân Socola",
            DuongDan = "combo-nghe-nhan-socola",
            MaVoHop = 2,
            MoTa = "Bộ hộp nhung sang trọng dành cho tín đồ cacao: Praline Bỉ, Truffle Thụy Sĩ và Gianduja Ý.",
            GiaCombo = 2090000,
            AnhUrl = "/anh/hop-qua/combo-socola.jpg",
            DanhSachChiTiet = new List<ChiTietComboMau>
            {
                new ChiTietComboMau { MaChiTiet = 9, MaCombo = 3, MaSanPham = 4, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 10, MaCombo = 3, MaSanPham = 5, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 11, MaCombo = 3, MaSanPham = 6, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 12, MaCombo = 3, MaSanPham = 17, SoLuong = 1 }
            }
        });
        danhSach.Add(new ComboMau
        {
            MaCombo = 4,
            TenCombo = "Combo All-in-One Thịnh Vượng VIP",
            DuongDan = "combo-thinh-vuong-vip-2027",
            MaVoHop = 3,
            MoTa = "Rương quà doanh nghiệp VIP đóng sẵn gồm 6 hộp thiếc & nhung nhập khẩu cao cấp, thắt ruy băng vàng kim.",
            GiaCombo = 3650000,
            AnhUrl = "/anh/hop-qua/combo-vip.jpg",
            DanhSachChiTiet = new List<ChiTietComboMau>
            {
                new ChiTietComboMau { MaChiTiet = 13, MaCombo = 4, MaSanPham = 1, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 14, MaCombo = 4, MaSanPham = 4, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 15, MaCombo = 4, MaSanPham = 10, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 16, MaCombo = 4, MaSanPham = 11, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 17, MaCombo = 4, MaSanPham = 13, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 18, MaCombo = 4, MaSanPham = 19, SoLuong = 1 }
            }
        });

        return danhSach;
    }

    public static void KhoiTaoDatabaseNeuTrong(BoBoiCanhDuLieu boiCanh)
    {
        if (boiCanh.BangLoaiSanPham.Any())
        {
            return;
        }

        List<LoaiSanPham> danhSachLoai = LayDanhSachLoaiMau();
        for (int i = 0; i < danhSachLoai.Count; i++)
        {
            danhSachLoai[i].MaLoai = 0;
            boiCanh.BangLoaiSanPham.Add(danhSachLoai[i]);
        }

        List<PhanKhuc> danhSachPhanKhuc = LayDanhSachPhanKhucMau();
        for (int i = 0; i < danhSachPhanKhuc.Count; i++)
        {
            danhSachPhanKhuc[i].MaPhanKhuc = 0;
            boiCanh.BangPhanKhuc.Add(danhSachPhanKhuc[i]);
        }

        boiCanh.SaveChanges();

        Dictionary<string, int> banDoLoai = new Dictionary<string, int>();
        List<LoaiSanPham> loaiDaLuu = boiCanh.BangLoaiSanPham.ToList();
        for (int i = 0; i < loaiDaLuu.Count; i++)
        {
            banDoLoai[loaiDaLuu[i].DuongDan] = loaiDaLuu[i].MaLoai;
        }

        Dictionary<string, int> banDoPhanKhuc = new Dictionary<string, int>();
        List<PhanKhuc> phanKhucDaLuu = boiCanh.BangPhanKhuc.ToList();
        for (int i = 0; i < phanKhucDaLuu.Count; i++)
        {
            banDoPhanKhuc[phanKhucDaLuu[i].DuongDan] = phanKhucDaLuu[i].MaPhanKhuc;
        }

        List<LoaiSanPham> loaiMauGoc = LayDanhSachLoaiMau();
        List<PhanKhuc> phanKhucMauGoc = LayDanhSachPhanKhucMau();

        List<SanPham> danhSachSanPham = LayDanhSachSanPhamMau();
        for (int i = 0; i < danhSachSanPham.Count; i++)
        {
            SanPham sp = danhSachSanPham[i];
            int maLoaiGoc = sp.MaLoai;
            int maPhanKhucGoc = sp.MaPhanKhuc;

            for (int j = 0; j < loaiMauGoc.Count; j++)
            {
                if (loaiMauGoc[j].MaLoai == maLoaiGoc)
                {
                    sp.MaLoai = banDoLoai[loaiMauGoc[j].DuongDan];
                    break;
                }
            }

            for (int j = 0; j < phanKhucMauGoc.Count; j++)
            {
                if (phanKhucMauGoc[j].MaPhanKhuc == maPhanKhucGoc)
                {
                    sp.MaPhanKhuc = banDoPhanKhuc[phanKhucMauGoc[j].DuongDan];
                    break;
                }
            }

            sp.MaSanPham = 0;
            boiCanh.BangSanPham.Add(sp);
        }

        List<VoHopQua> danhSachVoHop = LayDanhSachVoHopMau();
        for (int i = 0; i < danhSachVoHop.Count; i++)
        {
            danhSachVoHop[i].MaVoHop = 0;
            boiCanh.BangVoHopQua.Add(danhSachVoHop[i]);
        }

        boiCanh.SaveChanges();
    }
}
