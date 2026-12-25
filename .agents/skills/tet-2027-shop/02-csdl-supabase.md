# 02. Cơ sở dữ liệu PostgreSQL (Supabase)

## Kết nối & Lưu trữ
- Dùng `Npgsql.EntityFrameworkCore.PostgreSQL` bản ổn định khớp `.NET 10.0 LTS`.
- Kết nối thẳng qua `DbContext` trong project web, không tách microservice hay API riêng.
- Đọc chuỗi kết nối từ biến môi trường `ConnectionStrings__MacDinh` (dùng Connection Pooler của Supabase khi chạy trên Render).
- Không lưu ảnh upload trên ổ đĩa container Render. Toàn bộ ảnh demo đẩy lên **Supabase Storage** (bucket công khai `anh-tet-2027`).

## Cấu trúc bảng (snake_case trong DB, PascalCase trong C#)
1. **`loai_san_pham`** (`LoaiSanPham`)
   - `ma_loai`, `ten_loai`, `duong_dan`, `la_loai_moi`, `thu_tu_hien_thi`
2. **`phan_khuc`** (`PhanKhuc`)
   - `ma_phan_khuc`, `ten_phan_khuc` (Phổ thông / Cao cấp / Doanh nghiệp VIP), `mo_ta`
3. **`san_pham`** (`SanPham`)
   - `ma_san_pham`, `ma_loai`, `ma_phan_khuc`, `ten_san_pham`, `duong_dan`
   - `xuat_xu`, `thanh_phan`, `canh_bao_di_ung`, `trong_luong_gram`, `han_su_dung`
   - `gia_goc`, `gia_khuyen_mai`, `dang_khuyen_mai`, `la_noi_bat`, `la_hang_moi`, `la_ban_chay`
   - `anh_dai_dien_url`, `so_luong_ton`, `trang_thai_hien_thi`
4. **`vo_hop_qua`** (`VoHopQua`)
   - `ma_vo_hop`, `ten_vo_hop`, `so_ngan_toi_da`, `trong_luong_toi_da_gram`, `gia_vo_hop`, `anh_url`
5. **`combo_mau`** (`ComboMau`) & **`chi_tiet_combo_mau`** (`ChiTietComboMau`)
   - Lưu các gói quà đóng sẵn và danh sách `ma_san_pham` + `so_luong` bên trong.

## Quy tắc dữ liệu
- Giá tiền dùng kiểu `decimal` (VND), không dùng `float`/`double`.
- Luôn tạo file `KhoiTaoDuLieuMau.cs` seed sẵn 15–20 sản phẩm nhập khẩu, 3–4 combo mẫu và 2–3 vỏ hộp để demo chạy ngay.
