# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: QUẢN LÝ DANH MỤC MÁY VI TÍNH & 14 CẤU HÌNH LINH KIỆN 3NF

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmMayViTinh`
- **Tập tin mã nguồn:** [`GUI/frmMayViTinh.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmMayViTinh.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Máy vi tính là sản phẩm giá trị cao và có cấu hình phần cứng cực kỳ phức tạp (CPU, RAM, Mainboard, VGA, Ổ cứng, Nguồn, Màn hình...). Nếu lưu trong 1 bảng phẳng sẽ gây dư thừa dữ liệu và dị thường cập nhật (Update Anomaly). Chức năng này quản lý máy tính theo chuẩn hóa 3NF, tự động đề xuất giá bán chuẩn lợi nhuận 10% và quản lý ảnh sản phẩm trực quan.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Chia làm 4 cụm: Cụm thông tin định danh (txtMaMayVT, txtTenMayVT), Cụm 14 ComboBox chọn linh kiện chuẩn 3NF (cboChip, cboRam, cboOCung, cboVGA...), Cụm kinh doanh (txtGiaNhap, txtGiaBan, txtSoLuong, picAnh), Cụm chức năng (Thêm, Sửa, Xóa, Lưu, Bỏ qua) và Lưới dữ liệu dgvMayViTinh hiển thị danh sách.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Mã máy tính, Tên máy, Lựa chọn linh kiện từ 14 ComboBox, Giá nhập, Ảnh sản phẩm (.jpg/.png).

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Auto Pricing Logic: Sự kiện txtGiaNhap_TextChanged tự động tính: txtGiaBan.Text = string.Format("{0:N0}", giaNhap * 1.10m) giúp đảm bảo tỷ suất sinh lời tối thiểu 10% nhưng người dùng vẫn có thể điều chỉnh linh hoạt.
2. Validation: Kiểm tra trùng khóa chính qua MayViTinhBUS.CheckKey(maMay), kiểm tra số lượng >= 0, giá nhập > 0.
3. Image Handling: Nạp ảnh bằng cơ chế FileStream không khóa tệp (Functions.LoadImageWithoutLock) để tránh lỗi tệp bị chiếm dụng khi xóa/sửa.
4. Persistence: Đóng gói MayViTinhDTO -> gọi MayViTinhBUS -> MayViTinhDAL thực thi Stored Procedure sp_InsertMayViTinh / sp_UpdateMayViTinh.

### C. Dữ liệu đầu ra (Output):
Thông tin máy tính được lưu bền vững vào bảng MayViTinh trong SQL Server; DataGridView tự động cuộn đến dòng mới; Hình ảnh hiển thị xem trước sắc nét; Thông báo thành công và làm mới ô nhập.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
