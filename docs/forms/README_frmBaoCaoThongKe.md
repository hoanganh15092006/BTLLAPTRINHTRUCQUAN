# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: BÁO CÁO DOANH THU, TỒN KHO, IN ẤN PRINT PREVIEW & XUẤT PDF/EXCEL

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmBaoCaoThongKe`
- **Tập tin mã nguồn:** [`GUI/frmBaoCaoThongKe.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmBaoCaoThongKe.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Ban giám đốc và chủ cửa hàng cần số liệu chính xác để ra quyết định kinh doanh: mặt hàng nào tồn kho nhiều để xả hàng, tháng này lãi bao nhiêu, nhân viên nào bán xuất sắc để khen thưởng. Đặc biệt, chức năng này đáp ứng 100% barem chấm điểm của cô giáo: Báo cáo có thể Xem trước bản in A4 (Print Preview tương đương Crystal Reports), Xuất file PDF chính thức có chữ ký và Xuất file Excel phân tích.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Thanh 4 Thẻ KPI Bento Grid (Tổng giá trị tồn, Tổng tiền nhập, Tổng tiền bán, Lợi nhuận tạm tính), Cụm bộ lọc kỳ báo cáo (Radio chọn: Tồn kho, Nhập hàng, Bán hàng, Top 5 nhân viên; ComboBox chọn: Tháng, Quý, Năm), Lưới dgvBaoCao, Thanh nút lệnh (Xem Báo Cáo, In Báo Cáo, Xuất PDF, Xuất Excel, Đóng).

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Lựa chọn loại báo cáo và khoảng thời gian (Tháng/Quý/Năm).

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Xử lý số liệu (BaoCaoBUS): Thực thi các Stored Procedures tổng hợp: sp_ThongKeDoanhThu, sp_Top5BanChay, sp_CanhBaoTonKho với các hàm gom nhóm SUM, COUNT, GROUP BY. Tính toán Lợi nhuận = Doanh thu bán - Tiền nhập hàng.
2. Xử lý bản in đồ họa (ReportPrintHelper): Tính toán tỷ trọng cột thông minh (Tên máy tính chiếm tỷ trọng lớn nhất, co giãn tự động chiều cao dòng để không bị đè chữ), vẽ tiêu đề cửa hàng, bảng kẻ viền, tổng kết số liệu và 3 khung chữ ký (Người lập biểu, Kế toán trưởng, Giám đốc).
3. Xử lý xuất file: Kích hoạt Microsoft Print to PDF để in trực tiếp ra tệp .pdf hoặc sinh file .xls có định dạng bảng biểu chuẩn.

### C. Dữ liệu đầu ra (Output):
Hiển thị tức thời trên lưới; Cập nhật 4 thẻ KPI; Khi bấm 'In Báo Cáo' mở PrintPreviewDialog phóng to thu nhỏ rõ nét; Khi bấm 'Xuất PDF' sinh file PDF hoàn chỉnh và tự động mở lên.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
