# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: KHÔI PHỤC MẬT KHẨU TỰ ĐỘNG QUA XÁC THỰC ĐA LỚP

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmQuenMatKhau`
- **Tập tin mã nguồn:** [`GUI/frmQuenMatKhau.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmQuenMatKhau.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Xử lý tình huống nhân viên quên mật khẩu một cách tự động, nhanh chóng mà không làm gián đoạn ca bán hàng, đồng thời vẫn đảm bảo người yêu cầu khôi phục chính là chủ nhân thực sự của tài khoản.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Ô nhập Tên tài khoản cần khôi phục, Ô nhập Số điện thoại hoặc Email xác minh đã đăng ký trong hồ sơ nhân viên, Nút 'Xác Nhận Khôi Phục', Nhãn hiển thị mật khẩu mới.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Tên đăng nhập và Số điện thoại/Email xác minh.

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Truy vấn chéo 2 bảng: SELECT tk.TenDangNhap FROM TaiKhoan tk INNER JOIN NhanVien nv ON tk.MaNV = nv.MaNV WHERE tk.TenDangNhap = @User AND nv.DienThoai = @Phone.
2. Nếu thông tin hoàn toàn trùng khớp: Hệ thống tự động sinh một mật khẩu ngẫu nhiên an toàn (hoặc mật khẩu mặc định 123456), thực hiện băm SHA-256 và cập nhật lại vào CSDL.
3. Ghi log sự kiện khôi phục mật khẩu vào Audit Log.

### C. Dữ liệu đầu ra (Output):
Hiển thị thông báo cấp mật khẩu mới thành công, hiển thị mật khẩu tạm thời cho người dùng và yêu cầu người dùng phải đổi mật khẩu ngay sau khi đăng nhập.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
