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
            TenLoai = "BÃ¡nh Quy BÆ¡ Nháº­p Kháº©u",
            DuongDan = "banh-quy-bo",
            MoTaNgan = "Há»™p thiáº¿c bÃ¡nh quy bÆ¡ Äan Máº¡ch, PhÃ¡p vÃ  Nháº­t Báº£n thÆ¡m bÃ©o cho bÃ n trÃ  Táº¿t.",
            LaLoaiMoi = false,
            ThuTuHienThi = 1
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 2,
            TenLoai = "Socola Nghá»‡ NhÃ¢n",
            DuongDan = "socola-nghe-nhan",
            MoTaNgan = "Praline Bá»‰, Truffle Thá»¥y SÄ© vÃ  Nama cacao nguyÃªn cháº¥t tinh tuyá»ƒn.",
            LaLoaiMoi = false,
            ThuTuHienThi = 2
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 3,
            TenLoai = "Káº¹o Má»m & Nougat",
            DuongDan = "keo-mem-nougat",
            MoTaNgan = "Káº¹o háº¡nh nhÃ¢n sá»¯a ÄÃ i Loan, káº¹o trÃ¡i cÃ¢y Nháº­t Báº£n vÃ  caramel PhÃ¡p.",
            LaLoaiMoi = true,
            ThuTuHienThi = 3
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 4,
            TenLoai = "Háº¡t Dinh DÆ°á»¡ng Rang Má»™c",
            DuongDan = "hat-dinh-duong",
            MoTaNgan = "Macca Ãšc, háº¡t dáº» cÆ°á»i Má»¹ vÃ  háº¡nh nhÃ¢n rang bÆ¡ máº­t ong Ã­t Ä‘Æ°á»ng.",
            LaLoaiMoi = false,
            ThuTuHienThi = 4
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 5,
            TenLoai = "TrÃ  & Matcha ThÆ°á»Ÿng XuÃ¢n",
            DuongDan = "tra-matcha",
            MoTaNgan = "TrÃ  Ã´ long ÄÃ i Loan, matcha Uji vÃ  trÃ  hoa há»“ng Anh Quá»‘c káº¿t há»£p cÃ¹ng bÃ¡nh.",
            LaLoaiMoi = true,
            ThuTuHienThi = 5
        });
        danhSach.Add(new LoaiSanPham
        {
            MaLoai = 6,
            TenLoai = "BÃ¡nh Trung Gian & Wafer",
            DuongDan = "banh-wafer",
            MoTaNgan = "BÃ¡nh xá»‘p phá»§ kem háº¡t phá»‰ Ã vÃ  bÃ¡nh quáº¿ cuá»™n giÃ²n tan cao cáº¥p.",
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
            TenPhanKhuc = "Phá»• thÃ´ng",
            DuongDan = "pho-thong",
            MoTa = "Thiáº¿t káº¿ tráº» trung, giÃ¡ dá»… tiáº¿p cáº­n, phÃ¹ há»£p biáº¿u báº¡n bÃ¨ vÃ  gia Ä‘Ã¬nh."
        });
        danhSach.Add(new PhanKhuc
        {
            MaPhanKhuc = 2,
            TenPhanKhuc = "Cao cáº¥p",
            DuongDan = "cao-cap",
            MoTa = "NguyÃªn liá»‡u tuyá»ƒn chá»n tá»« chÃ¢u Ã‚u vÃ  Nháº­t Báº£n, há»™p thiáº¿c Ã©p kim sang trá»ng."
        });
        danhSach.Add(new PhanKhuc
        {
            MaPhanKhuc = 3,
            TenPhanKhuc = "Doanh nghiá»‡p VIP",
            DuongDan = "doanh-nghiep-vip",
            MoTa = "DÃ²ng phiÃªn báº£n giá»›i háº¡n Táº¿t 2027, phÃ¹ há»£p tri Ã¢n Ä‘á»‘i tÃ¡c vÃ  khÃ¡ch hÃ ng VIP."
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
            TenSanPham = "BÃ¡nh Quy BÆ¡ HoÃ ng Gia Äan Máº¡ch 454g",
            DuongDan = "banh-quy-bo-hoang-gia-dan-mach-454g",
            XuatXu = "Äan Máº¡ch",
            ThanhPhan = "Bá»™t mÃ¬, bÆ¡ láº¡t Äan Máº¡ch 26%, Ä‘Æ°á»ng mÃ­a, trá»©ng gÃ  tÆ°Æ¡i, vani tá»± nhiÃªn, muá»‘i biá»ƒn.",
            CanhBaoDiUng = "Chá»©a lÃºa mÃ¬, sá»¯a vÃ  trá»©ng. CÃ³ thá»ƒ chá»©a váº¿t háº¡nh nhÃ¢n.",
            TrongLuongGram = 454,
            HanSuDung = "18 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 420000,
            GiaKhuyenMai = 365000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/banh-quy-dan-mach.jpg",
            MoTaChiTiet = "Há»™p thiáº¿c Ä‘á» rÆ°á»£u vang Ã©p kim phiÃªn báº£n Táº¿t 2027. Tá»«ng chiáº¿c bÃ¡nh giÃ²n rá»¥m, dáº­y mÃ¹i bÆ¡ lÃªn men truyá»n thá»‘ng Äan Máº¡ch.",
            SoLuongTon = 85,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 2,
            MaLoai = 1,
            MaPhanKhuc = 2,
            TenSanPham = "BÃ¡nh Quy BÆ¡ Muá»‘i Biá»ƒn Bretagne",
            DuongDan = "banh-quy-bo-muoi-bien-bretagne",
            XuatXu = "PhÃ¡p",
            ThanhPhan = "Bá»™t mÃ¬ PhÃ¡p, bÆ¡ Bretagne 28%, Ä‘Æ°á»ng, muá»‘i biá»ƒn Fleur de Sel, lÃ²ng Ä‘á» trá»©ng.",
            CanhBaoDiUng = "Chá»©a gluten, sá»¯a vÃ  trá»©ng.",
            TrongLuongGram = 320,
            HanSuDung = "12 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 390000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = true,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/banh-quy-phap.jpg",
            MoTaChiTiet = "Vá»‹ máº·n nháº¹ tinh táº¿ cá»§a muá»‘i biá»ƒn hÃ²a quyá»‡n cÃ¹ng bÆ¡ bÃ©o má»‹n, dÃ¹ng tuyá»‡t vá»i kÃ¨m trÃ  nÃ³ng Ä‘áº§u xuÃ¢n.",
            SoLuongTon = 60,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 3,
            MaLoai = 1,
            MaPhanKhuc = 1,
            TenSanPham = "BÃ¡nh Quy Langue De Chat Matcha",
            DuongDan = "banh-quy-langue-de-chat-matcha",
            XuatXu = "Nháº­t Báº£n",
            ThanhPhan = "LÃ²ng tráº¯ng trá»©ng, bá»™t mÃ¬, bÆ¡ tÆ°Æ¡i, bá»™t matcha Uji, socola tráº¯ng.",
            CanhBaoDiUng = "Chá»©a trá»©ng, sá»¯a, lÃºa mÃ¬ vÃ  Ä‘áº­u nÃ nh.",
            TrongLuongGram = 240,
            HanSuDung = "9 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 295000,
            GiaKhuyenMai = 259000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/banh-matcha-nhat.jpg",
            MoTaChiTiet = "Lá»›p bÃ¡nh má»ng giÃ²n tan káº¹p nhÃ¢n kem socola tráº¯ng thanh mÃ¡t, mang hÆ°Æ¡ng trÃ  xanh Ä‘áº·c trÆ°ng vÃ¹ng Kyoto.",
            SoLuongTon = 110,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 4,
            MaLoai = 2,
            MaPhanKhuc = 3,
            TenSanPham = "Há»™p Socola Praline Bá»‰ 24 ViÃªn",
            DuongDan = "hop-socola-praline-bi-24-vien",
            XuatXu = "Bá»‰",
            ThanhPhan = "BÆ¡ cacao, cacao nguyÃªn cháº¥t 55%, háº¡t phá»‰ rang, kem tÆ°Æ¡i, sá»¯a bá»™t nguyÃªn kem.",
            CanhBaoDiUng = "Chá»©a sá»¯a, háº¡t phá»‰ vÃ  lecithin Ä‘áº­u nÃ nh.",
            TrongLuongGram = 300,
            HanSuDung = "10 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 680000,
            GiaKhuyenMai = 590000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/socola-bi.jpg",
            MoTaChiTiet = "Bá»™ sÆ°u táº­p 24 viÃªn praline thá»§ cÃ´ng táº¡o hÃ¬nh nghá»‡ thuáº­t, Ä‘Ã³ng há»™p nam chÃ¢m viá»n vÃ ng sang trá»ng.",
            SoLuongTon = 45,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 5,
            MaLoai = 2,
            MaPhanKhuc = 3,
            TenSanPham = "Socola Truffle VÃ ng 72% Cacao",
            DuongDan = "socola-truffle-vang-72-cacao",
            XuatXu = "Thá»¥y SÄ©",
            ThanhPhan = "Khá»‘i cacao 72%, bÆ¡ cacao, kem sá»¯a, bá»™t cacao phá»§ ngoÃ i, chiáº¿t xuáº¥t vani Madagascar.",
            CanhBaoDiUng = "Chá»©a sá»¯a. CÃ³ thá»ƒ chá»©a váº¿t cÃ¡c loáº¡i háº¡t cÃ¢y.",
            TrongLuongGram = 250,
            HanSuDung = "9 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 750000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = true,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/socola-thuy-si.jpg",
            MoTaChiTiet = "HÆ°Æ¡ng cacao Ä‘áº­m sÃ¢u, háº­u vá»‹ Ä‘áº¯ng thanh vÃ  tan cháº­m nÆ¡i Ä‘áº§u lÆ°á»¡i Ä‘Ãºng chuáº©n nghá»‡ nhÃ¢n Thá»¥y SÄ©.",
            SoLuongTon = 38,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 6,
            MaLoai = 2,
            MaPhanKhuc = 2,
            TenSanPham = "Socola Háº¡t Phá»‰ Gianduja Milan",
            DuongDan = "socola-hat-phi-gianduja-milan",
            XuatXu = "Ã",
            ThanhPhan = "Socola sá»¯a, háº¡t phá»‰ Piedmont 30%, Ä‘Æ°á»ng, bÆ¡ cacao, vani.",
            CanhBaoDiUng = "Chá»©a háº¡t phá»‰, sá»¯a vÃ  Ä‘áº­u nÃ nh.",
            TrongLuongGram = 220,
            HanSuDung = "12 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 460000,
            GiaKhuyenMai = 399000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/socola-y.jpg",
            MoTaChiTiet = "ViÃªn Gianduja bÃ©o ngáº­y vá»‹ háº¡t phá»‰ rang thÆ¡m, gÃ³i giáº¥y Ã¡nh kim tinh táº¿ ráº¥t há»£p bÃ y mÃ¢m bÃ¡nh Táº¿t.",
            SoLuongTon = 72,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 7,
            MaLoai = 3,
            MaPhanKhuc = 1,
            TenSanPham = "Káº¹o Nougat Háº¡nh NhÃ¢n Nam Viá»‡t Quáº¥t",
            DuongDan = "keo-nougat-hanh-nhan-nam-viet-quat",
            XuatXu = "ÄÃ i Loan",
            ThanhPhan = "Máº¡ch nha, sá»¯a bá»™t New Zealand, lÃ²ng tráº¯ng trá»©ng, háº¡nh nhÃ¢n rang, nam viá»‡t quáº¥t sáº¥y.",
            CanhBaoDiUng = "Chá»©a sá»¯a, trá»©ng vÃ  háº¡nh nhÃ¢n.",
            TrongLuongGram = 280,
            HanSuDung = "8 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 265000,
            GiaKhuyenMai = 229000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = true,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/keo-nougat.jpg",
            MoTaChiTiet = "Äá»™ má»m dáº»o vá»«a pháº£i, khÃ´ng dÃ­nh rÄƒng, vá»‹ ngá»t thanh tá»« sá»¯a tÆ°Æ¡i hÃ²a quyá»‡n vá»‹ chua nháº¹ cá»§a quáº£ má»ng.",
            SoLuongTon = 140,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 8,
            MaLoai = 3,
            MaPhanKhuc = 1,
            TenSanPham = "Káº¹o Dáº»o TrÃ¡i CÃ¢y Nháº­t Vá»‹ ÄÃ o & Yuzu",
            DuongDan = "keo-deo-trai-cay-nhat-dao-yuzu",
            XuatXu = "Nháº­t Báº£n",
            ThanhPhan = "NÆ°á»›c Ã©p Ä‘Ã o tráº¯ng, tinh cháº¥t vá» cam yuzu, Ä‘Æ°á»ng, pectin thá»±c váº­t.",
            CanhBaoDiUng = "KhÃ´ng chá»©a gluten. Sáº£n xuáº¥t trÃªn dÃ¢y chuyá»n cÃ³ sá»­ dá»¥ng sá»¯a.",
            TrongLuongGram = 180,
            HanSuDung = "12 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 185000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/keo-trai-cay.jpg",
            MoTaChiTiet = "HÆ°Æ¡ng trÃ¡i cÃ¢y Nháº­t tÆ°Æ¡i mÃ¡t, lá»›p ngoÃ i phá»§ Ä‘Æ°á»ng má»‹n nháº¹ nhÃ ng Ä‘Æ°á»£c cáº£ ngÆ°á»i lá»›n láº«n tráº» nhá» yÃªu thÃ­ch.",
            SoLuongTon = 160,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 9,
            MaLoai = 3,
            MaPhanKhuc = 2,
            TenSanPham = "Káº¹o Caramel Muá»‘i BÆ¡ Sá»¯a Normandy",
            DuongDan = "keo-caramel-muoi-bo-sua-normandy",
            XuatXu = "PhÃ¡p",
            ThanhPhan = "Kem tÆ°Æ¡i Normandy, bÆ¡ máº·n, Ä‘Æ°á»ng mÃ­a nÃ¢u, siro glucose, muá»‘i GuÃ©rande.",
            CanhBaoDiUng = "Chá»©a sá»¯a.",
            TrongLuongGram = 200,
            HanSuDung = "14 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 310000,
            GiaKhuyenMai = 275000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/keo-caramel.jpg",
            MoTaChiTiet = "ViÃªn caramel má»m bÃ©o náº¥u cháº­m trong ná»“i Ä‘á»“ng truyá»n thá»‘ng, thÆ¡m lá»«ng vá»‹ bÆ¡ muá»‘i biá»ƒn vÃ¹ng Normandy.",
            SoLuongTon = 64,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 10,
            MaLoai = 4,
            MaPhanKhuc = 2,
            TenSanPham = "Háº¡t Macca Ãšc Ná»©t Vá» Rang Má»™c 350g",
            DuongDan = "hat-macca-uc-nut-vo-rang-moc-350g",
            XuatXu = "Ãšc",
            ThanhPhan = "100% nhÃ¢n háº¡t macca tuyá»ƒn chá»n vÃ¹ng Queensland, khÃ´ng muá»‘i, khÃ´ng cháº¥t báº£o quáº£n.",
            CanhBaoDiUng = "Chá»©a háº¡t cÃ¢y (macca).",
            TrongLuongGram = 350,
            HanSuDung = "12 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 360000,
            GiaKhuyenMai = 315000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hat-macca.jpg",
            MoTaChiTiet = "Háº¡t to Ä‘á»u, tÃ¡ch vá» dá»… dÃ ng kÃ¨m dá»¥ng cá»¥ chuyÃªn dá»¥ng. Vá»‹ bÃ©o giÃ²n tá»± nhiÃªn, tá»‘t cho sá»©c khá»e gia Ä‘Ã¬nh.",
            SoLuongTon = 95,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 11,
            MaLoai = 4,
            MaPhanKhuc = 3,
            TenSanPham = "Háº¡t Dáº» CÆ°á»i California Há»™p Thiáº¿c",
            DuongDan = "hat-de-cuoi-california-hop-thiec",
            XuatXu = "Má»¹",
            ThanhPhan = "Háº¡t dáº» cÆ°á»i nguyÃªn vá» 99%, muá»‘i biá»ƒn tinh khiáº¿t 1%.",
            CanhBaoDiUng = "Chá»©a háº¡t dáº» cÆ°á»i (pistachio).",
            TrongLuongGram = 380,
            HanSuDung = "12 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 440000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = false,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/hat-de-cuoi.jpg",
            MoTaChiTiet = "Háº¡t ná»Ÿ Ä‘á»u xanh mÆ°á»›t, rang khÃ´ giá»¯ nguyÃªn vá»‹ ngá»t bÃ¹i Ä‘áº·c trÆ°ng, khÃ´ng táº©y tráº¯ng.",
            SoLuongTon = 70,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 12,
            MaLoai = 4,
            MaPhanKhuc = 1,
            TenSanPham = "Háº¡nh NhÃ¢n Rang BÆ¡ Máº­t Ong Jeju",
            DuongDan = "hanh-nhan-rang-bo-mat-ong-jeju",
            XuatXu = "HÃ n Quá»‘c",
            ThanhPhan = "Háº¡nh nhÃ¢n Má»¹, bÆ¡ tÆ°Æ¡i, máº­t ong hoa dáº¡i Ä‘áº£o Jeju, Ä‘Æ°á»ng nÃ¢u.",
            CanhBaoDiUng = "Chá»©a háº¡nh nhÃ¢n vÃ  sá»¯a.",
            TrongLuongGram = 210,
            HanSuDung = "10 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 225000,
            GiaKhuyenMai = 195000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/hanh-nhan.jpg",
            MoTaChiTiet = "Lá»›p Ã¡o bÆ¡ máº­t ong vÃ ng Ã³ng, giÃ²n rá»¥m vÃ  thÆ¡m dá»‹u, mÃ³n Äƒn váº·t cá»±c cuá»‘n dá»‹p sum há»p.",
            SoLuongTon = 125,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 13,
            MaLoai = 5,
            MaPhanKhuc = 3,
            TenSanPham = "TrÃ  Ã” Long Alishan Há»™p SÆ¡n MÃ i",
            DuongDan = "tra-o-long-alishan-hop-son-mai",
            XuatXu = "ÄÃ i Loan",
            ThanhPhan = "100% bÃºp trÃ  Ã´ long nÃºi cao Alishan thu hoáº¡ch vá»¥ Ä‘Ã´ng.",
            CanhBaoDiUng = "KhÃ´ng chá»©a cháº¥t gÃ¢y dá»‹ á»©ng phá»• biáº¿n.",
            TrongLuongGram = 150,
            HanSuDung = "24 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 580000,
            GiaKhuyenMai = 520000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/tra-o-long.jpg",
            MoTaChiTiet = "NÆ°á»›c trÃ  vÃ ng trong sÃ³ng sÃ¡nh, hÆ°Æ¡ng hoa lan dá»‹u nháº¹ vÃ  háº­u ngá»t sÃ¢u, cÃ¢n báº±ng hoÃ n háº£o khi thÆ°á»Ÿng bÃ¡nh.",
            SoLuongTon = 42,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 14,
            MaLoai = 5,
            MaPhanKhuc = 2,
            TenSanPham = "TrÃ  Hoa Há»“ng & Quáº£ Má»ng Anh Quá»‘c",
            DuongDan = "tra-hoa-hong-qua-mong-anh-quoc",
            XuatXu = "Anh",
            ThanhPhan = "Há»“ng trÃ  Ceylon, cÃ¡nh hoa há»“ng Damask, vá» cam khÃ´, hÆ°Æ¡ng quáº£ má»ng tá»± nhiÃªn.",
            CanhBaoDiUng = "KhÃ´ng chá»©a cháº¥t gÃ¢y dá»‹ á»©ng phá»• biáº¿n.",
            TrongLuongGram = 120,
            HanSuDung = "24 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 370000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/tra-anh.jpg",
            MoTaChiTiet = "Lon thiáº¿c há»a tiáº¿t vintage sang trá»ng, mang phong vá»‹ tiá»‡c trÃ  chiá»u London áº¥m Ã¡p ngÃ y Ä‘áº§u nÄƒm.",
            SoLuongTon = 58,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 15,
            MaLoai = 5,
            MaPhanKhuc = 2,
            TenSanPham = "Bá»™t Matcha Nghiá»n ÄÃ¡ Uji Cao Cáº¥p",
            DuongDan = "bot-matcha-nghien-da-uji-cao-cap",
            XuatXu = "Nháº­t Báº£n",
            ThanhPhan = "100% lÃ¡ trÃ  Tencha vÃ¹ng Uji nghiá»n cháº­m báº±ng cá»‘i Ä‘Ã¡ granite.",
            CanhBaoDiUng = "KhÃ´ng chá»©a cháº¥t gÃ¢y dá»‹ á»©ng phá»• biáº¿n.",
            TrongLuongGram = 80,
            HanSuDung = "12 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 410000,
            GiaKhuyenMai = 369000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/matcha-uji.jpg",
            MoTaChiTiet = "Sáº¯c xanh ngá»c bÃ­ch tá»± nhiÃªn, vá»‹ umami Ä‘áº­m Ä‘Ã  vÃ  khÃ´ng chÃ¡t gáº¯t, thÃ­ch há»£p pha trÃ  lá»… hoáº·c latte.",
            SoLuongTon = 50,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 16,
            MaLoai = 6,
            MaPhanKhuc = 1,
            TenSanPham = "BÃ¡nh Xá»‘p Wafer Kem Háº¡t Phá»‰ Ã",
            DuongDan = "banh-xop-wafer-kem-hat-phi-y",
            XuatXu = "Ã",
            ThanhPhan = "Bá»™t mÃ¬, dáº§u dá»«a, Ä‘Æ°á»ng, háº¡t phá»‰ rang 12%, bá»™t whey, cacao Ã­t bÃ©o.",
            CanhBaoDiUng = "Chá»©a lÃºa mÃ¬, sá»¯a, háº¡t phá»‰ vÃ  Ä‘áº­u nÃ nh.",
            TrongLuongGram = 250,
            HanSuDung = "15 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 195000,
            GiaKhuyenMai = 169000,
            DangKhuyenMai = true,
            LaNoiBat = false,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/banh-wafer.jpg",
            MoTaChiTiet = "NÄƒm lá»›p bÃ¡nh xá»‘p siÃªu giÃ²n xen káº½ kem háº¡t phá»‰ má»‹n mÃ ng, há»™p quÃ  gá»n nháº¹ dá»… phá»‘i vÃ o má»i combo.",
            SoLuongTon = 180,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 17,
            MaLoai = 6,
            MaPhanKhuc = 2,
            TenSanPham = "BÃ¡nh Quáº¿ Cuá»™n Phá»§ Socola Äen Äá»©c",
            DuongDan = "banh-que-cuon-phu-socola-den-duc",
            XuatXu = "Äá»©c",
            ThanhPhan = "Bá»™t mÃ¬, socola Ä‘en 42%, bÆ¡, Ä‘Æ°á»ng, trá»©ng, hÆ°Æ¡ng quáº¿ tá»± nhiÃªn.",
            CanhBaoDiUng = "Chá»©a lÃºa mÃ¬, sá»¯a, trá»©ng vÃ  Ä‘áº­u nÃ nh.",
            TrongLuongGram = 260,
            HanSuDung = "12 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 330000,
            GiaKhuyenMai = null,
            DangKhuyenMai = false,
            LaNoiBat = false,
            LaHangMoi = true,
            LaBanChay = false,
            AnhDaiDienUrl = "/anh/san-pham/banh-que-duc.jpg",
            MoTaChiTiet = "Vá» quáº¿ giÃ²n rá»¥m thÆ¡m ná»“ng Ä‘Æ°á»£c nhÃºng ná»­a thanh trong socola Ä‘en má»‹n bÃ³ng chuáº©n vá»‹ Äá»©c.",
            SoLuongTon = 68,
            TrangThaiHienThi = true
        });
        danhSach.Add(new SanPham
        {
            MaSanPham = 18,
            MaLoai = 6,
            MaPhanKhuc = 3,
            TenSanPham = "Há»™p BÃ¡nh Xá»‘p Mille-Feuille BÆ¡ Vani",
            DuongDan = "hop-banh-xop-mille-feuille-bo-vani",
            XuatXu = "Nháº­t Báº£n",
            ThanhPhan = "Bá»™t mÃ¬, bÆ¡ lÃªn men Hokkaido, socola sá»¯a, háº¡t vani, kem phÃ´ mai.",
            CanhBaoDiUng = "Chá»©a lÃºa mÃ¬, sá»¯a, trá»©ng vÃ  Ä‘áº­u nÃ nh.",
            TrongLuongGram = 310,
            HanSuDung = "6 thÃ¡ng ká»ƒ tá»« ngÃ y sáº£n xuáº¥t",
            GiaGoc = 560000,
            GiaKhuyenMai = 499000,
            DangKhuyenMai = true,
            LaNoiBat = true,
            LaHangMoi = false,
            LaBanChay = true,
            AnhDaiDienUrl = "/anh/san-pham/mille-feuille.jpg",
            MoTaChiTiet = "NgÃ n lá»›p ngÃ n vá»‹ vá»›i Ä‘á»™ giÃ²n tan áº¥n tÆ°á»£ng, phá»§ socola lá»¥a bÃ³ng báº©y dÃ nh riÃªng cho há»™p quÃ  Táº¿t cao cáº¥p.",
            SoLuongTon = 52,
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
            TenVoHop = "Há»™p XuÃ¢n An Khang (4 NgÄƒn)",
            MoTa = "Há»™p giáº¥y má»¹ thuáº­t Ä‘á» rÆ°á»£u vang kÃ¨m tÃºi xÃ¡ch Ä‘á»“ng bá»™, Ã©p kim logo Táº¿t 2027.",
            SoNganToiDa = 4,
            TrongLuongToiDaGram = 1500,
            GiaVoHop = 120000,
            AnhUrl = "/anh/hop-qua/hop-4-ngan.jpg"
        });
        danhSach.Add(new VoHopQua
        {
            MaVoHop = 2,
            TenVoHop = "Há»™p PhÃº QuÃ½ ÄoÃ n ViÃªn (6 NgÄƒn)",
            MoTa = "Há»™p cá»©ng hai táº§ng lÃ³t lá»¥a vÃ ng kim, cÃ³ ngÄƒn riÃªng Ä‘áº·t thiá»‡p chÃºc Táº¿t viáº¿t tay.",
            SoNganToiDa = 6,
            TrongLuongToiDaGram = 2400,
            GiaVoHop = 220000,
            AnhUrl = "/anh/hop-qua/hop-6-ngan.jpg"
        });
        danhSach.Add(new VoHopQua
        {
            MaVoHop = 3,
            TenVoHop = "RÆ°Æ¡ng HoÃ ng Kim Doanh Nghiá»‡p (8 NgÄƒn)",
            MoTa = "RÆ°Æ¡ng gá»— phá»§ sÆ¡n mÃ i cao cáº¥p khÃ³a Ä‘á»“ng, thÃ­ch há»£p lÃ m quÃ  táº·ng Ä‘á»‘i tÃ¡c VIP.",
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
            TenCombo = "Combo Lá»™c XuÃ¢n Nháº¹ NhÃ ng",
            DuongDan = "combo-loc-xuan-nhe-nhang",
            MaVoHop = 1,
            MoTa = "Káº¿t há»£p hÃ i hÃ²a giá»¯a bÃ¡nh quy matcha, káº¹o nougat, háº¡nh nhÃ¢n máº­t ong vÃ  bÃ¡nh wafer Ã.",
            GiaCombo = 890000,
            AnhUrl = "/anh/hop-qua/combo-loc-xuan.jpg",
            DanhSachChiTiet = new List<ChiTietComboMau>
            {
                new ChiTietComboMau { MaChiTiet = 1, MaCombo = 1, MaSanPham = 3, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 2, MaCombo = 1, MaSanPham = 7, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 3, MaCombo = 1, MaSanPham = 12, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 4, MaCombo = 1, MaSanPham = 16, SoLuong = 1 }
            }
        });
        danhSach.Add(new ComboMau
        {
            MaCombo = 2,
            TenCombo = "Combo TrÃ  BÃ¡nh HoÃ ng Gia",
            DuongDan = "combo-tra-banh-hoang-gia",
            MaVoHop = 2,
            MoTa = "Set quÃ  tinh táº¿ cho gia Ä‘Ã¬nh thÆ°á»Ÿng trÃ  sÃ¡ng mÃ¹ng 1: bÃ¡nh quy Äan Máº¡ch, PhÃ¡p, trÃ  Anh vÃ  macca Ãšc.",
            GiaCombo = 1850000,
            AnhUrl = "/anh/hop-qua/combo-hoang-gia.jpg",
            DanhSachChiTiet = new List<ChiTietComboMau>
            {
                new ChiTietComboMau { MaChiTiet = 5, MaCombo = 2, MaSanPham = 1, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 6, MaCombo = 2, MaSanPham = 2, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 7, MaCombo = 2, MaSanPham = 10, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 8, MaCombo = 2, MaSanPham = 14, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 9, MaCombo = 2, MaSanPham = 6, SoLuong = 1 }
            }
        });
        danhSach.Add(new ComboMau
        {
            MaCombo = 3,
            TenCombo = "Combo Nghá»‡ NhÃ¢n Socola",
            DuongDan = "combo-nghe-nhan-socola",
            MaVoHop = 2,
            MoTa = "DÃ nh cho tÃ­n Ä‘á»“ cacao thÆ°á»£ng háº¡ng: praline Bá»‰, truffle Thá»¥y SÄ©, gianduja Ã vÃ  bÃ¡nh quáº¿ Äá»©c.",
            GiaCombo = 1990000,
            AnhUrl = "/anh/hop-qua/combo-socola.jpg",
            DanhSachChiTiet = new List<ChiTietComboMau>
            {
                new ChiTietComboMau { MaChiTiet = 10, MaCombo = 3, MaSanPham = 4, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 11, MaCombo = 3, MaSanPham = 5, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 12, MaCombo = 3, MaSanPham = 6, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 13, MaCombo = 3, MaSanPham = 17, SoLuong = 1 }
            }
        });
        danhSach.Add(new ComboMau
        {
            MaCombo = 4,
            TenCombo = "Combo Thá»‹nh VÆ°á»£ng VIP 2027",
            DuongDan = "combo-thinh-vuong-vip-2027",
            MaVoHop = 3,
            MoTa = "RÆ°Æ¡ng sÆ¡n mÃ i 8 ngÄƒn phiÃªn báº£n giá»›i háº¡n gá»“m cÃ¡c tuyá»‡t pháº©m chÃ¢u Ã‚u, Nháº­t Báº£n vÃ  ÄÃ i Loan.",
            GiaCombo = 3450000,
            AnhUrl = "/anh/hop-qua/combo-vip.jpg",
            DanhSachChiTiet = new List<ChiTietComboMau>
            {
                new ChiTietComboMau { MaChiTiet = 14, MaCombo = 4, MaSanPham = 1, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 15, MaCombo = 4, MaSanPham = 4, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 16, MaCombo = 4, MaSanPham = 5, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 17, MaCombo = 4, MaSanPham = 11, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 18, MaCombo = 4, MaSanPham = 13, SoLuong = 1 },
                new ChiTietComboMau { MaChiTiet = 19, MaCombo = 4, MaSanPham = 18, SoLuong = 1 }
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
