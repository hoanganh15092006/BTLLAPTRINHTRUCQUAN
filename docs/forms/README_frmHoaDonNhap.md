# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: LẬP HÓA ĐƠN NHẬP KHO MASTER-DETAIL & TỰ ĐỘNG ĐỒNG BỘ GIÁ VỐN

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmHoaDonNhap`
- **Tập tin mã nguồn:** [`GUI/frmHoaDonNhap.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmHoaDonNhap.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Quản lý việc nhập máy tính và linh kiện từ Nhà cung cấp. Cần tự động cập nhật tăng số lượng hàng hóa trong kho, đồng thời tự động cập nhật lại giá vốn (Giá nhập) của sản phẩm trong danh mục máy tính để làm cơ sở định giá bán mới, tránh thất thoát do biến động giá thị trường.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Card Master phiếu nhập (txtMaHDN, dtpNgayNhap, cboMaNCC, cboMaNV), Card Detail nhập hàng (cboMaMay, txtSoLuong, txtDonGiaNhap, txtThanhTien), Lưới chi tiết hàng nhập dgvChiTiet, Khung tổng tiền, Nút Tạo mới, Thêm hàng, Xóa dòng, Hủy hóa đơn, In phiếu nhập.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Nhà cung cấp, Ngày nhập, Máy vi tính cần nhập thêm, Số lượng nhập và Đơn giá nhập theo hóa đơn NCC.

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Tính thành tiền: txtSoLuong_TextChanged tính Thành tiền = SL nhập * Đơn giá nhập.
2. Ghi nhận giao dịch: Thêm dòng vào ChiTietHDN.
3. Đồng bộ dữ liệu lõi qua Trigger trg_ChiTietHDNhap_Insert:
   - Tăng số lượng tồn kho: MayViTinh.SoLuong = MayViTinh.SoLuong + @SoLuongNhap
   - Cập nhật giá vốn mới: MayViTinh.GiaNhap = @DonGiaNhap
   - Tự động điều chỉnh giá bán đề xuất: MayViTinh.GiaBan = @DonGiaNhap * 1.10 (lãi 10%)
   - Cộng dồn TongTien phiếu nhập trong bảng HoaDonNhap.

### C. Dữ liệu đầu ra (Output):
Sản phẩm trong kho được tăng số lượng; Giá vốn mới và giá bán mới được tự động đồng bộ trên toàn hệ thống; Lưới chi tiết hiển thị danh mục hàng nhập kèm tổng thanh toán NCC.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
