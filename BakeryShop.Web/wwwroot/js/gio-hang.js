const KHOA_GIO_HANG = "tet2027_gio_hang";
const KHOA_HOP_QUA = "tet2027_hop_qua_nhap";

export function dinhDangTien(soTien) {
    const so = Number(soTien);
    if (Number.isNaN(so)) {
        return "0₫";
    }
    return so.toLocaleString("vi-VN") + "₫";
}

function suaDuongDanAnhCu(danhSachMuc) {
    let coThayDoi = false;
    for (let i = 0; i < danhSachMuc.length; i++) {
        const muc = danhSachMuc[i];
        if (muc != null && typeof muc.anhUrl === "string" && muc.anhUrl.endsWith(".svg")) {
            muc.anhUrl = muc.anhUrl.slice(0, -4) + ".jpg";
            coThayDoi = true;
        }
    }
    return coThayDoi;
}

export function docGioHang() {
    const chuoi = localStorage.getItem(KHOA_GIO_HANG);
    if (chuoi == null || chuoi === "") {
        return [];
    }

    try {
        const duLieu = JSON.parse(chuoi);
        if (Array.isArray(duLieu) === false) {
            return [];
        }
        if (suaDuongDanAnhCu(duLieu) === true) {
            localStorage.setItem(KHOA_GIO_HANG, JSON.stringify(duLieu));
        }
        return duLieu;
    } catch (loi) {
        return [];
    }
}

export function luuGioHang(danhSach) {
    localStorage.setItem(KHOA_GIO_HANG, JSON.stringify(danhSach));
}

export function docNhapHopQua() {
    const chuoi = localStorage.getItem(KHOA_HOP_QUA);
    if (chuoi == null || chuoi === "") {
        return { maVoHop: 1, danhSachMuc: [] };
    }

    try {
        const duLieu = JSON.parse(chuoi);
        if (duLieu == null || Array.isArray(duLieu.danhSachMuc) === false) {
            return { maVoHop: 1, danhSachMuc: [] };
        }
        if (suaDuongDanAnhCu(duLieu.danhSachMuc) === true) {
            localStorage.setItem(KHOA_HOP_QUA, JSON.stringify(duLieu));
        }
        return duLieu;
    } catch (loi) {
        return { maVoHop: 1, danhSachMuc: [] };
    }
}

export function luuNhapHopQua(nhap) {
    localStorage.setItem(KHOA_HOP_QUA, JSON.stringify(nhap));
}

export function hienThongBao(noiDung) {
    const khung = document.getElementById("thongBaoNhanh");
    const chu = document.getElementById("noiDungThongBaoNhanh");
    if (khung == null || chu == null) {
        return;
    }

    chu.textContent = noiDung;
    khung.classList.add("hien-thi");

    if (window.maHenThongBao != null) {
        window.clearTimeout(window.maHenThongBao);
    }

    window.maHenThongBao = window.setTimeout(function () {
        khung.classList.remove("hien-thi");
    }, 2800);
}

export function tinhTongSoLuongGioHang(danhSach) {
    let tong = 0;
    for (let i = 0; i < danhSach.length; i++) {
        tong = tong + danhSach[i].soLuong;
    }
    return tong;
}

export function capNhatTongTien(danhSach) {
    let tongTien = 0;
    for (let i = 0; i < danhSach.length; i++) {
        tongTien = tongTien + (danhSach[i].giaBan * danhSach[i].soLuong);
    }
    return tongTien;
}

export function themVaoGioHang(sanPham) {
    const danhSach = docGioHang();
    let daCo = false;

    for (let i = 0; i < danhSach.length; i++) {
        if (danhSach[i].maSanPham === sanPham.maSanPham) {
            danhSach[i].soLuong = danhSach[i].soLuong + 1;
            daCo = true;
            break;
        }
    }

    if (daCo === false) {
        danhSach.push({
            maSanPham: sanPham.maSanPham,
            tenSanPham: sanPham.tenSanPham,
            giaBan: Number(sanPham.giaBan),
            trongLuongGram: Number(sanPham.trongLuongGram),
            anhUrl: sanPham.anhUrl,
            duongDan: sanPham.duongDan,
            soLuong: 1
        });
    }

    luuGioHang(danhSach);
    capNhatGiaoDienGioHang();
    hienThongBao("Đã thêm \"" + sanPham.tenSanPham + "\" vào giỏ hàng.");
}

export function themVaoHopQua(sanPham) {
    const nhap = docNhapHopQua();
    let daCo = false;

    for (let i = 0; i < nhap.danhSachMuc.length; i++) {
        if (nhap.danhSachMuc[i].maSanPham === sanPham.maSanPham) {
            nhap.danhSachMuc[i].soLuong = nhap.danhSachMuc[i].soLuong + 1;
            daCo = true;
            break;
        }
    }

    if (daCo === false) {
        nhap.danhSachMuc.push({
            maSanPham: sanPham.maSanPham,
            tenSanPham: sanPham.tenSanPham,
            giaBan: Number(sanPham.giaBan),
            trongLuongGram: Number(sanPham.trongLuongGram),
            anhUrl: sanPham.anhUrl,
            soLuong: 1
        });
    }

    luuNhapHopQua(nhap);
    capNhatHuyHieuHopQua();
    hienThongBao("Đã thêm \"" + sanPham.tenSanPham + "\" vào hộp quà tự chọn.");
}

export function thayDoiSoLuongGioHang(maSanPham, delta) {
    const danhSach = docGioHang();
    const danhSachMoi = [];

    for (let i = 0; i < danhSach.length; i++) {
        const muc = danhSach[i];
        if (muc.maSanPham === maSanPham) {
            const soLuongMoi = muc.soLuong + delta;
            if (soLuongMoi > 0) {
                muc.soLuong = soLuongMoi;
                danhSachMoi.push(muc);
            }
        } else {
            danhSachMoi.push(muc);
        }
    }

    luuGioHang(danhSachMoi);
    capNhatGiaoDienGioHang();
}

export function taoChuoiGuiForm(danhSach) {
    const cacPhan = [];
    for (let i = 0; i < danhSach.length; i++) {
        cacPhan.push(danhSach[i].maSanPham + ":" + danhSach[i].soLuong);
    }
    return cacPhan.join(",");
}

export function capNhatHuyHieuHopQua() {
    const nhap = docNhapHopQua();
    const tong = tinhTongSoLuongGioHang(nhap.danhSachMuc);
    const huyHieu = document.getElementById("soLuongHopQuaHeader");
    if (huyHieu == null) {
        return;
    }
    huyHieu.textContent = String(tong);
}

export function capNhatGiaoDienGioHang() {
    const danhSach = docGioHang();
    const tongSoLuong = tinhTongSoLuongGioHang(danhSach);
    const tongTien = capNhatTongTien(danhSach);

    const huyHieu = document.getElementById("soLuongGioHangHeader");
    if (huyHieu != null) {
        huyHieu.textContent = String(tongSoLuong);
    }

    const vungOffcanvas = document.getElementById("noiDungGioHangOffcanvas");
    const tongTienOffcanvas = document.getElementById("tongTienGioHangOffcanvas");

    if (tongTienOffcanvas != null) {
        tongTienOffcanvas.textContent = dinhDangTien(tongTien);
    }

    if (vungOffcanvas != null) {
        if (danhSach.length === 0) {
            vungOffcanvas.innerHTML = "<div class='text-center text-muted py-5'><i class='bi bi-bag fs-1 d-block mb-2'></i>Giỏ hàng của bạn đang trống.</div>";
        } else {
            let html = "";
            for (let i = 0; i < danhSach.length; i++) {
                const muc = danhSach[i];
                html = html + "<div class='d-flex gap-3 align-items-center py-3 border-bottom'>";
                html = html + "<img src='" + muc.anhUrl + "' alt='' style='width:64px;height:52px;object-fit:cover;border-radius:10px;'/>";
                html = html + "<div class='flex-grow-1'>";
                html = html + "<div class='fw-semibold small'>" + muc.tenSanPham + "</div>";
                html = html + "<div class='text-danger fw-bold small'>" + dinhDangTien(muc.giaBan) + "</div>";
                html = html + "<div class='d-flex align-items-center gap-2 mt-1'>";
                html = html + "<button type='button' class='btn btn-sm btn-outline-secondary py-0 px-2 nut-giam-gio' data-ma='" + muc.maSanPham + "'>-</button>";
                html = html + "<span class='small fw-semibold'>" + muc.soLuong + "</span>";
                html = html + "<button type='button' class='btn btn-sm btn-outline-secondary py-0 px-2 nut-tang-gio' data-ma='" + muc.maSanPham + "'>+</button>";
                html = html + "</div></div></div>";
            }
            vungOffcanvas.innerHTML = html;

            const nutGiam = vungOffcanvas.querySelectorAll(".nut-giam-gio");
            for (let i = 0; i < nutGiam.length; i++) {
                nutGiam[i].addEventListener("click", function () {
                    const ma = Number(this.getAttribute("data-ma"));
                    thayDoiSoLuongGioHang(ma, -1);
                });
            }

            const nutTang = vungOffcanvas.querySelectorAll(".nut-tang-gio");
            for (let i = 0; i < nutTang.length; i++) {
                nutTang[i].addEventListener("click", function () {
                    const ma = Number(this.getAttribute("data-ma"));
                    thayDoiSoLuongGioHang(ma, 1);
                });
            }
        }
    }

    capNhatTrangGioHangNeuCo(danhSach, tongTien);
}

function capNhatTrangGioHangNeuCo(danhSach, tongTien) {
    const bangGio = document.getElementById("bangGioHangChinh");
    const oChuoiGui = document.getElementById("oDanhSachGioHangChuoi");
    const oTongTien = document.getElementById("tongTienTrangGioHang");

    if (oChuoiGui != null) {
        oChuoiGui.value = taoChuoiGuiForm(danhSach);
    }

    if (oTongTien != null) {
        oTongTien.textContent = dinhDangTien(tongTien);
    }

    if (bangGio == null) {
        return;
    }

    if (danhSach.length === 0) {
        bangGio.innerHTML = "<div class='text-center py-5 text-muted'><i class='bi bi-cart-x fs-1 d-block mb-2'></i>Chưa có sản phẩm trong giỏ hàng.<br/><a href='/danh-muc' class='btn btn-tet-chinh mt-3'>Khám phá bánh kẹo Tết</a></div>";
        return;
    }

    let html = "<div class='table-responsive'><table class='table align-middle'>";
    html = html + "<thead><tr><th>Sản phẩm</th><th class='text-end'>Đơn giá</th><th class='text-center'>Số lượng</th><th class='text-end'>Thành tiền</th></tr></thead><tbody>";

    for (let i = 0; i < danhSach.length; i++) {
        const muc = danhSach[i];
        const thanhTien = muc.giaBan * muc.soLuong;
        html = html + "<tr>";
        html = html + "<td><div class='d-flex align-items-center gap-3'>";
        html = html + "<img src='" + muc.anhUrl + "' alt='' style='width:68px;height:54px;object-fit:cover;border-radius:10px;'/>";
        html = html + "<div><div class='fw-semibold'>" + muc.tenSanPham + "</div><div class='small text-muted'>" + muc.trongLuongGram + "g</div></div></div></td>";
        html = html + "<td class='text-end'>" + dinhDangTien(muc.giaBan) + "</td>";
        html = html + "<td class='text-center'><div class='d-inline-flex align-items-center gap-2'>";
        html = html + "<button type='button' class='btn btn-sm btn-outline-secondary py-0 px-2 nut-giam-trang' data-ma='" + muc.maSanPham + "'>-</button>";
        html = html + "<span class='fw-semibold'>" + muc.soLuong + "</span>";
        html = html + "<button type='button' class='btn btn-sm btn-outline-secondary py-0 px-2 nut-tang-trang' data-ma='" + muc.maSanPham + "'>+</button>";
        html = html + "</div></td>";
        html = html + "<td class='text-end fw-bold text-danger'>" + dinhDangTien(thanhTien) + "</td>";
        html = html + "</tr>";
    }

    html = html + "</tbody></table></div>";
    bangGio.innerHTML = html;

    const nutGiamTrang = bangGio.querySelectorAll(".nut-giam-trang");
    for (let i = 0; i < nutGiamTrang.length; i++) {
        nutGiamTrang[i].addEventListener("click", function () {
            const ma = Number(this.getAttribute("data-ma"));
            thayDoiSoLuongGioHang(ma, -1);
        });
    }

    const nutTangTrang = bangGio.querySelectorAll(".nut-tang-trang");
    for (let i = 0; i < nutTangTrang.length; i++) {
        nutTangTrang[i].addEventListener("click", function () {
            const ma = Number(this.getAttribute("data-ma"));
            thayDoiSoLuongGioHang(ma, 1);
        });
    }
}

export function ganSuKienNutSanPham() {
    const danhSachNutGio = document.querySelectorAll(".nut-them-gio");
    for (let i = 0; i < danhSachNutGio.length; i++) {
        danhSachNutGio[i].addEventListener("click", function () {
            const sanPham = {
                maSanPham: Number(this.getAttribute("data-ma")),
                tenSanPham: this.getAttribute("data-ten"),
                giaBan: Number(this.getAttribute("data-gia")),
                trongLuongGram: Number(this.getAttribute("data-gram")),
                anhUrl: this.getAttribute("data-anh"),
                duongDan: this.getAttribute("data-duong-dan")
            };
            themVaoGioHang(sanPham);
        });
    }

    const danhSachNutHop = document.querySelectorAll(".nut-them-hop-qua");
    for (let i = 0; i < danhSachNutHop.length; i++) {
        danhSachNutHop[i].addEventListener("click", function () {
            const sanPham = {
                maSanPham: Number(this.getAttribute("data-ma")),
                tenSanPham: this.getAttribute("data-ten"),
                giaBan: Number(this.getAttribute("data-gia")),
                trongLuongGram: Number(this.getAttribute("data-gram")),
                anhUrl: this.getAttribute("data-anh")
            };
            themVaoHopQua(sanPham);
        });
    }
}

document.addEventListener("DOMContentLoaded", function () {
    capNhatGiaoDienGioHang();
    capNhatHuyHieuHopQua();
    ganSuKienNutSanPham();

    const coXoaGio = document.getElementById("coXoaGioHangSauGui");
    if (coXoaGio != null && coXoaGio.value === "true") {
        localStorage.removeItem(KHOA_GIO_HANG);
        capNhatGiaoDienGioHang();
    }
});
