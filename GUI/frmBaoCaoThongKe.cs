using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using QLBanMayViTinh.Classes;

namespace QLBanMayViTinh.GUI
{
    public partial class frmBaoCaoThongKe : Form
    {
        private DataTable tblBaoCao;
        private Button btnInBaoCao = new Button();
        private Button btnXuatPDF = new Button();

        public frmBaoCaoThongKe()
        {
            InitializeComponent();
        }

        private void frmBaoCaoThongKe_Load(object sender, EventArgs e)
        {
            if (this.DesignMode ||
                LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
                System.Diagnostics.Process.GetCurrentProcess().ProcessName.Equals("devenv", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            UIThemeHelper.StyleCard(card1, Color.FromArgb(79, 70, 229), 8);
            UIThemeHelper.StyleCard(card2, Color.FromArgb(2, 132, 199), 8);
            UIThemeHelper.StyleCard(card3, Color.FromArgb(16, 185, 129), 8);
            UIThemeHelper.StyleCard(card4, Color.FromArgb(245, 158, 11), 8);
            UIThemeHelper.StyleCard(pnlFilterCard, null, 8);
            UIThemeHelper.StyleCard(pnlGridCard, null, 8);
            UIThemeHelper.StyleCard(pnlBottom, null, 8);

            UIThemeHelper.StyleDataGridView(dgvBaoCao);
            UIThemeHelper.StyleButton(btnXemBaoCao, UIThemeHelper.BtnTimColor, Color.White, 8);
            UIThemeHelper.StyleButton(btnXuatExcel, UIThemeHelper.BtnInExcelColor, Color.White, 8);
            UIThemeHelper.StyleButton(btnDong, Color.FromArgb(100, 116, 139), Color.White, 8);

            btnInBaoCao.Text = "In Báo Cáo";
            btnInBaoCao.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnInBaoCao.Size = new Size(105, 36);
            btnInBaoCao.Click += btnInBaoCao_Click;
            UIThemeHelper.StyleButton(btnInBaoCao, Color.FromArgb(79, 70, 229), Color.White, 8);
            pnlFilterCard.Controls.Add(btnInBaoCao);

            btnXuatPDF.Text = "Xuất PDF";
            btnXuatPDF.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnXuatPDF.Size = new Size(95, 36);
            btnXuatPDF.Click += btnXuatPDF_Click;
            UIThemeHelper.StyleButton(btnXuatPDF, Color.FromArgb(225, 29, 72), Color.White, 8);
            pnlFilterCard.Controls.Add(btnXuatPDF);

            UIThemeHelper.ApplyTheme(this);

            pnlControls.BorderStyle = BorderStyle.None;
            pnlControls.BackColor = Color.Transparent;
            pnlThoiGian.BorderStyle = BorderStyle.None;
            pnlThoiGian.BackColor = Color.Transparent;

            pnlCards.Resize += (s, ev) => LayoutSummaryCards();
            pnlFilterCard.Resize += (s, ev) => LayoutActionButtons();
            this.Resize += (s, ev) =>
            {
                LayoutSummaryCards();
                LayoutActionButtons();
            };
            this.Shown += (s, ev) => this.BeginInvoke((Action)(() =>
            {
                LayoutSummaryCards();
                LayoutActionButtons();
            }));
            LayoutSummaryCards();
            LayoutActionButtons();

            for (int i = 1; i <= 12; i++) cboThang.Items.Add(i.ToString());
            cboThang.SelectedIndex = DateTime.Now.Month - 1;

            cboQuy.Items.AddRange(new string[] { "Quý 1 (Tháng 1-3)", "Quý 2 (Tháng 4-6)", "Quý 3 (Tháng 7-9)", "Quý 4 (Tháng 10-12)" });
            cboQuy.SelectedIndex = 0;

            int currentYear = DateTime.Now.Year;
            for (int y = currentYear - 3; y <= currentYear + 1; y++) cboNam.Items.Add(y.ToString());
            cboNam.SelectedItem = currentYear.ToString();

            cboThang.SelectedIndexChanged += (s, ev) => { if (!rdoTonKho.Checked && rdoLocThang.Checked) btnXemBaoCao.PerformClick(); };
            cboQuy.SelectedIndexChanged += (s, ev) => { if (!rdoTonKho.Checked && rdoLocQuy.Checked) btnXemBaoCao.PerformClick(); };
            cboNam.SelectedIndexChanged += (s, ev) => { if (!rdoTonKho.Checked) btnXemBaoCao.PerformClick(); };

            rdoTonKho.Checked = true;
            HienThiDieuKienLoc();
            CapNhatSummaryCards();
            btnXemBaoCao.PerformClick();
        }

        private void LayoutSummaryCards()
        {
            if (pnlCards == null || pnlCards.ClientSize.Width <= 0) return;
            int gap = 12;
            int barW = pnlCards.ClientSize.Width;
            int w = Math.Max(220, (barW - (gap * 3)) / 4);
            card1.Size = new Size(w, 76);
            card2.Size = new Size(w, 76);
            card3.Size = new Size(w, 76);
            card4.Size = new Size(w, 76);
            card1.Location = new Point(0, 0);
            card2.Location = new Point(w + gap, 0);
            card3.Location = new Point((w + gap) * 2, 0);
            card4.Location = new Point((w + gap) * 3, 0);

            lblTitleCard1.Width = w - 60;
            lblCardGiaTriTon.Width = w - 60;
            lblSubCard1.Width = w - 60;

            lblTitleCard2.Width = w - 60;
            lblCardTongNhap.Width = w - 60;
            lblSubCard2.Width = w - 60;

            lblTitleCard3.Width = w - 60;
            lblCardTongBan.Width = w - 60;
            lblSubCard3.Width = w - 60;

            lblTitleCard4.Width = w - 60;
            lblCardLoiNhuan.Width = w - 60;
            lblSubCard4.Width = w - 60;
        }

        private void CapNhatSummaryCards()
        {

            string valTon = Functions.GetFieldValues("SELECT ISNULL(SUM(SoLuong * GiaNhap), 0) FROM MayViTinh");
            decimal.TryParse(valTon, out decimal giaTriTon);
            lblCardGiaTriTon.Text = string.Format("{0:N0} VNĐ", giaTriTon);

            string valNhap = Functions.GetFieldValues("SELECT ISNULL(SUM(TongTien), 0) FROM HoaDonNhap");
            decimal.TryParse(valNhap, out decimal tongNhap);
            lblCardTongNhap.Text = string.Format("{0:N0} VNĐ", tongNhap);

            string valBan = Functions.GetFieldValues("SELECT ISNULL(SUM(TongTien), 0) FROM HoaDonBan");
            decimal.TryParse(valBan, out decimal tongBan);
            lblCardTongBan.Text = string.Format("{0:N0} VNĐ", tongBan);

            decimal loiNhuan = tongBan - tongNhap;
            lblCardLoiNhuan.Text = string.Format("{0:N0} VNĐ", loiNhuan);
            lblCardLoiNhuan.ForeColor = loiNhuan >= 0 ? Color.FromArgb(16, 185, 129) : Color.FromArgb(239, 68, 68);
        }

        private void HienThiDieuKienLoc()
        {
            int spacing = 12;
            if (rdoTonKho.Checked)
            {
                pnlThoiGian.Visible = false;
                pnlFilterCard.Height = 54;
                lblTieuDeBaoCao.Text = "BÁO CÁO DANH SÁCH MÁY VI TÍNH TỒN KHO";
                LayoutActionButtons();
            }
            else
            {
                pnlThoiGian.Visible = true;
                pnlFilterCard.Height = 98;
                if (rdoNhapHang.Checked)
                    lblTieuDeBaoCao.Text = "BÁO CÁO DOANH THU NHẬP HÀNG THEO THỜI GIAN";
                else if (rdoBanHang.Checked)
                    lblTieuDeBaoCao.Text = "BÁO CÁO DOANH THU BÁN HÀNG THEO THỜI GIAN";
                else
                    lblTieuDeBaoCao.Text = "TOP 5 NHÂN VIÊN DOANH THU CAO NHẤT";
                LayoutActionButtons();
            }
            pnlFilterCard.Invalidate();
            pnlControls.Invalidate();
            pnlThoiGian.Invalidate();
            pnlGridCard.Top = pnlFilterCard.Bottom + spacing;
            pnlGridCard.Height = pnlBottom.Top - pnlGridCard.Top - spacing;
            pnlGridCard.Invalidate();

            LayoutActionButtons();
        }

        private void LayoutActionButtons()
        {
            if (pnlFilterCard == null || pnlFilterCard.ClientSize.Width <= 0) return;
            int rightEdge = pnlFilterCard.ClientSize.Width - 12;
            int btnY = pnlThoiGian.Visible ? 48 : 8;
            btnDong.Size = new Size(85, 36);
            btnXuatExcel.Size = new Size(105, 36);
            btnXuatPDF.Size = new Size(95, 36);
            btnInBaoCao.Size = new Size(105, 36);
            btnXemBaoCao.Size = new Size(115, 36);

            btnDong.Location = new Point(rightEdge - btnDong.Width, btnY);
            btnXuatExcel.Location = new Point(btnDong.Left - btnXuatExcel.Width - 8, btnY);
            btnXuatPDF.Location = new Point(btnXuatExcel.Left - btnXuatPDF.Width - 8, btnY);
            btnInBaoCao.Location = new Point(btnXuatPDF.Left - btnInBaoCao.Width - 8, btnY);
            btnXemBaoCao.Location = new Point(btnInBaoCao.Left - btnXemBaoCao.Width - 8, btnY);

            btnDong.BringToFront();
            btnXuatExcel.BringToFront();
            btnXuatPDF.BringToFront();
            btnInBaoCao.BringToFront();
            btnXemBaoCao.BringToFront();
        }

        private void btnInBaoCao_Click(object sender, EventArgs e)
        {
            if (tblBaoCao == null || tblBaoCao.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để in!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ReportPrintHelper.PreviewBaoCao(lblTieuDeBaoCao.Text, tblBaoCao, lblTongKet.Text, this);
        }

        private void btnXuatPDF_Click(object sender, EventArgs e)
        {
            if (tblBaoCao == null || tblBaoCao.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để xuất PDF!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ReportPrintHelper.ExportBaoCaoPDF(lblTieuDeBaoCao.Text, tblBaoCao, lblTongKet.Text, this);
        }

        private void rdoTonKho_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTonKho.Checked)
            {
                HienThiDieuKienLoc();
                btnXemBaoCao.PerformClick();
            }
        }

        private void rdoNhapHang_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoNhapHang.Checked)
            {
                HienThiDieuKienLoc();
                btnXemBaoCao.PerformClick();
            }
        }

        private void rdoBanHang_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoBanHang.Checked)
            {
                HienThiDieuKienLoc();
                btnXemBaoCao.PerformClick();
            }
        }

        private void rdoTop5NV_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTop5NV.Checked)
            {
                HienThiDieuKienLoc();
                btnXemBaoCao.PerformClick();
            }
        }

        private void rdoLocThoiGian_CheckedChanged(object sender, EventArgs e)
        {
            cboThang.Enabled = rdoLocThang.Checked;
            cboQuy.Enabled = rdoLocQuy.Checked;
            cboNam.Enabled = true;
            RadioButton r = sender as RadioButton;
            if (r != null && r.Checked && !rdoTonKho.Checked)
            {
                btnXemBaoCao.PerformClick();
            }
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            int nam = int.Parse(cboNam.SelectedItem.ToString());
            int thang = int.Parse(cboThang.SelectedItem.ToString());
            int quy = cboQuy.SelectedIndex + 1;

            if (rdoTonKho.Checked)
            {

                string sql = @"SELECT m.MaMayVT, m.TenMayVT, l.TenLoai, h.TenHangSX, m.SoLuong,
                                      m.GiaNhap, m.GiaBan, (m.SoLuong * m.GiaNhap) AS TongGiaTriTon
                               FROM MayViTinh m
                               LEFT JOIN LoaiMay l ON m.MaLoai = l.MaLoai
                               LEFT JOIN HangSanXuat h ON m.MaHangSX = h.MaHangSX
                               WHERE m.SoLuong >= 0
                               ORDER BY m.SoLuong DESC";
                tblBaoCao = Functions.GetDataToTable(sql);
                if (tblBaoCao.Columns.Contains("DienThoai"))
                {
                    foreach (DataRow r in tblBaoCao.Rows)
                    {
                        if (r["DienThoai"] != DBNull.Value)
                        {
                            r["DienThoai"] = SecurityHelper.DecryptAES(r["DienThoai"].ToString());
                        }
                    }
                }
                dgvBaoCao.DataSource = tblBaoCao;

                dgvBaoCao.Columns["MaMayVT"].HeaderText = "Mã Máy";
                dgvBaoCao.Columns["TenMayVT"].HeaderText = "Tên Máy Vi Tính";
                dgvBaoCao.Columns["TenLoai"].HeaderText = "Loại Máy";
                dgvBaoCao.Columns["TenHangSX"].HeaderText = "Hãng SX";
                dgvBaoCao.Columns["SoLuong"].HeaderText = "Số Lượng Tồn (Chiếc)";
                dgvBaoCao.Columns["GiaNhap"].HeaderText = "Giá Nhập";
                dgvBaoCao.Columns["GiaBan"].HeaderText = "Giá Bán";
                dgvBaoCao.Columns["TongGiaTriTon"].HeaderText = "Tổng Trị Giá Tồn";

                UIThemeHelper.FormatCurrencyColumns(dgvBaoCao, "GiaNhap", "GiaBan", "TongGiaTriTon");

                int tongTon = 0;
                decimal tongKho = 0;
                foreach (DataRow row in tblBaoCao.Rows)
                {
                    tongTon += Convert.ToInt32(row["SoLuong"]);
                    tongKho += Convert.ToDecimal(row["TongGiaTriTon"]);
                }
                lblTongKet.Text = string.Format("Tổng mặt hàng: {0} | Tổng tồn kho: {1:N0} chiếc | Tổng giá trị tồn: {2:N0} VNĐ", tblBaoCao.Rows.Count, tongTon, tongKho);
            }
            else if (rdoNhapHang.Checked)
            {

                string whereTime = "";
                if (rdoLocThang.Checked)
                    whereTime = string.Format("MONTH(h.NgayNhap) = {0} AND YEAR(h.NgayNhap) = {1}", thang, nam);
                else if (rdoLocQuy.Checked)
                    whereTime = string.Format("DATEPART(QUARTER, h.NgayNhap) = {0} AND YEAR(h.NgayNhap) = {1}", quy, nam);
                else
                    whereTime = string.Format("YEAR(h.NgayNhap) = {0}", nam);

                string sql = string.Format(@"SELECT h.MaHDN, h.NgayNhap, nv.TenNV, ncc.TenNCC, m.TenMayVT, ct.SoLuong, ct.DonGia, ct.ThanhTien
                                            FROM HoaDonNhap h
                                            INNER JOIN ChiTietHDN ct ON h.MaHDN = ct.MaHDN
                                            INNER JOIN MayViTinh m ON ct.MaMayVT = m.MaMayVT
                                            INNER JOIN NhanVien nv ON h.MaNV = nv.MaNV
                                            INNER JOIN NhaCungCap ncc ON h.MaNCC = ncc.MaNCC
                                            WHERE {0}
                                            ORDER BY h.NgayNhap DESC", whereTime);
                tblBaoCao = Functions.GetDataToTable(sql);
                if (tblBaoCao.Columns.Contains("DienThoai"))
                {
                    foreach (DataRow r in tblBaoCao.Rows)
                    {
                        if (r["DienThoai"] != DBNull.Value)
                        {
                            r["DienThoai"] = SecurityHelper.DecryptAES(r["DienThoai"].ToString());
                        }
                    }
                }
                dgvBaoCao.DataSource = tblBaoCao;

                dgvBaoCao.Columns["MaHDN"].HeaderText = "Mã HĐ Nhập";
                dgvBaoCao.Columns["NgayNhap"].HeaderText = "Ngày Nhập";
                dgvBaoCao.Columns["TenNV"].HeaderText = "Nhân Viên Thực Hiện";
                dgvBaoCao.Columns["TenNCC"].HeaderText = "Nhà Cung Cấp";
                dgvBaoCao.Columns["TenMayVT"].HeaderText = "Tên Máy Vi Tính";
                dgvBaoCao.Columns["SoLuong"].HeaderText = "Số Lượng (Chiếc)";
                dgvBaoCao.Columns["DonGia"].HeaderText = "Đơn Giá Nhập";
                dgvBaoCao.Columns["ThanhTien"].HeaderText = "Thành Tiền";

                UIThemeHelper.FormatCurrencyColumns(dgvBaoCao, "DonGia", "ThanhTien");

                int tongMay = 0;
                decimal tongTien = 0;
                foreach (DataRow row in tblBaoCao.Rows)
                {
                    tongMay += Convert.ToInt32(row["SoLuong"]);
                    tongTien += Convert.ToDecimal(row["ThanhTien"]);
                }
                lblTongKet.Text = string.Format("Tổng lượt nhập: {0} | Tổng số máy nhập: {1:N0} chiếc | Tổng tiền nhập: {2:N0} VNĐ", tblBaoCao.Rows.Count, tongMay, tongTien);
            }
            else if (rdoBanHang.Checked)
            {

                string whereTime = "";
                if (rdoLocThang.Checked)
                    whereTime = string.Format("MONTH(h.NgayBan) = {0} AND YEAR(h.NgayBan) = {1}", thang, nam);
                else if (rdoLocQuy.Checked)
                    whereTime = string.Format("DATEPART(QUARTER, h.NgayBan) = {0} AND YEAR(h.NgayBan) = {1}", quy, nam);
                else
                    whereTime = string.Format("YEAR(h.NgayBan) = {0}", nam);

                string sql = string.Format(@"SELECT h.MaHDB, h.NgayBan, nv.TenNV, kh.TenKhach, m.TenMayVT, ct.SoLuong, ct.DonGia, ct.ThanhTien
                                            FROM HoaDonBan h
                                            INNER JOIN ChiTietHDB ct ON h.MaHDB = ct.MaHDB
                                            INNER JOIN MayViTinh m ON ct.MaMayVT = m.MaMayVT
                                            INNER JOIN NhanVien nv ON h.MaNV = nv.MaNV
                                            INNER JOIN KhachHang kh ON h.MaKhach = kh.MaKhach
                                            WHERE {0}
                                            ORDER BY h.NgayBan DESC", whereTime);
                tblBaoCao = Functions.GetDataToTable(sql);
                if (tblBaoCao.Columns.Contains("DienThoai"))
                {
                    foreach (DataRow r in tblBaoCao.Rows)
                    {
                        if (r["DienThoai"] != DBNull.Value)
                        {
                            r["DienThoai"] = SecurityHelper.DecryptAES(r["DienThoai"].ToString());
                        }
                    }
                }
                dgvBaoCao.DataSource = tblBaoCao;

                dgvBaoCao.Columns["MaHDB"].HeaderText = "Mã HĐ Bán";
                dgvBaoCao.Columns["NgayBan"].HeaderText = "Ngày Bán";
                dgvBaoCao.Columns["TenNV"].HeaderText = "Nhân Viên Bán";
                dgvBaoCao.Columns["TenKhach"].HeaderText = "Khách Hàng";
                dgvBaoCao.Columns["TenMayVT"].HeaderText = "Tên Máy Vi Tính";
                dgvBaoCao.Columns["SoLuong"].HeaderText = "Số Lượng (Chiếc)";
                dgvBaoCao.Columns["DonGia"].HeaderText = "Đơn Giá Bán";
                dgvBaoCao.Columns["ThanhTien"].HeaderText = "Thành Tiền";

                UIThemeHelper.FormatCurrencyColumns(dgvBaoCao, "DonGia", "ThanhTien");

                int tongMay = 0;
                decimal tongTien = 0;
                foreach (DataRow row in tblBaoCao.Rows)
                {
                    tongMay += Convert.ToInt32(row["SoLuong"]);
                    tongTien += Convert.ToDecimal(row["ThanhTien"]);
                }
                lblTongKet.Text = string.Format("Tổng lượt bán: {0} | Tổng số máy bán: {1:N0} chiếc | Tổng tiền bán: {2:N0} VNĐ", tblBaoCao.Rows.Count, tongMay, tongTien);
            }
            else
            {

                string whereTime = "";
                if (rdoLocThang.Checked)
                    whereTime = string.Format("MONTH(h.NgayBan) = {0} AND YEAR(h.NgayBan) = {1}", thang, nam);
                else if (rdoLocQuy.Checked)
                    whereTime = string.Format("DATEPART(QUARTER, h.NgayBan) = {0} AND YEAR(h.NgayBan) = {1}", quy, nam);
                else
                    whereTime = string.Format("YEAR(h.NgayBan) = {0}", nam);

                string sql = string.Format(@"SELECT TOP 5 WITH TIES nv.MaNV, nv.TenNV, nv.DienThoai,
                                                    COUNT(DISTINCT h.MaHDB) AS SoHoaDonDaBan,
                                                    ISNULL(SUM(ct.SoLuong), 0) AS TongSoMayBan,
                                                    ISNULL(SUM(ct.ThanhTien), 0) AS TongTienBan
                                            FROM NhanVien nv
                                            INNER JOIN HoaDonBan h ON nv.MaNV = h.MaNV
                                            LEFT JOIN ChiTietHDB ct ON h.MaHDB = ct.MaHDB
                                            WHERE {0}
                                            GROUP BY nv.MaNV, nv.TenNV, nv.DienThoai
                                            ORDER BY TongTienBan DESC", whereTime);
                tblBaoCao = Functions.GetDataToTable(sql);
                if (tblBaoCao.Columns.Contains("DienThoai"))
                {
                    foreach (DataRow r in tblBaoCao.Rows)
                    {
                        if (r["DienThoai"] != DBNull.Value)
                        {
                            r["DienThoai"] = SecurityHelper.DecryptAES(r["DienThoai"].ToString());
                        }
                    }
                }
                dgvBaoCao.DataSource = tblBaoCao;

                dgvBaoCao.Columns["MaNV"].HeaderText = "Mã NV";
                dgvBaoCao.Columns["TenNV"].HeaderText = "Họ Và Tên Nhân Viên";
                dgvBaoCao.Columns["DienThoai"].HeaderText = "Số Điện Thoại";
                dgvBaoCao.Columns["SoHoaDonDaBan"].HeaderText = "Số Lượng Đơn Bán";
                dgvBaoCao.Columns["TongSoMayBan"].HeaderText = "Số Máy Bán (Chiếc)";
                dgvBaoCao.Columns["TongTienBan"].HeaderText = "Tổng Doanh Thu Đạt Được";

                UIThemeHelper.FormatCurrencyColumns(dgvBaoCao, "TongTienBan");

                int tongMay = 0;
                decimal tongTien = 0;
                foreach (DataRow row in tblBaoCao.Rows)
                {
                    tongMay += Convert.ToInt32(row["TongSoMayBan"]);
                    tongTien += Convert.ToDecimal(row["TongTienBan"]);
                }
                lblTongKet.Text = string.Format("Top 5 nhân viên: Tổng số máy bán: {0:N0} chiếc | Tổng doanh thu: {1:N0} VNĐ", tongMay, tongTien);
            }

            CapNhatSummaryCards();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (tblBaoCao == null || tblBaoCao.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu báo cáo để xuất Excel!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Files (*.xls)|*.xls";
                sfd.FileName = "BaoCao_" + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".xls";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine("<meta http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\" />");
                        sb.AppendLine("<table border='1' style='font-family:Arial; font-size:11pt; border-collapse:collapse;'>");

                        sb.AppendLine(string.Format("<tr><th colspan='{0}' style='font-size:16pt; color:#1E293B; background-color:#E2E8F0; padding:10px;'>{1}</th></tr>",
                            dgvBaoCao.Columns.Count, lblTieuDeBaoCao.Text));
                        sb.AppendLine(string.Format("<tr><td colspan='{0}' style='font-style:italic; padding:5px;'>Thời gian xuất báo cáo: {1}</td></tr>",
                            dgvBaoCao.Columns.Count, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));

                        sb.AppendLine("<tr style='background-color:#1E293B; color:#FFFFFF; font-weight:bold; height:30px;'>");
                        foreach (DataGridViewColumn col in dgvBaoCao.Columns)
                        {
                            if (col.Visible)
                                sb.AppendLine(string.Format("<th style='padding:6px; border:1px solid #CBD5E1;'>{0}</th>", col.HeaderText));
                        }
                        sb.AppendLine("</tr>");

                        foreach (DataGridViewRow row in dgvBaoCao.Rows)
                        {
                            sb.AppendLine("<tr>");
                            foreach (DataGridViewColumn col in dgvBaoCao.Columns)
                            {
                                if (col.Visible)
                                {
                                    object val = row.Cells[col.Name].Value;
                                    string text = val != null ? val.ToString() : "";
                                    if (val is decimal || val is double || val is int || val is long)
                                    {
                                        text = string.Format("{0:N0}", val);
                                        sb.AppendLine(string.Format("<td style='text-align:right; padding:5px; border:1px solid #CBD5E1;'>{0}</td>", text));
                                    }
                                    else
                                    {
                                        sb.AppendLine(string.Format("<td style='padding:5px; border:1px solid #CBD5E1;'>{0}</td>", text));
                                    }
                                }
                            }
                            sb.AppendLine("</tr>");
                        }

                        sb.AppendLine(string.Format("<tr style='font-weight:bold; background-color:#F1F5F9;'><td colspan='{0}' style='padding:8px;'>{1}</td></tr>",
                            dgvBaoCao.Columns.Count, lblTongKet.Text));

                        sb.AppendLine("</table>");

                        File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                        MessageBox.Show("Xuất báo cáo ra Excel thành công tại:\n" + sfd.FileName, "Xuất Excel Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        System.Diagnostics.Process.Start(sfd.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xuất file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pnlFilterCard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlControls_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvBaoCao_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
