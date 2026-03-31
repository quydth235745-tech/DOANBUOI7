using Microsoft.EntityFrameworkCore;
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
    public partial class frmThongKeSanPham : Form
    {
        public frmThongKeSanPham()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();
        QLHTDataSet.DanhSachSanPhamDataTable danhSachSanPhamDataTable = new QLHTDataSet.DanhSachSanPhamDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net10.0-windows", "Reports");

        private void frmThongKeSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. TẠO CÁI GIỎ CHỨA (DataTable)
                QLHTDataSet.DanhSachSanPhamDataTable dt = new QLHTDataSet.DanhSachSanPhamDataTable();
                dt.Clear();

                var dsHosting = context.GoiHosting
                                       .Include(h => h.LoaiHosting)
                                       .Include(h => h.NhaCungCap)
                                       .ToList();
                foreach (var h in dsHosting)
                {
                    int id = h.ID;
                    string phanLoai = h.LoaiHosting != null ? h.LoaiHosting.TenLoai : "Gói Hosting";

                    // Tương tự, chui qua bảng NhaCungCap để lấy Tên nhà cung cấp
                    string ncc = h.NhaCungCap != null ? h.NhaCungCap.TenNhaCungCap : "-";

                    // Chỗ này gõ "h." coi tên gói là TenGoi hay TenGoiHosting rồi chọn nha
                    string tenDV = h.TenGoi != null ? h.TenGoi : "-";

                    double gia = Convert.ToDouble(h.DonGia);
                    string dungLuong = h.DungLuong != null ? h.DungLuong : "-";
                    int soNam = h.SoNam;

                    // TRUYỀN ĐÚNG 7 BIẾN THEO THỨ TỰ DATASET
                    dt.AddDanhSachSanPhamRow(id, phanLoai, ncc, tenDV, gia, dungLuong, soNam);
                }

                var dsTenMien = context.TenMien
                                       .Include(t => t.NhaCungCap)
                                       .ToList();
                foreach (var t in dsTenMien)
                {
                    int id = t.ID;
                    string phanLoai = "Tên Miền";
                    string ncc = t.NhaCungCap != null ? t.NhaCungCap.TenNhaCungCap : "-";
                    string tenDV = t.TenDuoi != null ? t.TenDuoi : "-";
                    double gia = Convert.ToDouble(t.DonGia);
                    string dungLuong = "-";
                    int soNam = t.SoNam;

                    // TRUYỀN ĐÚNG 7 BIẾN THEO THỨ TỰ DATASET
                    dt.AddDanhSachSanPhamRow(id, phanLoai, ncc, tenDV, gia, dungLuong, soNam);
                }

                ReportDataSource reportDataSource = new ReportDataSource();
                reportDataSource.Name = "DanhSachSanPham";
                reportDataSource.Value = dt;

                string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net10.0-windows", "Reports");
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = System.IO.Path.Combine(reportsFolder, "rptThongKeSanPham.rdlc");

                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị báo cáo: " + ex.Message);
            }
        }
    }
}
