using Microsoft.Reporting.WinForms;
using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyHosting.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();
        QLHTDataSet.DanhSachHoaDonDataTable doanhThuDataTable = new QLHTDataSet.DanhSachHoaDonDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net10.0-windows", "Reports");
        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu từ CSDL
                var dsDoanhThu = context.HoaDon.Select(h => new
                {
                    ID = h.ID,
                    NhanVienID = h.NhanVienID,
                    HoVaTenNhanVien = h.NhanVien.HoVaTen,
                    KhachHangID = h.KhachHangID,
                    HoVaTenKhachHang = h.KhachHang.HoVaTen,
                    NgayLap = h.NgayLap,
                    TongTien = h.TongTien
                }).ToList();

                // 2. Đổ dữ liệu vào DataTable
                QLHTDataSet.DanhSachHoaDonDataTable dt = new QLHTDataSet.DanhSachHoaDonDataTable();
                dt.Clear();

                foreach (var r in dsDoanhThu)
                {
                    // DÙNG CONVERT LÀ CHÂN ÁI: Nó sẽ tự động hiểu và không bao giờ bị gạch đỏ nữa
                    int id = Convert.ToInt32(r.ID);
                    int nvID = Convert.ToInt32(r.NhanVienID);
                    string tenNV = Convert.ToString(r.HoVaTenNhanVien);
                    int khID = Convert.ToInt32(r.KhachHangID);
                    string tenKH = Convert.ToString(r.HoVaTenKhachHang);

                    string ghiChu = ""; // Cột GhiChuHoaDon thứ 6 trong DataSet, truyền rỗng cho nó

                    // Riêng ngày lập mình đổi nó ra String để in cho đẹp
                    string ngay = r.NgayLap != null ? Convert.ToDateTime(r.NgayLap).ToString("dd/MM/yyyy") : "";

                    double tien = Convert.ToDouble(r.TongTien);

                    // 3. TRUYỀN VÀO HÀM (Đúng 8 cột y xì đúc DataSet)
                    dt.AddDanhSachHoaDonRow(id, nvID, tenNV, khID, tenKH, ghiChu, ngay, tien);
                }

                // 4. Cấu hình ReportDataSource
                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DoanhThu";
                reportDataSource.Value = dt;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = System.IO.Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

                // 5. Cấu hình hiển thị ReportViewer
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                // Bắt lỗi an toàn, lỡ có lỗi nó hiện bảng thông báo chứ không văng app
                MessageBox.Show("Có lỗi khi tạo báo cáo: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
