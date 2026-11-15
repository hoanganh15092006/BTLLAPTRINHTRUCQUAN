# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: CẤU HÌNH HỆ THỐNG, GIAO DIỆN THEME & SAO LƯU/PHỤC HỒI CSDL

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmCaiDat`
- **Tập tin mã nguồn:** [`GUI/frmCaiDat.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmCaiDat.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Dữ liệu kinh doanh và danh mục máy tính là tài sản vô giá của cửa hàng. Phòng ngừa các sự cố phần cứng, virus tống tiền hoặc hỏng hóc máy tính, chức năng này cho phép Admin sao lưu (Backup) toàn bộ CSDL ra tệp .bak an toàn và phục hồi (Restore) lại nguyên trạng chỉ với vài thao tác trực quan mà không cần kiến thức quản trị CSDL chuyên sâu.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Vùng cài đặt Giao diện Theme (Sáng/Tối, Bảng màu chủ đạo), Vùng Sao lưu CSDL (Nút Chọn thư mục lưu, Nút Thực Hiện Sao Lưu), Vùng Phục hồi CSDL (Nút Chọn file .bak, Nút Thực Hiện Phục Hồi), Thanh tiến trình ProgressBar và Nhật ký trạng thái.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Thư mục muốn lưu tệp sao lưu hoặc đường dẫn tệp sao lưu .bak muốn phục hồi.

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Xử lý Sao Lưu (Backup): Xây dựng câu lệnh T-SQL hệ thống:
   BACKUP DATABASE QLBanMayViTinh TO DISK = @BackupPath WITH FORMAT, INIT, NAME = 'QLBanMayViTinh-Full Backup'.
2. Xử lý Phục Hồi (Restore): Đưa CSDL về chế độ độc quyền để ngắt các kết nối đang mở:
   ALTER DATABASE QLBanMayViTinh SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
   Sau đó thực thi lệnh RESTORE DATABASE QLBanMayViTinh FROM DISK = @RestorePath WITH REPLACE;
   Cuối cùng chuyển CSDL về chế độ đa người dùng: ALTER DATABASE QLBanMayViTinh SET MULTI_USER.
3. Quản lý Theme: Lưu cấu hình màu sắc vào App.config hoặc file Settings.

### C. Dữ liệu đầu ra (Output):
Tệp sao lưu .bak được tạo thành công trên ổ cứng; Hoặc toàn bộ CSDL được phục hồi nguyên vẹn về thời điểm sao lưu kèm thông báo hoàn tất.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
