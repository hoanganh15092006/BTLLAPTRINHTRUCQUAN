# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: AUDIT LOG - NHẬT KÝ HOẠT ĐỘNG & TRUY VẾT THAO TÁC

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmNhatKyHoatDong`
- **Tập tin mã nguồn:** [`GUI/frmNhatKyHoatDong.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmNhatKyHoatDong.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Phục vụ công tác thanh tra và kiểm soát nội bộ. Khi xảy ra chênh lệch kho hoặc sửa đổi giá bán bất thường, hệ thống cung cấp bằng chứng minh bạch: Ai đã làm? Thao tác gì? Trên bảng dữ liệu nào? Vào thời điểm chính xác nào?

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Thanh tìm kiếm theo Người thực hiện và Hành động (Đăng nhập, Thêm, Sửa, Xóa), Bộ lọc ngày, Lưới dgvNhatKy hiển thị: Mã nhật ký, Thời gian, Người thực hiện, Hành động, Bảng tác động, Mô tả chi tiết, Địa chỉ máy tính.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Hệ thống tự động ghi nhận ngầm (người dùng chỉ thực hiện tra cứu và lọc theo tiêu chí mong muốn).

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Ghi nhận ngầm: Mỗi khi thực thi lệnh Thêm/Sửa/Xóa tại bất kỳ Form nào, hàm tĩnh Functions.LogAction(nguoiDung, hanhDong, chiTiet) tự động thêm 1 dòng vào bảng NhatKyHoatDong với hàm thời gian GETDATE().
2. Nạp dữ liệu: Truy vấn SELECT ... ORDER BY ThoiGian DESC để đưa các hành động mới nhất lên đầu danh sách.

### C. Dữ liệu đầu ra (Output):
Bảng nhật ký hoạt động chi tiết, chỉ đọc (Read-Only), không ai (kể cả Admin) được phép sửa đổi hay xóa từng dòng nhật ký trên giao diện, đảm bảo tính toàn vẹn bằng chứng.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
