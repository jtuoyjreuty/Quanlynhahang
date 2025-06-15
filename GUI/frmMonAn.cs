using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmMonAn : Form
    {
        BUS_MonAn BUS = new BUS_MonAn();
        DTO_MonAn DTO = new DTO_MonAn();
        public static bool luu = true;
        public static string MaMonAn = "";
        public static string TenMonAn = "";
        public static decimal DonGia;
        public static decimal SoLuongTon;
        public static string GhiChu = "";
        public frmMonAn()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            luu = true;
            frmMonAn_Sua frm = new frmMonAn_Sua(this.grdMonAn);
            frm.Text = "Thêm món ăn";
            frm.ShowDialog();
        }

        private void frmMonAn_Load(object sender, EventArgs e)
        {
            DanhSachMonAn();
        }
        private void DanhSachMonAn()
        {
            grdMonAn.AllowUserToAddRows = false;
            grdMonAn.DataSource = BUS.DanhSachMonAn();
            grdMonAn.Columns[0].HeaderText = "Mã món ăn";
            grdMonAn.Columns[1].HeaderText = "Tên món ăn";
            grdMonAn.Columns[2].HeaderText = "Đơn giá";
            grdMonAn.Columns[3].HeaderText = "Số lượng tồn";
            grdMonAn.Columns[4].HeaderText = "Ghi chú";
            grdMonAn.Columns[0].Width = 100;
            grdMonAn.Columns[1].Width = 150;
            grdMonAn.Columns[2].Width = 100;
            grdMonAn.Columns[3].Width = 100;
            grdMonAn.Columns[4].Width = 150;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = this.grdMonAn.Rows[grdMonAn.CurrentCell.RowIndex];
            luu = false;

            // Lấy giá trị từ các cột
            MaMonAn = row.Cells[0].Value.ToString();
            TenMonAn = row.Cells[1].Value.ToString();
            DonGia = decimal.Parse(row.Cells[2].Value.ToString() + "");
            SoLuongTon = decimal.Parse(row.Cells[3].Value.ToString() + "");
            GhiChu = row.Cells[4].Value.ToString();

            // Kiểm tra DonGia phải lớn hơn 0
            if (DonGia <= 0)
            {
                MessageBox.Show("Giá trị đơn giá phải lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng thực thi nếu DonGia không hợp lệ
            }

            // Nếu DonGia hợp lệ, tiếp tục hiển thị form sửa
            frmMonAn_Sua frm = new frmMonAn_Sua(this.grdMonAn);
            frm.Text = "Sửa món ăn";
            frm.ShowDialog();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (grdMonAn.Rows.Count == 0)
            {
                return;
            }
            string maMonAn = grdMonAn.Rows[grdMonAn.CurrentCell.RowIndex].Cells[0].Value.ToString();

            DialogResult dr = MessageBox.Show("Bạn có muốn xóa dòng dữ liệu này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    DTO.MaMonAn = maMonAn;
                    BUS.Xoa(DTO);
                    MessageBox.Show("Đã xóa thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    grdMonAn.DataSource = BUS.DanhSachMonAn();
                }
                catch (Exception)
                {
                    // Hiển thị thông báo thân thiện nếu trigger chặn xóa
                    MessageBox.Show("Không thể xóa món ăn vì đã được sử dụng trong hóa đơn.", "Thông báo", MessageBoxButtons.OK);
                }
            }
            else
                return;
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
            Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
            app.Visible = true;
            worksheet = workbook.Sheets["Sheet1"];
            worksheet = workbook.ActiveSheet;
            for (int i = 1; i < grdMonAn.Columns.Count + 1; i++)
            {
                worksheet.Cells[1, i] = grdMonAn.Columns[i - 1].HeaderText;
            }
            for (int i = 0; i < grdMonAn.Rows.Count; i++)
            {
                for (int j = 0; j < grdMonAn.Columns.Count; j++)
                {
                    if (grdMonAn.Rows[i].Cells[j].Value != null)
                    {
                        worksheet.Cells[i + 2, j + 1] = grdMonAn.Rows[i].Cells[j].Value.ToString();
                    }
                    else
                    {
                        worksheet.Cells[i + 2, j + 1] = "";
                    }
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            grdMonAn.DataSource = BUS.DanhSachMonAn();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DataTable dt = BUS.DanhSachTimKiem(txtMaMonAn.Text, txtTenMonAn.Text, DonGia, nmSoLuongTon.Value, txtGhiChu.Text);
            grdMonAn.DataSource = dt;
        }

        private void grdMonAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.grdMonAn.Rows[e.RowIndex];
                txtMaMonAn.Text = row.Cells[0].Value.ToString();
                txtTenMonAn.Text = row.Cells[1].Value.ToString();
                txtDonGia.Text = row.Cells[2].Value.ToString();
                nmSoLuongTon.Text = row.Cells[3].Value.ToString();
                txtGhiChu.Text = row.Cells[4].Value.ToString();
            }
        }

        private void btnXoaTrang_Click(object sender, EventArgs e)
        {
            txtMaMonAn.Text = "";
            txtTenMonAn.Text = "";
            txtDonGia.Text = "";
            nmSoLuongTon.Value = 0;
            txtGhiChu.Text = "";
        }

    }
}