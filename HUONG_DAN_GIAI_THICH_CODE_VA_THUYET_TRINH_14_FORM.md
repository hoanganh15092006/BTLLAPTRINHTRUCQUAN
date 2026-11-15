# CẨM NANG THUYẾT TRÌNH BẢO VỆ ĐỀ TÀI & GIẢI THÍCH CHI TIẾT MÃ NGUỒN 14 FORM
## ĐỀ TÀI: HỆ THỐNG QUẢN LÝ CỬA HÀNG BÁN MÁY VI TÍNH (QLBanMayViTinh)
**Học phần:** Lập trình trực quan | **Giảng viên hướng dẫn:** Cao Thị Luyên | **Nhóm:** 13 (CNTT Việt – Anh 1 K65)

---

> ### 🎯 QUY TẮC VÀNG ĐÁNH GIÁ CỦA GIẢNG VIÊN CAO THỊ LUYÊN:
> *"Không chỉ nói mỗi chức năng, mà phải làm rõ: **TẠI SAO** làm chức năng này, **THIẾT KẾ** ra sao, và **XỬ LÝ CODE** như thế nào để biến **INPUT thành OUTPUT**."*

Tài liệu này là cẩm nang toàn diện chuẩn bị cho toàn bộ 5 thành viên trong nhóm 13 bảo vệ đồ án, cung cấp câu trả lời chi tiết và chuẩn chỉ cho từng Form trong hệ thống theo đúng 3 trụ cột chấm điểm.

---

# MỤC LỤC 14 GIAO DIỆN (LỚP GUI)
1. [`frmDangNhap` - Màn hình Đăng nhập & Xác thực bảo mật](#1-form-dang-nhap-frmdangnhap)
2. [`frmMain` - Màn hình Chính Bento Grid Dashboard & Điều hướng SDI](#2-form-chinh-frmmain)
3. [`frmMayViTinh` - Quản lý Máy Vi Tính & 14 Cấu hình Linh kiện 3NF](#3-form-quan-ly-may-vi-tinh-frmmayvitinh)
4. [`frmHoaDonBan` - Lập Hóa Đơn Bán Hàng Master-Detail & Chống Xuất Âm Kho](#4-form-hoa-don-ban-hang-frmhoadonban)
5. [`frmHoaDonNhap` - Lập Hóa Đơn Nhập Kho Master-Detail & Tự Động Đồng Bộ Giá Vốn](#5-form-hoa-don-nhap-hang-frmhoadonnhap)
6. [`frmDanhMucHeThong` - Quản Trị Danh Mục Dùng Chung Tích Hợp 4-trong-1](#6-form-danh-muc-he-thong-frmdanhmuchethong)
7. [`frmTimKiem` - Tra Cứu Đa Tiêu Chí Động & Lọc Dữ Liệu Thông Minh](#7-form-tim-kiem-va-tra-cuu-dong-frmtimkiem)
8. [`frmBaoCaoThongKe` - Báo Cáo Doanh Thu, Tồn Kho, In Ấn Print Preview & Xuất PDF/Excel](#8-form-bao-cao-thong-ke-frmbaocaothongke)
9. [`frmQuanLyNguoiDung` - Quản Trị Người Dùng & Phân Quyền Bảo Mật RBAC](#9-form-quan-ly-nguoi-dung-frmquanlynguoidung)
10. [`frmNhatKyHoatDong` - Audit Log - Nhật Ký Hoạt Động & Truy Vết Thao Tác](#10-form-nhat-ky-hoat-dong-frmnhatkyhoatdong)
11. [`frmHoSoCaNhan` - Hồ Sơ Cá Nhân & Tự Đổi Mật Khẩu An Toàn](#11-form-ho-so-ca-nhan-frmhosocanhan)
12. [`frmDangKy` - Đăng Ký Tài Khoản Mới Cho Nhân Viên](#12-form-dang-ky-frmdangky)
13. [`frmQuenMatKhau` - Khôi Phục Mật Khẩu Tự Động Qua Xác Thực Đa Lớp](#13-form-quen-mat-khau-frmquenmatkhau)
14. [`frmCaiDat` - Cấu Hình Hệ Thống, Giao Diện Theme & Sao Lưu/Phục Hồi CSDL](#14-form-cai-dat-frmcaidat)

---

## 1. FORM: MÀN HÌNH ĐĂNG NHẬP & XÁC THỰC BẢO MẬT (`frmDangNhap`)
- **Tập tin mã nguồn:** [`GUI/frmDangNhap.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmDangNhap.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Bảo vệ an toàn dữ liệu doanh nghiệp, ngăn chặn truy cập trái phép từ bên ngoài và phân định ranh giới trách nhiệm theo đúng chức năng (Admin toàn quyền hệ thống, BanHang chỉ lập hóa đơn và xem tồn kho, ThuKho lập phiếu nhập và quản lý kho linh kiện). Không cho phép một nhân viên bán hàng tự ý sửa giá vốn hay xem bảng lương của nhân viên khác.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Thiết kế giao diện phẳng hiện đại gồm 2 cột: Cột bên trái hiển thị Banner thương hiệu và logo cửa hàng máy tính; Cột bên phải chứa các Input Controls (txtTenDangNhap, txtMatKhau, chkHienMatKhau), Action Controls (btnDangNhap, btnThoat, lblQuenMatKhau). Tầng GUI tiếp nhận chuỗi đăng nhập, không truy vấn CSDL trực tiếp mà đóng gói dữ liệu và gọi TaiKhoanBUS -> TaiKhoanDAL.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Tên đăng nhập (Username) và Mật khẩu (Password) dạng văn bản thô do người dùng nhập từ bàn phím.

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmDangNhap:
1. Validation: Kiểm tra không được để trống (string.IsNullOrWhiteSpace) và độ dài tối thiểu.
2. Security Hashing: Gọi SecurityHelper.HashSHA256(password) để băm mật khẩu một chiều thành chuỗi hex 64 ký tự an toàn.
3. Business & Data Layer: Gọi TaiKhoanBUS.Login(user, hash) -> TaiKhoanDAL thực thi câu lệnh SQL Parameterized: SELECT * FROM TaiKhoan WHERE TenDangNhap = @User AND MatKhau = @Hash AND TrangThai = 1.
4. Session State: Nếu thành công, lưu thông tin vào Functions.CurrentRole, Functions.CurrentUsername, ghi vết vào bảng NhatKyHoatDong (Audit Log).
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Nếu xác thực đúng: Ẩn frmDangNhap, khởi tạo và hiển thị frmMain, tự động cấu hình ẩn/hiện các chức năng trên Sidebar theo vai trò (Role-Based Access Control). Nếu sai: Hiển thị MessageBox cảnh báo màu đỏ, tự động xóa trắng ô mật khẩu và focus lại con trỏ chuột.

---

## 2. FORM: MÀN HÌNH CHÍNH BENTO GRID DASHBOARD & ĐIỀU HƯỚNG SDI (`frmMain`)
- **Tập tin mã nguồn:** [`GUI/frmMain.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmMain.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Cửa hàng máy tính có rất nhiều phân hệ nghiệp vụ. Nếu dùng mô hình cửa sổ trôi nổi (MDI cũ) hoặc mở hàng loạt Form độc lập sẽ gây rối mắt, giật màn hình và khó quản lý trạng thái. Kiến trúc Single Document Interface (SDI) kết hợp Bento Grid Dashboard giúp người quản lý nhìn thấy ngay các chỉ số sống (KPI) của cửa hàng (doanh thu hôm nay, số máy đã bán, cảnh báo hàng sắp hết) ngay khi mở phần mềm.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Bố cục dạng Bento Grid hiện đại chia 3 phân vùng: Sidebar bên trái (chứa các nút điều hướng phân hệ có icon bo góc), Header trên cùng (hiển thị thông tin phiên làm việc, thời gian thực và nút Đăng xuất), Vùng trung tâm (pnlChildForm đóng vai trò Shell Container để nhúng các Form nghiệp vụ con).

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Sự kiện người dùng click vào các nút điều hướng trên Sidebar (btnMayViTinh, btnHoaDonBan, btnHoaDonNhap, btnBaoCaoThongKe...).

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmMain:
Phương thức cốt lõi OpenChildForm(Form childForm):
1. Kiểm tra nếu có activeForm đang mở thì gọi activeForm.Close() để giải phóng tài nguyên bộ nhớ GDI+.
2. Cấu hình Form con: childForm.TopLevel = false; childForm.FormBorderStyle = FormBorderStyle.None; childForm.Dock = DockStyle.Fill.
3. Đưa Form con vào thùng chứa: pnlChildForm.Controls.Add(childForm); pnlChildForm.Tag = childForm; childForm.BringToFront(); childForm.Show().
4. Cập nhật thẻ chỉ số KPI: Tự động chạy truy vấn tổng hợp doanh thu ngày và tồn kho từ SQL Server để cập nhật lên các Card số liệu.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Form con được nhúng mượt mà vào trung tâm màn hình chính không hề có độ trễ giật cục; Thẻ điều hướng được đổi màu Active; Tiêu đề Header hiển thị đúng tên phân hệ đang làm việc.

---

## 3. FORM: QUẢN LÝ DANH MỤC MÁY VI TÍNH & 14 CẤU HÌNH LINH KIỆN 3NF (`frmMayViTinh`)
- **Tập tin mã nguồn:** [`GUI/frmMayViTinh.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmMayViTinh.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Máy vi tính là sản phẩm giá trị cao và có cấu hình phần cứng cực kỳ phức tạp (CPU, RAM, Mainboard, VGA, Ổ cứng, Nguồn, Màn hình...). Nếu lưu trong 1 bảng phẳng sẽ gây dư thừa dữ liệu và dị thường cập nhật (Update Anomaly). Chức năng này quản lý máy tính theo chuẩn hóa 3NF, tự động đề xuất giá bán chuẩn lợi nhuận 10% và quản lý ảnh sản phẩm trực quan.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Chia làm 4 cụm: Cụm thông tin định danh (txtMaMayVT, txtTenMayVT), Cụm 14 ComboBox chọn linh kiện chuẩn 3NF (cboChip, cboRam, cboOCung, cboVGA...), Cụm kinh doanh (txtGiaNhap, txtGiaBan, txtSoLuong, picAnh), Cụm chức năng (Thêm, Sửa, Xóa, Lưu, Bỏ qua) và Lưới dữ liệu dgvMayViTinh hiển thị danh sách.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Mã máy tính, Tên máy, Lựa chọn linh kiện từ 14 ComboBox, Giá nhập, Ảnh sản phẩm (.jpg/.png).

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmMayViTinh:
1. Auto Pricing Logic: Sự kiện txtGiaNhap_TextChanged tự động tính: txtGiaBan.Text = string.Format("{0:N0}", giaNhap * 1.10m) giúp đảm bảo tỷ suất sinh lời tối thiểu 10% nhưng người dùng vẫn có thể điều chỉnh linh hoạt.
2. Validation: Kiểm tra trùng khóa chính qua MayViTinhBUS.CheckKey(maMay), kiểm tra số lượng >= 0, giá nhập > 0.
3. Image Handling: Nạp ảnh bằng cơ chế FileStream không khóa tệp (Functions.LoadImageWithoutLock) để tránh lỗi tệp bị chiếm dụng khi xóa/sửa.
4. Persistence: Đóng gói MayViTinhDTO -> gọi MayViTinhBUS -> MayViTinhDAL thực thi Stored Procedure sp_InsertMayViTinh / sp_UpdateMayViTinh.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Thông tin máy tính được lưu bền vững vào bảng MayViTinh trong SQL Server; DataGridView tự động cuộn đến dòng mới; Hình ảnh hiển thị xem trước sắc nét; Thông báo thành công và làm mới ô nhập.

---

## 4. FORM: LẬP HÓA ĐƠN BÁN HÀNG MASTER-DETAIL & CHỐNG XUẤT ÂM KHO (`frmHoaDonBan`)
- **Tập tin mã nguồn:** [`GUI/frmHoaDonBan.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmHoaDonBan.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Nghiệp vụ sống còn của cửa hàng. Vấn đề nhức nhối nhất trong quản lý bán lẻ là NHÂN VIÊN XUẤT ÂM KHO (bán hàng khi kho đã hết hoặc không đủ số lượng), dẫn đến tranh chấp với khách hàng và sai lệch sổ sách kế toán. Chức năng này giải quyết triệt để bài toán chống xuất âm kho ở cả 2 cấp độ (Ứng dụng C# và Lõi CSDL Trigger), đồng thời tự động hóa hoàn toàn việc tính tiền, đọc số thành chữ và in hóa đơn/xuất PDF.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Mô hình Master-Detail chuẩn mực: Card Master (txtMaHDB, dtpNgayBan, cboMaNV, cboMaKhach, txtDienThoai, txtDiaChi), Card Detail (cboMaMay, txtTenMay, txtTonKho, txtSoLuong, txtDonGia, txtThanhTien), Lưới giỏ hàng dgvChiTiet, Cụm thanh toán (txtTongTien, lblTongTienChu), Cụm hành động (Tạo Mới, Thêm Hàng, Xóa Dòng, Hủy HĐ, In Hóa Đơn / Xuất PDF).

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Khách hàng, Nhân viên bán hàng, Chọn máy vi tính trong kho, Số lượng khách cần mua.

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmHoaDonBan:
1. Load Tồn kho tức thì: cboMaMay_SelectedIndexChanged lấy ngay SoLuong tồn từ DB nạp vào txtTonKho và txtDonGia.
2. Tính thành tiền thời gian thực: txtSoLuong_TextChanged tính ngay ThanhTien = SoLuong * DonGia.
3. CHỐNG XUẤT ÂM KHO CẤP 1 (GUI/BUS): Khi bấm Thêm Hàng, kiểm tra if (slBan > tonKho) -> Chặn đứng ngay lập tức, hiển thị cảnh báo: "Sản phẩm chỉ còn tồn {tonKho} chiếc, không đủ xuất {slBan} chiếc!".
4. CHỐNG XUẤT ÂM KHO CẤP 2 (Database Trigger): Trigger trg_ChiTietHDBan_Insert trên SQL Server kiểm tra số lượng tồn, nếu âm sẽ ROLLBACK TRANSACTION và ném lỗi RAISERROR.
5. Cập nhật tự động: Trigger tự động trừ tồn kho và cộng dồn TongTien bảng Master.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Giỏ hàng cập nhật dòng sản phẩm; Ô txtTonKho giảm ngay lập tức; Tổng tiền tự động nhảy số kèm dòng chữ số tiền bằng chữ tiếng Việt (Functions.ChuyenSoSangChu); Mở khóa nút In HĐ; Cho phép in phiếu xuất kho kiêm bảo hành A4 xem trước hoặc xuất ra tệp PDF.

---

## 5. FORM: LẬP HÓA ĐƠN NHẬP KHO MASTER-DETAIL & TỰ ĐỘNG ĐỒNG BỘ GIÁ VỐN (`frmHoaDonNhap`)
- **Tập tin mã nguồn:** [`GUI/frmHoaDonNhap.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmHoaDonNhap.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Quản lý việc nhập máy tính và linh kiện từ Nhà cung cấp. Cần tự động cập nhật tăng số lượng hàng hóa trong kho, đồng thời tự động cập nhật lại giá vốn (Giá nhập) của sản phẩm trong danh mục máy tính để làm cơ sở định giá bán mới, tránh thất thoát do biến động giá thị trường.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Card Master phiếu nhập (txtMaHDN, dtpNgayNhap, cboMaNCC, cboMaNV), Card Detail nhập hàng (cboMaMay, txtSoLuong, txtDonGiaNhap, txtThanhTien), Lưới chi tiết hàng nhập dgvChiTiet, Khung tổng tiền, Nút Tạo mới, Thêm hàng, Xóa dòng, Hủy hóa đơn, In phiếu nhập.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Nhà cung cấp, Ngày nhập, Máy vi tính cần nhập thêm, Số lượng nhập và Đơn giá nhập theo hóa đơn NCC.

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmHoaDonNhap:
1. Tính thành tiền: txtSoLuong_TextChanged tính Thành tiền = SL nhập * Đơn giá nhập.
2. Ghi nhận giao dịch: Thêm dòng vào ChiTietHDN.
3. Đồng bộ dữ liệu lõi qua Trigger trg_ChiTietHDNhap_Insert:
   - Tăng số lượng tồn kho: MayViTinh.SoLuong = MayViTinh.SoLuong + @SoLuongNhap
   - Cập nhật giá vốn mới: MayViTinh.GiaNhap = @DonGiaNhap
   - Tự động điều chỉnh giá bán đề xuất: MayViTinh.GiaBan = @DonGiaNhap * 1.10 (lãi 10%)
   - Cộng dồn TongTien phiếu nhập trong bảng HoaDonNhap.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Sản phẩm trong kho được tăng số lượng; Giá vốn mới và giá bán mới được tự động đồng bộ trên toàn hệ thống; Lưới chi tiết hiển thị danh mục hàng nhập kèm tổng thanh toán NCC.

---

## 6. FORM: QUẢN TRỊ DANH MỤC DÙNG CHUNG TÍCH HỢP 4-TRONG-1 (`frmDanhMucHeThong`)
- **Tập tin mã nguồn:** [`GUI/frmDanhMucHeThong.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmDanhMucHeThong.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Thay vì tạo 4 Form rời rạc làm phân mảnh giao diện và khó bảo trì, hệ thống tích hợp 4 danh mục nền tảng vào 1 màn hình duy nhất (Khách hàng, Nhà cung cấp, Nhân viên, và Danh mục cấu hình linh kiện phần cứng). Giúp người dùng chuyển đổi quản trị linh hoạt giữa các đối tượng chỉ bằng 1 cú click chuột.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
TabControl gồm 4 tab độc lập: Tab 1 (Khách Hàng), Tab 2 (Nhà Cung Cấp), Tab 3 (Nhân Viên), Tab 4 (Linh Kiện Phần Cứng). Mỗi tab đều có cụm Input Controls riêng, thanh công cụ chuẩn (Thêm, Sửa, Xóa, Lưu, Bỏ qua) và DataGridView hiển thị dữ liệu riêng biệt.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Thông tin khách hàng (Tên, SĐT, Địa chỉ), Nhà cung cấp (Tên, SĐT, Địa chỉ), Nhân viên (Tên, Giới tính, Ngày sinh, Địa chỉ, SĐT), hoặc Tên linh kiện (Loại, Hãng, Chip, RAM...).

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmDanhMucHeThong:
1. Dynamic Tab Handling: Sự kiện tabControl_SelectedIndexChanged nhận biết tab đang chọn để nạp dữ liệu tương ứng.
2. Validation: Kiểm tra trùng mã, kiểm tra số điện thoại hợp lệ (chỉ chứa chữ số qua Functions.OnlyInteger).
3. Referential Integrity Check: Trước khi xóa một Khách hàng hoặc Nhân viên, hệ thống kiểm tra khóa ngoại (nếu khách hàng/nhân viên đã có hóa đơn trong CSDL thì kiên quyết chặn xóa để bảo vệ toàn vẹn dữ liệu kế toán).
4. Persistence: Thực thi câu lệnh SQL Parameterized tương ứng với từng thực thể.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Cập nhật trực tiếp lên DataGridView của tab tương ứng; Dữ liệu đồng bộ ngay lập tức sang các ComboBox chọn lựa của các Form Hóa đơn bán và Hóa đơn nhập; Thông báo thành công.

---

## 7. FORM: TRA CỨU ĐA TIÊU CHÍ ĐỘNG & LỌC DỮ LIỆU THÔNG MINH (`frmTimKiem`)
- **Tập tin mã nguồn:** [`GUI/frmTimKiem.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmTimKiem.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Trong thực tế bán hàng, khách hàng thường có các yêu cầu tìm kiếm rất đa dạng và không cố định (ví dụ: 'tìm laptop Asus giá dưới 20 triệu', hoặc 'tìm máy có chip i7 RAM 16GB'). Nếu viết truy vấn cứng (Static SQL) sẽ không thể đáp ứng. Cần xây dựng cơ chế tìm kiếm động linh hoạt nhiều tiêu chí kết hợp.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Vùng thiết lập bộ lọc (Tên máy, Hãng sản xuất, Loại máy, Khoảng giá: Từ giá - Đến giá, Năm sản xuất), Cụm nút bấm (Tìm Kiếm, Làm Mới), Lưới kết quả dgvKetQua và Nhãn trạng thái hiển thị số lượng bản ghi tìm thấy.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Bất kỳ 1 hoặc nhiều tiêu chí lọc do người dùng cung cấp (các ô để trống sẽ tự động được hệ thống bỏ qua).

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmTimKiem:
1. Dynamic SQL Query Builder: Khởi tạo mệnh đề điều kiện gốc: string sql = "SELECT * FROM MayViTinh WHERE 1=1 ".
2. Ghép điều kiện động: Nếu txtTenMay có chữ -> sql += " AND TenMayVT LIKE @TenMay". Nếu cboHang có chọn -> sql += " AND MaHangSX = @Hang". Nếu có giá -> sql += " AND GiaBan BETWEEN @GiaTu AND @GiaDen".
3. Tham số hóa an toàn: Toàn bộ điều kiện được truyền qua SqlParameter để ngăn ngừa triệt để lỗ hổng SQL Injection.
4. Thực thi và tính toán: Đổ kết quả vào DataTable, đếm tổng số bản ghi.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Lưới dgvKetQua cập nhật tức thì danh sách sản phẩm thỏa mãn đồng thời các điều kiện; Nhãn trạng thái thông báo: 'Tìm thấy {n} sản phẩm phù hợp'; Nếu không tìm thấy, gợi ý người dùng nới lỏng khoảng giá.

---

## 8. FORM: BÁO CÁO DOANH THU, TỒN KHO, IN ẤN PRINT PREVIEW & XUẤT PDF/EXCEL (`frmBaoCaoThongKe`)
- **Tập tin mã nguồn:** [`GUI/frmBaoCaoThongKe.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmBaoCaoThongKe.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Ban giám đốc và chủ cửa hàng cần số liệu chính xác để ra quyết định kinh doanh: mặt hàng nào tồn kho nhiều để xả hàng, tháng này lãi bao nhiêu, nhân viên nào bán xuất sắc để khen thưởng. Đặc biệt, chức năng này đáp ứng 100% barem chấm điểm của cô giáo: Báo cáo có thể Xem trước bản in A4 (Print Preview tương đương Crystal Reports), Xuất file PDF chính thức có chữ ký và Xuất file Excel phân tích.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Thanh 4 Thẻ KPI Bento Grid (Tổng giá trị tồn, Tổng tiền nhập, Tổng tiền bán, Lợi nhuận tạm tính), Cụm bộ lọc kỳ báo cáo (Radio chọn: Tồn kho, Nhập hàng, Bán hàng, Top 5 nhân viên; ComboBox chọn: Tháng, Quý, Năm), Lưới dgvBaoCao, Thanh nút lệnh (Xem Báo Cáo, In Báo Cáo, Xuất PDF, Xuất Excel, Đóng).

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Lựa chọn loại báo cáo và khoảng thời gian (Tháng/Quý/Năm).

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmBaoCaoThongKe:
1. Xử lý số liệu (BaoCaoBUS): Thực thi các Stored Procedures tổng hợp: sp_ThongKeDoanhThu, sp_Top5BanChay, sp_CanhBaoTonKho với các hàm gom nhóm SUM, COUNT, GROUP BY. Tính toán Lợi nhuận = Doanh thu bán - Tiền nhập hàng.
2. Xử lý bản in đồ họa (ReportPrintHelper): Tính toán tỷ trọng cột thông minh (Tên máy tính chiếm tỷ trọng lớn nhất, co giãn tự động chiều cao dòng để không bị đè chữ), vẽ tiêu đề cửa hàng, bảng kẻ viền, tổng kết số liệu và 3 khung chữ ký (Người lập biểu, Kế toán trưởng, Giám đốc).
3. Xử lý xuất file: Kích hoạt Microsoft Print to PDF để in trực tiếp ra tệp .pdf hoặc sinh file .xls có định dạng bảng biểu chuẩn.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Hiển thị tức thời trên lưới; Cập nhật 4 thẻ KPI; Khi bấm 'In Báo Cáo' mở PrintPreviewDialog phóng to thu nhỏ rõ nét; Khi bấm 'Xuất PDF' sinh file PDF hoàn chỉnh và tự động mở lên.

---

## 9. FORM: QUẢN TRỊ NGƯỜI DÙNG & PHÂN QUYỀN BẢO MẬT RBAC (`frmQuanLyNguoiDung`)
- **Tập tin mã nguồn:** [`GUI/frmQuanLyNguoiDung.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmQuanLyNguoiDung.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Đảm bảo an ninh thông tin nội bộ. Phân định rõ ràng trách nhiệm của từng nhân sự: Tránh tình trạng nhân viên tự ý cấp quyền cho mình hoặc xóa nhầm tài khoản của người khác.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Vùng nhập thông tin tài khoản (Tên đăng nhập, Mật khẩu, Chọn vai trò: Admin, BanHang, ThuKho, Trạng thái hoạt động), Lưới danh sách người dùng dgvTaiKhoan, Cụm nút lệnh (Thêm tài khoản, Đổi mật khẩu, Khóa/Mở khóa tài khoản, Xóa).

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Tên đăng nhập mới, Mật khẩu ban đầu, Vai trò được phân công.

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmQuanLyNguoiDung:
1. Security Hash: Băm mật khẩu qua SHA-256 trước khi lưu CSDL.
2. Ràng buộc bảo vệ Admin: Không cho phép người dùng tự xóa tài khoản của chính mình khi đang đăng nhập, không cho phép xóa tài khoản Admin gốc của hệ thống.
3. Cập nhật trạng thái: Có tính năng Khóa tài khoản (TrangThai = 0) khi nhân viên nghỉ việc thay vì xóa hẳn, giúp bảo toàn lịch sử các hóa đơn nhân viên đó từng lập.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Lưới tài khoản cập nhật tức thì; Tài khoản bị khóa sẽ không thể vượt qua bước kiểm tra tại màn hình Đăng nhập frmDangNhap.

---

## 10. FORM: AUDIT LOG - NHẬT KÝ HOẠT ĐỘNG & TRUY VẾT THAO TÁC (`frmNhatKyHoatDong`)
- **Tập tin mã nguồn:** [`GUI/frmNhatKyHoatDong.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmNhatKyHoatDong.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Phục vụ công tác thanh tra và kiểm soát nội bộ. Khi xảy ra chênh lệch kho hoặc sửa đổi giá bán bất thường, hệ thống cung cấp bằng chứng minh bạch: Ai đã làm? Thao tác gì? Trên bảng dữ liệu nào? Vào thời điểm chính xác nào?

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Thanh tìm kiếm theo Người thực hiện và Hành động (Đăng nhập, Thêm, Sửa, Xóa), Bộ lọc ngày, Lưới dgvNhatKy hiển thị: Mã nhật ký, Thời gian, Người thực hiện, Hành động, Bảng tác động, Mô tả chi tiết, Địa chỉ máy tính.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Hệ thống tự động ghi nhận ngầm (người dùng chỉ thực hiện tra cứu và lọc theo tiêu chí mong muốn).

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmNhatKyHoatDong:
1. Ghi nhận ngầm: Mỗi khi thực thi lệnh Thêm/Sửa/Xóa tại bất kỳ Form nào, hàm tĩnh Functions.LogAction(nguoiDung, hanhDong, chiTiet) tự động thêm 1 dòng vào bảng NhatKyHoatDong với hàm thời gian GETDATE().
2. Nạp dữ liệu: Truy vấn SELECT ... ORDER BY ThoiGian DESC để đưa các hành động mới nhất lên đầu danh sách.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Bảng nhật ký hoạt động chi tiết, chỉ đọc (Read-Only), không ai (kể cả Admin) được phép sửa đổi hay xóa từng dòng nhật ký trên giao diện, đảm bảo tính toàn vẹn bằng chứng.

---

## 11. FORM: HỒ SƠ CÁ NHÂN & TỰ ĐỔI MẬT KHẨU AN TOÀN (`frmHoSoCaNhan`)
- **Tập tin mã nguồn:** [`GUI/frmHoSoCaNhan.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmHoSoCaNhan.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Đáp ứng quyền riêng tư và khuyến khích nhân viên chủ động thay đổi mật khẩu định kỳ để nâng cao bảo mật tài khoản cá nhân mà không phụ thuộc vào bộ phận IT/Admin.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Nhóm thông tin tài khoản (Tên đăng nhập, Quyền hạn, Mã nhân viên, Họ tên nhân viên), Nhóm đổi mật khẩu (Mật khẩu hiện tại, Mật khẩu mới, Nhập lại mật khẩu mới, Checkbox hiển thị mật khẩu), Nút Lưu Thay Đổi.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Mật khẩu cũ đang dùng, Mật khẩu mới mong muốn, Mật khẩu xác nhận.

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmHoSoCaNhan:
1. Kiểm tra mật khẩu cũ: Băm SHA-256 mật khẩu cũ và so khớp với trường MatKhau trong CSDL.
2. Kiểm tra nghiệp vụ mật khẩu mới: Mật khẩu mới phải khác mật khẩu cũ, độ dài >= 6 ký tự, và phải trùng khớp hoàn toàn với ô Nhập lại mật khẩu.
3. Cập nhật: Băm SHA-256 mật khẩu mới và gọi UPDATE TaiKhoan SET MatKhau = @NewHash WHERE TenDangNhap = @User.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Thông báo đổi mật khẩu thành công; Xóa trắng các ô mật khẩu; Ghi nhận 1 sự kiện đổi mật khẩu vào Nhật ký hoạt động.

---

## 12. FORM: ĐĂNG KÝ TÀI KHOẢN MỚI CHO NHÂN VIÊN (`frmDangKy`)
- **Tập tin mã nguồn:** [`GUI/frmDangKy.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmDangKy.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Hỗ trợ việc khởi tạo nhanh tài khoản người dùng cho nhân sự mới tiếp nhận công việc, gắn liền với một hồ sơ nhân viên hợp lệ có trong danh sách nhân sự của cửa hàng.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Các trường thông tin: Tên tài khoản, Mật khẩu, Nhập lại mật khẩu, Chọn Mã nhân viên liên kết, Nút Đăng Ký, Nút Trở về màn hình đăng nhập.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Tên đăng nhập mới, Mật khẩu, Mã nhân viên được tuyển dụng.

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmDangKy:
1. Kiểm tra tồn tại: Kiểm tra xem tên đăng nhập đã có người sử dụng chưa (SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @User).
2. Kiểm tra ràng buộc nhân sự: Đảm bảo nhân viên đó chưa được cấp tài khoản trước đó.
3. Mã hóa & Thêm mới: Băm SHA-256 mật khẩu và thêm bản ghi mới với quyền mặc định là BanHang.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Tạo tài khoản thành công, tự động điều hướng người dùng quay trở lại màn hình Đăng nhập để bắt đầu phiên làm việc.

---

## 13. FORM: KHÔI PHỤC MẬT KHẨU TỰ ĐỘNG QUA XÁC THỰC ĐA LỚP (`frmQuenMatKhau`)
- **Tập tin mã nguồn:** [`GUI/frmQuenMatKhau.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmQuenMatKhau.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Xử lý tình huống nhân viên quên mật khẩu một cách tự động, nhanh chóng mà không làm gián đoạn ca bán hàng, đồng thời vẫn đảm bảo người yêu cầu khôi phục chính là chủ nhân thực sự của tài khoản.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Ô nhập Tên tài khoản cần khôi phục, Ô nhập Số điện thoại hoặc Email xác minh đã đăng ký trong hồ sơ nhân viên, Nút 'Xác Nhận Khôi Phục', Nhãn hiển thị mật khẩu mới.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Tên đăng nhập và Số điện thoại/Email xác minh.

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmQuenMatKhau:
1. Truy vấn chéo 2 bảng: SELECT tk.TenDangNhap FROM TaiKhoan tk INNER JOIN NhanVien nv ON tk.MaNV = nv.MaNV WHERE tk.TenDangNhap = @User AND nv.DienThoai = @Phone.
2. Nếu thông tin hoàn toàn trùng khớp: Hệ thống tự động sinh một mật khẩu ngẫu nhiên an toàn (hoặc mật khẩu mặc định 123456), thực hiện băm SHA-256 và cập nhật lại vào CSDL.
3. Ghi log sự kiện khôi phục mật khẩu vào Audit Log.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Hiển thị thông báo cấp mật khẩu mới thành công, hiển thị mật khẩu tạm thời cho người dùng và yêu cầu người dùng phải đổi mật khẩu ngay sau khi đăng nhập.

---

## 14. FORM: CẤU HÌNH HỆ THỐNG, GIAO DIỆN THEME & SAO LƯU/PHỤC HỒI CSDL (`frmCaiDat`)
- **Tập tin mã nguồn:** [`GUI/frmCaiDat.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmCaiDat.cs)

### 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Bài toán nghiệp vụ)
Dữ liệu kinh doanh và danh mục máy tính là tài sản vô giá của cửa hàng. Phòng ngừa các sự cố phần cứng, virus tống tiền hoặc hỏng hóc máy tính, chức năng này cho phép Admin sao lưu (Backup) toàn bộ CSDL ra tệp .bak an toàn và phục hồi (Restore) lại nguyên trạng chỉ với vài thao tác trực quan mà không cần kiến thức quản trị CSDL chuyên sâu.

### 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Mô hình 3 tầng)
Vùng cài đặt Giao diện Theme (Sáng/Tối, Bảng màu chủ đạo), Vùng Sao lưu CSDL (Nút Chọn thư mục lưu, Nút Thực Hiện Sao Lưu), Vùng Phục hồi CSDL (Nút Chọn file .bak, Nút Thực Hiện Phục Hồi), Thanh tiến trình ProgressBar và Nhật ký trạng thái.

### 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Phân tích chi tiết luồng mã nguồn)
- **Input (Dữ liệu đầu vào):**
  Thư mục muốn lưu tệp sao lưu hoặc đường dẫn tệp sao lưu .bak muốn phục hồi.

- **Xử lý (Validation & Business Logic - Quá trình biến đổi):**
```csharp
// Luồng xử lý kỹ thuật cốt lõi trên frmCaiDat:
1. Xử lý Sao Lưu (Backup): Xây dựng câu lệnh T-SQL hệ thống:
   BACKUP DATABASE QLBanMayViTinh TO DISK = @BackupPath WITH FORMAT, INIT, NAME = 'QLBanMayViTinh-Full Backup'.
2. Xử lý Phục Hồi (Restore): Đưa CSDL về chế độ độc quyền để ngắt các kết nối đang mở:
   ALTER DATABASE QLBanMayViTinh SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
   Sau đó thực thi lệnh RESTORE DATABASE QLBanMayViTinh FROM DISK = @RestorePath WITH REPLACE;
   Cuối cùng chuyển CSDL về chế độ đa người dùng: ALTER DATABASE QLBanMayViTinh SET MULTI_USER.
3. Quản lý Theme: Lưu cấu hình màu sắc vào App.config hoặc file Settings.
```

- **Output (Kết quả đầu ra trả về cho người dùng):**
  Tệp sao lưu .bak được tạo thành công trên ổ cứng; Hoặc toàn bộ CSDL được phục hồi nguyên vẹn về thời điểm sao lưu kèm thông báo hoàn tất.

---
