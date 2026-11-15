# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: HỒ SƠ CÁ NHÂN & TỰ ĐỔI MẬT KHẨU AN TOÀN

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmHoSoCaNhan`
- **Tập tin mã nguồn:** [`GUI/frmHoSoCaNhan.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmHoSoCaNhan.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Đáp ứng quyền riêng tư và khuyến khích nhân viên chủ động thay đổi mật khẩu định kỳ để nâng cao bảo mật tài khoản cá nhân mà không phụ thuộc vào bộ phận IT/Admin.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Nhóm thông tin tài khoản (Tên đăng nhập, Quyền hạn, Mã nhân viên, Họ tên nhân viên), Nhóm đổi mật khẩu (Mật khẩu hiện tại, Mật khẩu mới, Nhập lại mật khẩu mới, Checkbox hiển thị mật khẩu), Nút Lưu Thay Đổi.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Mật khẩu cũ đang dùng, Mật khẩu mới mong muốn, Mật khẩu xác nhận.

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Kiểm tra mật khẩu cũ: Băm SHA-256 mật khẩu cũ và so khớp với trường MatKhau trong CSDL.
2. Kiểm tra nghiệp vụ mật khẩu mới: Mật khẩu mới phải khác mật khẩu cũ, độ dài >= 6 ký tự, và phải trùng khớp hoàn toàn với ô Nhập lại mật khẩu.
3. Cập nhật: Băm SHA-256 mật khẩu mới và gọi UPDATE TaiKhoan SET MatKhau = @NewHash WHERE TenDangNhap = @User.

### C. Dữ liệu đầu ra (Output):
Thông báo đổi mật khẩu thành công; Xóa trắng các ô mật khẩu; Ghi nhận 1 sự kiện đổi mật khẩu vào Nhật ký hoạt động.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
