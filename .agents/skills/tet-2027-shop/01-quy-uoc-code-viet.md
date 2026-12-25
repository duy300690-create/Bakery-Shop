# 01. Quy ước đặt tên tiếng Việt & phong cách code

## Quy tắc đặt tên bắt buộc
Dùng **tiếng Việt không dấu** (PascalCase cho class/hàm/property, camelCase cho biến cục bộ) cho toàn bộ:
- **Controller**: `TrangChuController`, `SanPhamController`, `DanhMucController`, `HopQuaController`, `GioHangController`
- **Service**: `DichVuSanPham`, `DichVuTinhGia`, `DichVuHopQua`
- **DTO (Data Transfer Object — đối tượng truyền dữ liệu)**: `SanPhamDto`, `ChiTietSanPhamDto`, `MucComboDto`, `KetQuaKiemTraComboDto`
- **Action / Hàm**: `LayDanhSachNoiBat()`, `LayChiTietTheoDuongDan()`, `TinhGiaBanCuoi()`, `KiemTraHopQua()`
- **Thuộc tính / Biến**: `MaSanPham`, `TenSanPham`, `GiaGoc`, `GiaKhuyenMai`, `DangKhuyenMai`, `SoLuongTon`

## Phong cách viết code C# & JavaScript (Tường minh, dễ đọc)
- **KHÔNG** dùng toán tử rút gọn `??`, `?.` lồng nhau, hay ternary `? :` phức tạp.
- **KHÔNG** viết LINQ (Language Integrated Query — truy vấn tập hợp) nối chuỗi dài dòng khó debug.
- **ƯU TIÊN** `if / else if / else` rõ ràng và vòng lặp `for` / `foreach` truyền thống.
- Kiểm tra `null` tường minh bằng `if (giaTri == null)` trước khi truy cập.

## Ví dụ chuẩn
```csharp
public decimal TinhGiaBanCuoi(decimal giaGoc, decimal? giaKhuyenMai, bool dangKhuyenMai)
{
    if (dangKhuyenMai == false)
    {
        return giaGoc;
    }

    if (giaKhuyenMai == null)
    {
        return giaGoc;
    }

    if (giaKhuyenMai.Value >= giaGoc)
    {
        return giaGoc;
    }

    return giaKhuyenMai.Value;
}
```
