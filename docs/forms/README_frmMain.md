# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: MÀN HÌNH CHÍNH BENTO GRID DASHBOARD & ĐIỀU HƯỚNG SDI

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmMain`
- **Tập tin mã nguồn:** [`GUI/frmMain.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmMain.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Cửa hàng máy tính có rất nhiều phân hệ nghiệp vụ. Nếu dùng mô hình cửa sổ trôi nổi (MDI cũ) hoặc mở hàng loạt Form độc lập sẽ gây rối mắt, giật màn hình và khó quản lý trạng thái. Kiến trúc Single Document Interface (SDI) kết hợp Bento Grid Dashboard giúp người quản lý nhìn thấy ngay các chỉ số sống (KPI) của cửa hàng (doanh thu hôm nay, số máy đã bán, cảnh báo hàng sắp hết) ngay khi mở phần mềm.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Bố cục dạng Bento Grid hiện đại chia 3 phân vùng: Sidebar bên trái (chứa các nút điều hướng phân hệ có icon bo góc), Header trên cùng (hiển thị thông tin phiên làm việc, thời gian thực và nút Đăng xuất), Vùng trung tâm (pnlChildForm đóng vai trò Shell Container để nhúng các Form nghiệp vụ con).

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Sự kiện người dùng click vào các nút điều hướng trên Sidebar (btnMayViTinh, btnHoaDonBan, btnHoaDonNhap, btnBaoCaoThongKe...).

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
Phương thức cốt lõi OpenChildForm(Form childForm):
1. Kiểm tra nếu có activeForm đang mở thì gọi activeForm.Close() để giải phóng tài nguyên bộ nhớ GDI+.
2. Cấu hình Form con: childForm.TopLevel = false; childForm.FormBorderStyle = FormBorderStyle.None; childForm.Dock = DockStyle.Fill.
3. Đưa Form con vào thùng chứa: pnlChildForm.Controls.Add(childForm); pnlChildForm.Tag = childForm; childForm.BringToFront(); childForm.Show().
4. Cập nhật thẻ chỉ số KPI: Tự động chạy truy vấn tổng hợp doanh thu ngày và tồn kho từ SQL Server để cập nhật lên các Card số liệu.

### C. Dữ liệu đầu ra (Output):
Form con được nhúng mượt mà vào trung tâm màn hình chính không hề có độ trễ giật cục; Thẻ điều hướng được đổi màu Active; Tiêu đề Header hiển thị đúng tên phân hệ đang làm việc.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
