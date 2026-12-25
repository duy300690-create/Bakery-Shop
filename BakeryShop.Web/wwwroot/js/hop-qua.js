import {
    docNhapHopQua,
    luuNhapHopQua,
    dinhDangTien,
    hienThongBao,
    taoChuoiGuiForm,
    capNhatHuyHieuHopQua
} from "./gio-hang.js";

function layDanhSachVoHopTuDom() {
    const danhSach = [];
    const cacThe = document.querySelectorAll(".the-vo-hop");
    for (let i = 0; i < cacThe.length; i++) {
        const the = cacThe[i];
        danhSach.push({
            maVoHop: Number(the.getAttribute("data-ma")),
            tenVoHop: the.getAttribute("data-ten"),
            soNganToiDa: Number(the.getAttribute("data-ngan")),
            trongLuongToiDaGram: Number(the.getAttribute("data-gram")),
            giaVoHop: Number(the.getAttribute("data-gia"))
        });
    }
    return danhSach;
}

function timVoHop(danhSachVo, maVoHop) {
    for (let i = 0; i < danhSachVo.length; i++) {
        if (danhSachVo[i].maVoHop === maVoHop) {
            return danhSachVo[i];
        }
    }
    if (danhSachVo.length > 0) {
        return danhSachVo[0];
    }
    return null;
}

function kiemTraTrongLuong(nhap, voHop) {
    let tongGram = 0;
    for (let i = 0; i < nhap.danhSachMuc.length; i++) {
        tongGram = tongGram + (nhap.danhSachMuc[i].trongLuongGram * nhap.danhSachMuc[i].soLuong);
    }

    if (voHop == null) {
        return { tongGram: tongGram, vuotQua: false };
    }

    return {
        tongGram: tongGram,
        vuotQua: tongGram > voHop.trongLuongToiDaGram
    };
}

function tinhTongSoNgan(nhap) {
    let tong = 0;
    for (let i = 0; i < nhap.danhSachMuc.length; i++) {
        tong = tong + nhap.danhSachMuc[i].soLuong;
    }
    return tong;
}

function capNhatTongTienHopQua(nhap, voHop) {
    let tienSanPham = 0;
    for (let i = 0; i < nhap.danhSachMuc.length; i++) {
        tienSanPham = tienSanPham + (nhap.danhSachMuc[i].giaBan * nhap.danhSachMuc[i].soLuong);
    }

    let giaVo = 0;
    if (voHop != null) {
        giaVo = voHop.giaVoHop;
    }

    return {
        tienSanPham: tienSanPham,
        giaVo: giaVo,
        tongCong: tienSanPham + giaVo
    };
}

function veLaiTrinhDungHopQua() {
    const danhSachVo = layDanhSachVoHopTuDom();
    const nhap = docNhapHopQua();
    const voHop = timVoHop(danhSachVo, nhap.maVoHop);
    if (voHop == null) {
        return;
    }

    nhap.maVoHop = voHop.maVoHop;
    luuNhapHopQua(nhap);
    capNhatHuyHieuHopQua();

    const cacTheVo = document.querySelectorAll(".the-vo-hop");
    for (let i = 0; i < cacTheVo.length; i++) {
        const ma = Number(cacTheVo[i].getAttribute("data-ma"));
        if (ma === voHop.maVoHop) {
            cacTheVo[i].classList.add("dang-chon");
        } else {
            cacTheVo[i].classList.remove("dang-chon");
        }
    }

    const tongNgan = tinhTongSoNgan(nhap);
    const soNganConLai = voHop.soNganToiDa - tongNgan;
    const ketQuaGram = kiemTraTrongLuong(nhap, voHop);
    const tien = capNhatTongTienHopQua(nhap, voHop);

    const oMaVo = document.getElementById("oMaVoHopChon");
    const oChuoi = document.getElementById("oDanhSachChonChuoi");
    if (oMaVo != null) {
        oMaVo.value = String(voHop.maVoHop);
    }
    if (oChuoi != null) {
        oChuoi.value = taoChuoiGuiForm(nhap.danhSachMuc);
    }

    const nhanTenVo = document.getElementById("nhanTenVoHopDangChon");
    const nhanNgan = document.getElementById("nhanSoNganConLai");
    const nhanGram = document.getElementById("nhanTrongLuongHop");
    const nhanCanhBao = document.getElementById("canhBaoHopQua");
    const nhanGiaVo = document.getElementById("nhanGiaVoHop");
    const nhanTienSp = document.getElementById("nhanTienSanPhamHop");
    const nhanTong = document.getElementById("nhanTongTienHopQua");
    const nutGui = document.getElementById("nutGuiYeuCauHopQua");
    const luoiNgan = document.getElementById("luoiNganHopQua");

    if (nhanTenVo != null) {
        nhanTenVo.textContent = voHop.tenVoHop;
    }

    if (nhanNgan != null) {
        if (soNganConLai >= 0) {
            nhanNgan.textContent = tongNgan + "/" + voHop.soNganToiDa + " ngăn (còn " + soNganConLai + " ngăn)";
        } else {
            nhanNgan.textContent = tongNgan + "/" + voHop.soNganToiDa + " ngăn (vượt " + Math.abs(soNganConLai) + " ngăn)";
        }
    }

    if (nhanGram != null) {
        nhanGram.textContent = ketQuaGram.tongGram + "g / " + voHop.trongLuongToiDaGram + "g";
    }

    if (nhanGiaVo != null) {
        nhanGiaVo.textContent = dinhDangTien(tien.giaVo);
    }

    if (nhanTienSp != null) {
        nhanTienSp.textContent = dinhDangTien(tien.tienSanPham);
    }

    if (nhanTong != null) {
        nhanTong.textContent = dinhDangTien(tien.tongCong);
    }

    let hopLe = true;
    let loiCanhBao = "";

    if (nhap.danhSachMuc.length === 0) {
        hopLe = false;
        loiCanhBao = "Hãy chọn ít nhất 1 sản phẩm ở bên dưới để lấp đầy hộp quà.";
    } else if (soNganConLai < 0) {
        hopLe = false;
        loiCanhBao = "Số sản phẩm đang vượt quá " + voHop.soNganToiDa + " ngăn của vỏ hộp này.";
    } else if (ketQuaGram.vuotQua === true) {
        hopLe = false;
        loiCanhBao = "Tổng trọng lượng đã vượt quá giới hạn " + voHop.trongLuongToiDaGram + "g của vỏ hộp.";
    }

    if (nhanCanhBao != null) {
        if (loiCanhBao !== "") {
            nhanCanhBao.textContent = loiCanhBao;
            nhanCanhBao.classList.remove("d-none");
        } else {
            nhanCanhBao.classList.add("d-none");
        }
    }

    if (nutGui != null) {
        nutGui.disabled = !hopLe;
    }

    if (luoiNgan != null) {
        let html = "";
        for (let i = 0; i < nhap.danhSachMuc.length; i++) {
            const muc = nhap.danhSachMuc[i];
            html = html + "<div class='col-12'><div class='o-ngan-da-dien d-flex align-items-center justify-content-between gap-2'>";
            html = html + "<div class='d-flex align-items-center gap-2'>";
            html = html + "<img src='" + muc.anhUrl + "' alt='' style='width:46px;height:38px;object-fit:cover;border-radius:8px;'/>";
            html = html + "<div><div class='fw-semibold small'>" + muc.tenSanPham + "</div>";
            html = html + "<div class='text-muted' style='font-size:0.76rem;'>" + muc.trongLuongGram + "g · " + dinhDangTien(muc.giaBan) + "</div></div></div>";
            html = html + "<div class='d-flex align-items-center gap-1'>";
            html = html + "<button type='button' class='btn btn-sm btn-outline-secondary py-0 px-2 nut-bot-hop' data-ma='" + muc.maSanPham + "'>-</button>";
            html = html + "<span class='small fw-bold px-1'>" + muc.soLuong + "</span>";
            html = html + "<button type='button' class='btn btn-sm btn-outline-secondary py-0 px-2 nut-them-lai-hop' data-ma='" + muc.maSanPham + "'>+</button>";
            html = html + "</div></div></div>";
        }

        for (let i = 0; i < soNganConLai; i++) {
            html = html + "<div class='col-6'><div class='o-ngan-trong'><i class='bi bi-plus-circle me-1'></i>Ngăn trống</div></div>";
        }

        luoiNgan.innerHTML = html;

        const nutBot = luoiNgan.querySelectorAll(".nut-bot-hop");
        for (let i = 0; i < nutBot.length; i++) {
            nutBot[i].addEventListener("click", function () {
                const ma = Number(this.getAttribute("data-ma"));
                thayDoiSoLuongTrongHop(ma, -1);
            });
        }

        const nutTang = luoiNgan.querySelectorAll(".nut-them-lai-hop");
        for (let i = 0; i < nutTang.length; i++) {
            nutTang[i].addEventListener("click", function () {
                const ma = Number(this.getAttribute("data-ma"));
                thayDoiSoLuongTrongHop(ma, 1);
            });
        }
    }
}

function thayDoiSoLuongTrongHop(maSanPham, delta) {
    const nhap = docNhapHopQua();
    const danhSachMoi = [];

    for (let i = 0; i < nhap.danhSachMuc.length; i++) {
        const muc = nhap.danhSachMuc[i];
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

    nhap.danhSachMuc = danhSachMoi;
    luuNhapHopQua(nhap);
    veLaiTrinhDungHopQua();
}

function themSanPhamVaoNgan(sanPham) {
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
        nhap.danhSachMuc.push(sanPham);
    }

    luuNhapHopQua(nhap);
    veLaiTrinhDungHopQua();
    hienThongBao("Đã xếp \"" + sanPham.tenSanPham + "\" vào hộp quà.");
}

document.addEventListener("DOMContentLoaded", function () {
    const khungTrinhDung = document.getElementById("khungTrinhDungHopQua");
    if (khungTrinhDung == null) {
        return;
    }

    const coXoa = document.getElementById("coXoaHopQuaSauGui");
    if (coXoa != null && coXoa.value === "true") {
        localStorage.removeItem("tet2027_hop_qua_nhap");
    }

    const cacTheVo = document.querySelectorAll(".the-vo-hop");
    for (let i = 0; i < cacTheVo.length; i++) {
        cacTheVo[i].addEventListener("click", function () {
            const ma = Number(this.getAttribute("data-ma"));
            const nhap = docNhapHopQua();
            nhap.maVoHop = ma;
            luuNhapHopQua(nhap);
            veLaiTrinhDungHopQua();
        });
    }

    const cacNutChonSp = document.querySelectorAll(".nut-xep-vao-hop");
    for (let i = 0; i < cacNutChonSp.length; i++) {
        cacNutChonSp[i].addEventListener("click", function () {
            const sp = {
                maSanPham: Number(this.getAttribute("data-ma")),
                tenSanPham: this.getAttribute("data-ten"),
                giaBan: Number(this.getAttribute("data-gia")),
                trongLuongGram: Number(this.getAttribute("data-gram")),
                anhUrl: this.getAttribute("data-anh"),
                soLuong: 1
            };
            themSanPhamVaoNgan(sp);
        });
    }

    const nutXoaHet = document.getElementById("nutLamMoiHopQua");
    if (nutXoaHet != null) {
        nutXoaHet.addEventListener("click", function () {
            const nhap = docNhapHopQua();
            nhap.danhSachMuc = [];
            luuNhapHopQua(nhap);
            veLaiTrinhDungHopQua();
            hienThongBao("Đã làm trống các ngăn hộp quà.");
        });
    }

    veLaiTrinhDungHopQua();
});
