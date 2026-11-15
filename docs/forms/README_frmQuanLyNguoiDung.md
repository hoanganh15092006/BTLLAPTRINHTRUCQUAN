# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: QUẢN TRỊ NGƯỜI DÙNG & PHÂN QUYỀN BẢO MẬT RBAC

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmQuanLyNguoiDung`
- **Tập tin mã nguồn:** [`GUI/frmQuanLyNguoiDung.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmQuanLyNguoiDung.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Đảm bảo an ninh thông tin nội bộ. Phân định rõ ràng trách nhiệm của từng nhân sự: Tránh tình trạng nhân viên tự ý cấp quyền cho mình hoặc xóa nhầm tài khoản của người khác.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Vùng nhập thông tin tài khoản (Tên đăng nhập, Mật khẩu, Chọn vai trò: Admin, BanHang, ThuKho, Trạng thái hoạt động), Lưới danh sách người dùng dgvTaiKhoan, Cụm nút lệnh (Thêm tài khoản, Đổi mật khẩu, Khóa/Mở khóa tài khoản, Xóa).

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Tên đăng nhập mới, Mật khẩu ban đầu, Vai trò được phân công.

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Security Hash: Băm mật khẩu qua SHA-256 trước khi lưu CSDL.
2. Ràng buộc bảo vệ Admin: Không cho phép người dùng tự xóa tài khoản của chính mình khi đang đăng nhập, không cho phép xóa tài khoản Admin gốc của hệ thống.
3. Cập nhật trạng thái: Có tính năng Khóa tài khoản (TrangThai = 0) khi nhân viên nghỉ việc thay vì xóa hẳn, giúp bảo toàn lịch sử các hóa đơn nhân viên đó từng lập.

### C. Dữ liệu đầu ra (Output):
Lưới tài khoản cập nhật tức thì; Tài khoản bị khóa sẽ không thể vượt qua bước kiểm tra tại màn hình Đăng nhập frmDangNhap.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
