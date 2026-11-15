# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: QUẢN TRỊ DANH MỤC DÙNG CHUNG TÍCH HỢP 4-TRONG-1

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmDanhMucHeThong`
- **Tập tin mã nguồn:** [`GUI/frmDanhMucHeThong.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmDanhMucHeThong.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Thay vì tạo 4 Form rời rạc làm phân mảnh giao diện và khó bảo trì, hệ thống tích hợp 4 danh mục nền tảng vào 1 màn hình duy nhất (Khách hàng, Nhà cung cấp, Nhân viên, và Danh mục cấu hình linh kiện phần cứng). Giúp người dùng chuyển đổi quản trị linh hoạt giữa các đối tượng chỉ bằng 1 cú click chuột.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
TabControl gồm 4 tab độc lập: Tab 1 (Khách Hàng), Tab 2 (Nhà Cung Cấp), Tab 3 (Nhân Viên), Tab 4 (Linh Kiện Phần Cứng). Mỗi tab đều có cụm Input Controls riêng, thanh công cụ chuẩn (Thêm, Sửa, Xóa, Lưu, Bỏ qua) và DataGridView hiển thị dữ liệu riêng biệt.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Thông tin khách hàng (Tên, SĐT, Địa chỉ), Nhà cung cấp (Tên, SĐT, Địa chỉ), Nhân viên (Tên, Giới tính, Ngày sinh, Địa chỉ, SĐT), hoặc Tên linh kiện (Loại, Hãng, Chip, RAM...).

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Dynamic Tab Handling: Sự kiện tabControl_SelectedIndexChanged nhận biết tab đang chọn để nạp dữ liệu tương ứng.
2. Validation: Kiểm tra trùng mã, kiểm tra số điện thoại hợp lệ (chỉ chứa chữ số qua Functions.OnlyInteger).
3. Referential Integrity Check: Trước khi xóa một Khách hàng hoặc Nhân viên, hệ thống kiểm tra khóa ngoại (nếu khách hàng/nhân viên đã có hóa đơn trong CSDL thì kiên quyết chặn xóa để bảo vệ toàn vẹn dữ liệu kế toán).
4. Persistence: Thực thi câu lệnh SQL Parameterized tương ứng với từng thực thể.

### C. Dữ liệu đầu ra (Output):
Cập nhật trực tiếp lên DataGridView của tab tương ứng; Dữ liệu đồng bộ ngay lập tức sang các ComboBox chọn lựa của các Form Hóa đơn bán và Hóa đơn nhập; Thông báo thành công.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
