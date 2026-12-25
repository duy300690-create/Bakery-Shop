---
name: tet-2027-shop
description: Dựng web demo bánh kẹo cao cấp nhập khẩu mùa Tết Âm lịch 2027 bằng .NET 10 LTS + cshtml (MVC/Razor), KHÔNG làm API, chạy Docker trên Render và PostgreSQL/Storage trên Supabase. Toàn bộ định danh dùng tiếng Việt không dấu.
---

# Skill: Website Bánh Kẹo Nhập Khẩu Tết 2027 (Bản Demo)

## Mục tiêu & Phạm vi
- Dự án: Website demo quảng cáo và đặt hàng bánh kẹo cao cấp nhập khẩu mùa Tết 2027, các gói quà Tết và combo quà tặng đóng gói theo yêu cầu khách hàng.
- Kiến trúc đơn giản: **KHÔNG tạo REST API, Minimal API, JSON endpoint hay Swagger**. Mọi thao tác lọc, xem chi tiết, dựng combo đều đi qua route `.cshtml` hoặc form `POST` thông thường.
- Hạ tầng demo: Web `.NET 10.0 LTS` chạy Docker trên **Render**, cơ sở dữ liệu PostgreSQL và lưu ảnh trên **Supabase**.
- Nguyên tắc thư viện: Chỉ dùng phiên bản ổn định (GA/LTS), không dùng bản thử nghiệm (Alpha/Beta/Preview).

## Thứ tự đọc tài liệu phụ
1. Trước khi viết C# hoặc JS: đọc `01-quy-uoc-code-viet.md`.
2. Trước khi tạo Entity, DbContext hoặc migration: đọc `02-csdl-supabase.md`.
3. Trước khi dựng View `.cshtml`, CSS hoặc JS: đọc `03-giao-dien-cshtml.md`.
