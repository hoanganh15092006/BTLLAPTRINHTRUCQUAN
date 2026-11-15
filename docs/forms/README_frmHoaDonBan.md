# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: LẬP HÓA ĐƠN BÁN HÀNG MASTER-DETAIL & CHỐNG XUẤT ÂM KHO

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmHoaDonBan`
- **Tập tin mã nguồn:** [`GUI/frmHoaDonBan.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmHoaDonBan.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Nghiệp vụ sống còn của cửa hàng. Vấn đề nhức nhối nhất trong quản lý bán lẻ là NHÂN VIÊN XUẤT ÂM KHO (bán hàng khi kho đã hết hoặc không đủ số lượng), dẫn đến tranh chấp với khách hàng và sai lệch sổ sách kế toán. Chức năng này giải quyết triệt để bài toán chống xuất âm kho ở cả 2 cấp độ (Ứng dụng C# và Lõi CSDL Trigger), đồng thời tự động hóa hoàn toàn việc tính tiền, đọc số thành chữ và in hóa đơn/xuất PDF.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Mô hình Master-Detail chuẩn mực: Card Master (txtMaHDB, dtpNgayBan, cboMaNV, cboMaKhach, txtDienThoai, txtDiaChi), Card Detail (cboMaMay, txtTenMay, txtTonKho, txtSoLuong, txtDonGia, txtThanhTien), Lưới giỏ hàng dgvChiTiet, Cụm thanh toán (txtTongTien, lblTongTienChu), Cụm hành động (Tạo Mới, Thêm Hàng, Xóa Dòng, Hủy HĐ, In Hóa Đơn / Xuất PDF).

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Khách hàng, Nhân viên bán hàng, Chọn máy vi tính trong kho, Số lượng khách cần mua.

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Load Tồn kho tức thì: cboMaMay_SelectedIndexChanged lấy ngay SoLuong tồn từ DB nạp vào txtTonKho và txtDonGia.
2. Tính thành tiền thời gian thực: txtSoLuong_TextChanged tính ngay ThanhTien = SoLuong * DonGia.
3. CHỐNG XUẤT ÂM KHO CẤP 1 (GUI/BUS): Khi bấm Thêm Hàng, kiểm tra if (slBan > tonKho) -> Chặn đứng ngay lập tức, hiển thị cảnh báo: "Sản phẩm chỉ còn tồn {tonKho} chiếc, không đủ xuất {slBan} chiếc!".
4. CHỐNG XUẤT ÂM KHO CẤP 2 (Database Trigger): Trigger trg_ChiTietHDBan_Insert trên SQL Server kiểm tra số lượng tồn, nếu âm sẽ ROLLBACK TRANSACTION và ném lỗi RAISERROR.
5. Cập nhật tự động: Trigger tự động trừ tồn kho và cộng dồn TongTien bảng Master.

### C. Dữ liệu đầu ra (Output):
Giỏ hàng cập nhật dòng sản phẩm; Ô txtTonKho giảm ngay lập tức; Tổng tiền tự động nhảy số kèm dòng chữ số tiền bằng chữ tiếng Việt (Functions.ChuyenSoSangChu); Mở khóa nút In HĐ; Cho phép in phiếu xuất kho kiêm bảo hành A4 xem trước hoặc xuất ra tệp PDF.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
