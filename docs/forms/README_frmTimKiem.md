# BÁO CÁO KỸ THUẬT & GIẢI THÍCH CHI TIẾT MÃ NGUỒN: TRA CỨU ĐA TIÊU CHÍ ĐỘNG & LỌC DỮ LIỆU THÔNG MINH

---

## THÔNG TIN CHUNG
- **Tên lớp (Class Name):** `frmTimKiem`
- **Tập tin mã nguồn:** [`GUI/frmTimKiem.cs`](file:///d:/HOCTRENLOP/LAPTRINHTRUCQUAN/BTLLAPTRINHTRUCQUAN/GUI/frmTimKiem.cs)
- **Tầng kiến trúc:** Tầng giao diện người dùng (Presentation Layer - GUI)

---

## 1. TẠI SAO LÀM CHỨC NĂNG NÀY? (Mục đích thực tế & Nỗi đau nghiệp vụ)
Trong thực tế bán hàng, khách hàng thường có các yêu cầu tìm kiếm rất đa dạng và không cố định (ví dụ: 'tìm laptop Asus giá dưới 20 triệu', hoặc 'tìm máy có chip i7 RAM 16GB'). Nếu viết truy vấn cứng (Static SQL) sẽ không thể đáp ứng. Cần xây dựng cơ chế tìm kiếm động linh hoạt nhiều tiêu chí kết hợp.

---

## 2. THIẾT KẾ RA SAO? (Cấu trúc giao diện & Phân tầng hệ thống)
Vùng thiết lập bộ lọc (Tên máy, Hãng sản xuất, Loại máy, Khoảng giá: Từ giá - Đến giá, Năm sản xuất), Cụm nút bấm (Tìm Kiếm, Làm Mới), Lưới kết quả dgvKetQua và Nhãn trạng thái hiển thị số lượng bản ghi tìm thấy.

---

## 3. XỬ LÝ RA SAO ĐỂ BIẾN INPUT THÀNH OUTPUT? (Cơ chế hoạt động của Code)
### A. Dữ liệu đầu vào (Input):
Bất kỳ 1 hoặc nhiều tiêu chí lọc do người dùng cung cấp (các ô để trống sẽ tự động được hệ thống bỏ qua).

### B. Quy trình kiểm tra hợp lệ & Xử lý nghiệp vụ (Validation & Business Logic):
1. Dynamic SQL Query Builder: Khởi tạo mệnh đề điều kiện gốc: string sql = "SELECT * FROM MayViTinh WHERE 1=1 ".
2. Ghép điều kiện động: Nếu txtTenMay có chữ -> sql += " AND TenMayVT LIKE @TenMay". Nếu cboHang có chọn -> sql += " AND MaHangSX = @Hang". Nếu có giá -> sql += " AND GiaBan BETWEEN @GiaTu AND @GiaDen".
3. Tham số hóa an toàn: Toàn bộ điều kiện được truyền qua SqlParameter để ngăn ngừa triệt để lỗ hổng SQL Injection.
4. Thực thi và tính toán: Đổ kết quả vào DataTable, đếm tổng số bản ghi.

### C. Dữ liệu đầu ra (Output):
Lưới dgvKetQua cập nhật tức thì danh sách sản phẩm thỏa mãn đồng thời các điều kiện; Nhãn trạng thái thông báo: 'Tìm thấy {n} sản phẩm phù hợp'; Nếu không tìm thấy, gợi ý người dùng nới lỏng khoảng giá.

---
*Tài liệu kỹ thuật lưu hành nội bộ Nhóm 13 - Học phần Lập trình trực quan.*
