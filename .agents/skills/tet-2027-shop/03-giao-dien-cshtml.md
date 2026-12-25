# 03. Giao diện Razor (cshtml) & Frontend

## Thư viện ổn định
- **Bootstrap 5.3.x** (CSS/JS chính thức, không dùng bản Alpha).
- **Bootstrap Icons** cho icon menu, giỏ hàng, badge xuất xứ.
- **Swiper.js** cho banner Tết 2027 và slider ảnh sản phẩm.
- **JavaScript thuần (ES Modules)** cho giỏ hàng và trình dựng combo.

## Phong cách thị giác Tết 2027
- Trẻ trung, sành điệu, chuyên nghiệp: đỏ rượu vang (`#8B1E2D`), kem ngà (`#FAF6F0`), ánh kim (`#C8A252`), chữ tối (`#231F20`).
- Ưu tiên hiển thị gọn trên điện thoại (mobile-first), card sản phẩm đồng nhất chiều cao ảnh.

## Cấu trúc View `cshtml`
- `Views/Shared/_Layout.cshtml`: Header, Mega Menu phân loại + phân khúc, Footer, giỏ hàng trượt ngang (Offcanvas).
- `Views/Shared/Components/KeSanPham/Default.cshtml`: Khối kệ tái sử dụng cho Nổi bật, Hàng mới về, Loại mới, Bán chạy.
- `Views/Shared/Components/TheSanPham/Default.cshtml`: Card sản phẩm gồm ảnh, xuất xứ, badge giảm giá, đơn giá, nút xem chi tiết & nút thêm vào hộp quà.
- `Views/TrangChu/Index.cshtml`: Banner chiến dịch Tết 2027 + 4 kệ sản phẩm + khối CTA (Call To Action — nút kêu gọi hành động) vào trình đóng gói combo.
- `Views/SanPham/ChiTiet.cshtml`: Chi tiết sản phẩm (xuất xứ, thành phần, cảnh báo dị ứng, HSD, giá gốc/KM, nút thêm vào giỏ/hộp quà).
- `Views/HopQua/Index.cshtml`: Trình chọn vỏ hộp, lấp đầy từng ngăn (hiển thị số ngăn còn lại & trọng lượng), nhập lời chúc.

## Quy tắc viết JS & Gửi dữ liệu
- Viết hàm tiếng Việt không dấu (`themVaoHopQua`, `capNhatTongTien`, `kiemTraTrongLuong`).
- Dùng `if / else` và vòng `for` tường minh, tránh code one-liner khó đọc.
- Nháp combo lưu ở `localStorage`; khi bấm "Gửi yêu cầu đặt" thì submit form `POST` về Action `cshtml` (không cần gọi API).
