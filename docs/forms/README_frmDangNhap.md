# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: MÀN HÌNH ĐĂNG NHẬP & XÁC THỰC BẢO MẬT

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmDangNhap`
- **Tập tin mã nguồn:** [`GUI/frmDangNhap.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmDangNhap.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Bảo vệ an toàn dữ liệu doanh nghiệp, ngăn chặn truy cập trái phép từ bên ngoài và phân định ranh giới trách nhiệm theo đúng chức năng (Admin toàn quyền hệ thống, BanHang chỉ lập hóa đơn và xem tồn kho, ThuKho lập phiếu nhập và quản lý kho linh kiện). Không cho phép một nhân viên bán hàng tự ý sửa giá vốn hay xem bảng lương của nhân viên khác.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Thiết kế giao diện phẳng hiện đại gồm 2 cột: Cột bên trái hiển thị Banner thương hiệu và logo cửa hàng máy tính; Cột bên phải chứa các Input Controls (txtTenDangNhap, txtMatKhau, chkHienMatKhau), Action Controls (btnDangNhap, btnThoat, lblQuenMatKhau). Tầng GUI tiếp nhận chuỗi đăng nhập, không truy vấn CSDL trực tiếp mà đóng gói dữ liệu và gọi TaiKhoanBUS -> TaiKhoanDAL.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Tên đăng nhập (Username) và Mật khẩu (Password) dạng văn bản thô do người dùng nhập từ bàn phím.

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Validation: Kiểm tra không được để trống (string.IsNullOrWhiteSpace) và độ dài tối thiểu.
2. Security Hashing: Gọi SecurityHelper.HashSHA256(password) để băm mật khẩu một chiều thành chuỗi hex 64 ký tự an toàn.
3. Business & Data Layer: Gọi TaiKhoanBUS.Login(user, hash) -> TaiKhoanDAL thực thi câu lệnh SQL Parameterized: SELECT * FROM TaiKhoan WHERE TenDangNhap = @User AND MatKhau = @Hash AND TrangThai = 1.
4. Session State: Nếu thành công, lưu thông tin vào Functions.CurrentRole, Functions.CurrentUsername, ghi vết vào bảng NhatKyHoatDong (Audit Log).

### C. Dữ liệu đầu ra (Output):
Nếu xác thực đúng: Ẩn frmDangNhap, khởi tạo và hiển thị frmMain, tự động cấu hình ẩn/hiện các chức năng trên Sidebar theo vai trò (Role-Based Access Control). Nếu sai: Hiển thị MessageBox cảnh báo màu đỏ, tự động xóa trắng ô mật khẩu và focus lại con trỏ chuột.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
