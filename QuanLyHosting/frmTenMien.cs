using DocumentFormat.OpenXml.InkML;
using QuanLyHosting.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLyHosting
{
    public partial class frmTenMien : Form
    {
        public frmTenMien()
        {
            InitializeComponent();
        }
        QLHTDbContext context = new QLHTDbContext();
        int id = 0;

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }


        private void BatTatChucNang(bool dangCapNhat)
        {
            txtTenMien.Enabled = dangCapNhat;
            cboNhaCungCap.Enabled = dangCapNhat;
            numDonGia.Enabled = dangCapNhat;
            numSoNam.Enabled = dangCapNhat;

            btnLuu.Enabled = dangCapNhat;
            btnThem.Enabled = !dangCapNhat;
            btnSua.Enabled = !dangCapNhat;
            btnXoa.Enabled = !dangCapNhat;
        }
        private void frmTenMien_Load(object sender, EventArgs e)
        {
            // Lưu ý: Nếu DbSet của ní tên là NhaCungCap (không có 's') thì xóa chữ 's' đi nha
            cboNhaCungCap.DataSource = context.NhaCungCap.ToList();
            cboNhaCungCap.DisplayMember = "TenNhaCungCap"; // Cột muốn hiện lên giao diện
            cboNhaCungCap.ValueMember = "ID";              // Cột ID giấu ngầm để lưu Khóa Ngoại
            cboNhaCungCap.SelectedIndex = -1;              // Mới mở lên để trống

            LoadTenMien();
            BatTatChucNang(false);
        }
        private void LoadTenMien()
        {
            dgvTenMien.AutoGenerateColumns = false;

            var dsTenMien = context.TenMien.Select(t => new
            {
                ID = t.ID,
                TenMien = t.TenDuoi, // Cột này ní đặt là TenDuoi trong Class
                DonGia = t.DonGia,
                SoNam = t.SoNam,
                // Chọc sang bảng NhaCungCap để lôi cái tên ra
                NhaCungCap = t.NhaCungCap != null ? t.NhaCungCap.TenNhaCungCap : "Chưa có"
            }).ToList();

            dgvTenMien.DataSource = dsTenMien;
        }

        private void dgvTenMien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dgvTenMien.Rows[e.RowIndex].Cells[0].Value);

                var tm = context.TenMien.Find(id);
                if (tm != null)
                {
                    txtTenMien.Text = tm.TenDuoi;
                    numDonGia.Value = tm.DonGia;
                    numSoNam.Value = tm.SoNam;

                    // Gán ID để ComboBox tự động nhảy đúng tên Nhà Cung Cấp
                    cboNhaCungCap.SelectedValue = tm.NhaCungCapID;
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtTenMien.Clear();
            cboNhaCungCap.SelectedIndex = -1;
            numDonGia.Value = 0;
            numSoNam.Value = 1;

            id = 0;
            BatTatChucNang(true);
            txtTenMien.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenMien.Text) || cboNhaCungCap.SelectedValue == null)
            {
                MessageBox.Show("Nhập đủ Tên miền và chọn Nhà cung cấp nha ní!", "Nhắc nhở");
                return;
            }

            if (id == 0) // THÊM MỚI
            {
                TenMien tmMoi = new TenMien();
                tmMoi.TenDuoi = txtTenMien.Text;
                tmMoi.DonGia = numDonGia.Value;
                tmMoi.SoNam = Convert.ToInt32(numSoNam.Value);
                tmMoi.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;

                context.TenMien.Add(tmMoi);
                MessageBox.Show("Thêm tên miền thành công!");
            }
            else // SỬA
            {
                var tmCu = context.TenMien.Find(id);
                if (tmCu != null)
                {
                    tmCu.TenDuoi = txtTenMien.Text;
                    tmCu.DonGia = numDonGia.Value;
                    tmCu.SoNam = Convert.ToInt32(numSoNam.Value);
                    tmCu.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;

                    MessageBox.Show("Cập nhật thành công!");
                }
            }

            context.SaveChanges();
            LoadTenMien();
            BatTatChucNang(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (id > 0)
            {
                if (MessageBox.Show("Xóa tên miền này luôn hả ní?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var tm = context.TenMien.Find(id);
                    if (tm != null)
                    {
                        context.TenMien.Remove(tm);
                        context.SaveChanges();
                        MessageBox.Show("Đã xóa xong!");

                        LoadTenMien();
                        btnHuyBo_Click(null, null);
                    }
                }
            }
            else
            {
                MessageBox.Show("Chọn một dòng dưới lưới rồi mới xóa được ní ơi!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (id > 0)
            {
                BatTatChucNang(true);
                txtTenMien.Focus();
            }
            else
            {
                MessageBox.Show("Ní phải chọn một tên miền dưới lưới để sửa nha!");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "DanhSachTenMien.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        DataTable table = new DataTable();
                        table.Columns.Add("ID", typeof(int));
                        table.Columns.Add("Tên Miền", typeof(string));
                        table.Columns.Add("Nhà Cung Cấp", typeof(string));
                        table.Columns.Add("Số Năm", typeof(int));
                        table.Columns.Add("Đơn Giá", typeof(decimal));

                        // Bốc dữ liệu y chang cái lưới
                        var ds = context.TenMien.Select(t => new
                        {
                            ID = t.ID,
                            TenMien = t.TenDuoi,
                            NhaCungCap = t.NhaCungCap != null ? t.NhaCungCap.TenNhaCungCap : "",
                            SoNam = t.SoNam,
                            DonGia = t.DonGia
                        }).ToList();

                        foreach (var item in ds)
                        {
                            table.Rows.Add(item.ID, item.TenMien, item.NhaCungCap, item.SoNam, item.DonGia);
                        }

                        using (var wb = new ClosedXML.Excel.XLWorkbook())
                        {
                            wb.Worksheets.Add(table, "TenMien").Columns().AdjustToContents();
                            wb.SaveAs(sfd.FileName);
                        }
                        MessageBox.Show("Xuất danh sách Tên Miền thành công rực rỡ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất file: " + ex.Message);
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        using (var wb = new ClosedXML.Excel.XLWorkbook(ofd.FileName))
                        {
                            var sheet = wb.Worksheet(1);
                            var rows = sheet.RangeUsed().RowsUsed().Skip(1); // Bỏ qua tiêu đề
                            int count = 0;

                            foreach (var row in rows)
                            {
                                try
                                {
                                    string tenMien = row.Cell(2).GetValue<string>()?.Trim();
                                    if (string.IsNullOrEmpty(tenMien)) continue;

                                    string tenNCC = row.Cell(3).GetValue<string>()?.Trim();

                                    // Lấy số năm và đơn giá, nếu file gõ bậy thì tự gán mặc định
                                    int soNam = row.Cell(4).TryGetValue<int>(out int sn) ? sn : 1;
                                    decimal donGia = row.Cell(5).TryGetValue<decimal>(out decimal dg) ? dg : 0;

                                    // Dò ID Nhà Cung Cấp
                                    var ncc = context.NhaCungCap.FirstOrDefault(n => n.TenNhaCungCap == tenNCC);
                                    int idNCC = ncc != null ? ncc.ID : context.NhaCungCap.First().ID;

                                    // Kiểm tra tên miền có tồn tại chưa
                                    if (!context.TenMien.Any(t => t.TenDuoi == tenMien))
                                    {
                                        TenMien tm = new TenMien
                                        {
                                            TenDuoi = tenMien,
                                            NhaCungCapID = idNCC,
                                            SoNam = soNam,
                                            DonGia = donGia
                                        };
                                        context.TenMien.Add(tm);
                                        count++;
                                    }
                                }
                                catch { continue; } // Lỗi 1 dòng thì kệ nó, đọc tiếp
                            }

                            context.SaveChanges();
                            LoadTenMien(); // Nạp lại lưới
                            MessageBox.Show($"Đã nạp thành công {count} Tên miền mới!", "Thông báo");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp file: " + ex.Message);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmTenMien_Load(sender, e);
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTenMien.Text.Trim().ToLower();

            // Nếu ô tên miền trống bóc thì load lại nguyên danh sách
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadTenMien();
                return;
            }

            var dsTimKiem = context.TenMien
                .Where(t => t.TenDuoi.ToLower().Contains(tuKhoa))
                .Select(t => new
                {
                    ID = t.ID,
                    TenMien = t.TenDuoi,
                    DonGia = t.DonGia,
                    SoNam = t.SoNam,
                    NhaCungCap = t.NhaCungCap != null ? t.NhaCungCap.TenNhaCungCap : "Chưa có"
                }).ToList();

            dgvTenMien.DataSource = dsTimKiem;

            if (dsTimKiem.Count == 0)
                MessageBox.Show("Tìm không ra Tên miền nào khớp hết trơn!", "Thông báo");
        }
    }
}
