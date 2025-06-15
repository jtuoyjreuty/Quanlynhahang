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
    public partial class frmMonAn_Sua : Form
    {
        protected DataGridView gridView;
        BUS_MonAn BUS = new BUS_MonAn();
        DTO_MonAn DTO = new DTO_MonAn();
        public frmMonAn_Sua(DataGridView dtgridView)
        {
            InitializeComponent();
            gridView = dtgridView;
        }

        private void frmMonAn_Sua_Load(object sender, EventArgs e)
        {
            if (frmMonAn.luu == false)
            {
                txtMaMonAn.Text = frmMonAn.MaMonAn;
                txtTenMonAn.Text = frmMonAn.TenMonAn;
                txtDonGia.Text = frmMonAn.DonGia.ToString();
                nmSoLuongTon.Value = frmMonAn.SoLuongTon;
                txtGhiChu.Text = frmMonAn.GhiChu;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtMaMonAn.Text == "")
                {
                    MessageBox.Show("Mã món ăn không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMaMonAn.Focus();
                    return;
                }
                if (txtTenMonAn.Text == "")
                {
                    MessageBox.Show("Tên món ăn không được trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTenMonAn.Focus();
                    return;
                }

                decimal donGia;
                if (!decimal.TryParse(txtDonGia.Text, out donGia) || donGia <= 0)
                {
                    MessageBox.Show("Đơn giá phải là số lớn hơn 0", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDonGia.Focus();
                    return;
                }

                if (frmMonAn.luu == true)
                {
                    if (KiemTraTrung(txtMaMonAn.Text) == 1)
                    {
                        MessageBox.Show("Không lưu được, Món ăn này đã tồn tại trong cơ sở dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    DTO.MaMonAn = txtMaMonAn.Text;
                    DTO.TenMonAn = txtTenMonAn.Text;
                    DTO.DonGia = donGia;
                    DTO.SoLuongTon = nmSoLuongTon.Value;
                    DTO.GhiChu = txtGhiChu.Text;

                    BUS.Them(DTO);
                    MessageBox.Show("Thêm xong ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    gridView.DataSource = BUS.DanhSachMonAn();
                    this.Close();
                }
                else if (frmMonAn.luu == false)
                {
                    if (KiemTraTrung(txtMaMonAn.Text) == 1 && txtMaMonAn.Text != frmMonAn.MaMonAn)
                    {
                        MessageBox.Show("Không lưu được, Món ăn này đã tồn tại trong cơ sở dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    DTO.MaMonAn_Sua = frmMonAn.MaMonAn;
                    DTO.MaMonAn = txtMaMonAn.Text;
                    DTO.TenMonAn = txtTenMonAn.Text;
                    DTO.DonGia = donGia;
                    DTO.SoLuongTon = nmSoLuongTon.Value;
                    DTO.GhiChu = txtGhiChu.Text;

                    BUS.Sua(DTO);
                    MessageBox.Show("Sửa xong ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                    gridView.DataSource = BUS.DanhSachMonAn();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int KiemTraTrung(string MaMonAn)
        {
            return BUS.KiemTraTrung(MaMonAn); // Trả về 1 nếu trùng, 0 nếu không trùng
        }
    }
}