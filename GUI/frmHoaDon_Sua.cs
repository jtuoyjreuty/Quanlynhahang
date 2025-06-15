using BUS;
using DTO;
using System;
using System.CodeDom;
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
    public partial class frmHoaDon_Sua : Form
    {
        protected DataGridView gridView;
        BUS_KhachHang BUS_KH = new BUS_KhachHang();
        DTO_KhachHang DTO_KH = new DTO_KhachHang();
        BUS_MonAn BUS_MonAn = new BUS_MonAn();
        DTO_MonAn DTO_MonAn = new DTO_MonAn();
        BUS_HoaDon BUS_HD = new BUS_HoaDon();
        DTO_HoaDon DTO_HD = new DTO_HoaDon();
        public frmHoaDon_Sua(DataGridView dtgridView)
        {
            InitializeComponent();
            gridView = dtgridView;
        }

        private void frmHoaDon_Sua_Load(object sender, EventArgs e)
        {
            if(frmManHinhChinh.luu == true)
            {
                DanhSachMonAn();
                DataTable dtGia = BUS_MonAn.DanhSachMonAnTheoGia(cboMaMonAn.SelectedValue.ToString());
                nmDonGia.Value = decimal.Parse(dtGia.Rows[0]["DonGia"].ToString() + "");
                cboMaMonAn.SelectedValueChanged += CboMaMonAn_SelectedValueChanged;
                //Mã tự tăng
                string sTemp = DateTime.Now.ToString("yyMMddhhmmss");
                string sBarcode = sTemp;
                int iSum = 0;
                int iDigit = 0;
                for (int i = sTemp.Length; i >= 1; i += -1)
                {
                    iDigit = Convert.ToInt32(sTemp.Substring(i - 1, 1));
                    if (i % 2 == 0)
                    {
                        iSum += iDigit * 3;
                    }
                    else
                    {
                        iSum += iDigit * 1;
                    }
                }
                int iCheckSum = (10 - (iSum % 10)) % 10;
                sBarcode = sBarcode + iCheckSum.ToString();
                txtMaHD.Text = sBarcode;
            }   
            else
            {
                txtMaHD.Text = frmManHinhChinh.MaHD_Luu;
                cboMaMonAn.SelectedValue = frmManHinhChinh.MaDo_Uong_Luu;
                DanhSachMonAn();
                cboMaMonAn.SelectedValueChanged += CboMaMonAn_SelectedValueChanged;
                txtMaHD.Text = frmManHinhChinh.MaHD_Luu;
                nmDonGia.Value = frmManHinhChinh.DonGia_Luu;
                nmSoLuong.Value = frmManHinhChinh.SoLuong_Luu;
            }    
        }

        private void CboMaMonAn_SelectedValueChanged(object sender, EventArgs e)
        {
            DataTable dtGia = BUS_MonAn.DanhSachMonAnTheoGia(cboMaMonAn.SelectedValue.ToString());
            nmDonGia.Value = decimal.Parse(dtGia.Rows[0]["DonGia"].ToString() + "");
        }
        private void DanhSachMonAn()
        {
            DataTable dt = BUS_MonAn.DanhSachMonAn();
            cboMaMonAn.DataSource = dt;
            cboMaMonAn.DisplayMember = "TenMonAn";
            cboMaMonAn.ValueMember = "MaMonAn";
            cboMaMonAn.SelectedIndex = 0;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (frmManHinhChinh.luu == true)
            {
                DTO_HD.MaHD = txtMaHD.Text;
                DTO_HD.MaBan = frmManHinhChinh.MaBan_Luu;
                DTO_HD.MaKH = frmManHinhChinh.MaKH_Luu;
                DTO_HD.MaTK_NV = frmDangNhap.MaTK_NV_Luu;
                DTO_HD.MaMonAn = cboMaMonAn.SelectedValue.ToString();
                DTO_HD.DonGia = nmDonGia.Value;
                DTO_HD.SoLuong = nmSoLuong.Value;
                DTO_HD.ThanhTien = nmDonGia.Value * nmSoLuong.Value;
                BUS_HD.Them(DTO_HD);
                MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                gridView.DataSource = BUS_HD.DanhSachHoaDon(frmManHinhChinh.MaBan_Luu);
                this.Close();
            }
            else
            {
                DTO_HD.MaHD = txtMaHD.Text;
                DTO_HD.MaBan = frmManHinhChinh.MaBan_Luu;
                DTO_HD.MaKH = frmManHinhChinh.MaKH_Luu;
                DTO_HD.MaTK_NV = frmDangNhap.MaTK_NV_Luu;
                DTO_HD.MaMonAn = cboMaMonAn.SelectedValue.ToString();
                DTO_HD.DonGia = nmDonGia.Value;
                DTO_HD.SoLuong = nmSoLuong.Value;
                DTO_HD.ThanhTien = nmDonGia.Value * nmSoLuong.Value;
                BUS_HD.Sua(DTO_HD);
                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                gridView.DataSource = BUS_HD.DanhSachHoaDon(frmManHinhChinh.MaBan_Luu);
                this.Close();
            }
        }
    }
}
