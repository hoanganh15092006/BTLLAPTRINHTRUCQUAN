# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: ĐĂNG KÝ TÀI KHOẢN MỚI CHO NHÂN VIÊN

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmDangKy`
- **Tập tin mã nguồn:** [`GUI/frmDangKy.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmDangKy.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Hỗ trợ việc khởi tạo nhanh tài khoản người dùng cho nhân sự mới tiếp nhận công việc, gắn liền với một hồ sơ nhân viên hợp lệ có trong danh sách nhân sự của cửa hàng.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Các trường thông tin: Tên tài khoản, Mật khẩu, Nhập lại mật khẩu, Chọn Mã nhân viên liên kết, Nút Đăng Ký, Nút Trở về màn hình đăng nhập.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Tên đăng nhập mới, Mật khẩu, Mã nhân viên được tuyển dụng.

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Kiểm tra tồn tại: Kiểm tra xem tên đăng nhập đã có người sử dụng chưa (SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @User).
2. Kiểm tra ràng buộc nhân sự: Đảm bảo nhân viên đó chưa được cấp tài khoản trước đó.
3. Mã hóa & Thêm mới: Băm SHA-256 mật khẩu và thêm bản ghi mới với quyền mặc định là BanHang.

### C. Dữ liệu đầu ra (Output):
Tạo tài khoản thành công, tự động điều hướng người dùng quay trở lại màn hình Đăng nhập để bắt đầu phiên làm việc.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
